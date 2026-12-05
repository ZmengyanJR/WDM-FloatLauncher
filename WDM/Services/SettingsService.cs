using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using WDM.Models;

namespace WDM.Services
{
    /// <summary>
    /// 应用配置持久化服务。
    /// 将 AppConfig 以 JSON 格式保存到 %LocalAppData%\WDM\config.json。
    ///
    /// 设计为单例：通过 Lazy 延迟初始化，确保只在第一次访问时读取磁盘。
    /// 读取是线程安全的（Lazy 保证），写入场景本身在 UI 线程，无需额外锁。
    /// </summary>
    public static class SettingsService
    {
        /// <summary>配置文件存储目录（测试模式位于沙箱目录）</summary>
        private static string AppDataDir => AppPaths.DataDir;

        /// <summary>配置文件完整路径</summary>
        private static string ConfigFilePath => AppPaths.Combine("config.json");

        /// <summary>
        /// 延迟加载的配置实例。
        /// 首次访问时从磁盘读取，之后全进程共享。
        /// </summary>
        private static readonly Lazy<AppConfig> LazyConfig = new(LoadFromDisk);

        /// <summary>
        /// 获取当前配置实例（进程内单例）。
        /// 对返回对象的修改不会自动写回磁盘，必须显式调用 Save()。
        /// </summary>
        public static AppConfig Current => LazyConfig.Value;

        /// <summary>
        /// 将当前配置写回磁盘。
        /// 采用 "先写临时文件再原子替换" 的模式，避免写入过程中断导致配置损坏。
        /// </summary>
        public static void Save()
        {
            try
            {
                Directory.CreateDirectory(AppDataDir);
                var tempPath = ConfigFilePath + ".tmp";
                var json = JsonSerializer.Serialize(Current, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(tempPath, json);
                // 原子替换：如果目标已存在则覆盖
                if (File.Exists(ConfigFilePath))
                    File.Replace(tempPath, ConfigFilePath, null);
                else
                    File.Move(tempPath, ConfigFilePath);
            }
            catch
            {
                // 配置保存失败不应影响主流程，静默处理
                // 后续可考虑写入日志文件
            }
        }

        /// <summary>
        /// 恢复到首次运行状态：删除数据目录下全部 JSON / 日志 / 临时文件，
        /// 清空便签 / 待办 / 应用列表，把内存配置整体重置为出厂默认，并重新生成 config.json。
        /// 仅用于测试面板的"恢复出厂设置"。
        /// </summary>
        public static void ResetToFactory()
        {
            DeleteAllDataFiles();

            var defaults = CreateDefault();
            var target = Current;
            foreach (var prop in typeof(AppConfig).GetProperties())
            {
                if (!prop.CanRead || !prop.CanWrite) continue;
                prop.SetValue(target, prop.GetValue(defaults));
            }

            Save();
        }

        /// <summary>删除数据目录下的 JSON / 日志 / 临时文件（恢复出厂设置使用）。</summary>
        private static void DeleteAllDataFiles()
        {
            try
            {
                if (!Directory.Exists(AppDataDir)) return;

                foreach (var pattern in new[] { "*.json", "*.log", "*.tmp" })
                {
                    foreach (var path in Directory.GetFiles(AppDataDir, pattern))
                    {
                        try { File.Delete(path); } catch { /* 单个文件删除失败继续 */ }
                    }
                }
            }
            catch
            {
                // 清理失败不影响主流程
            }
        }

        /// <summary>
        /// 恢复默认设置：只重置外观与功能设置项，
        /// 保留便签、待办、应用列表、侧边栏状态及记录历史等基本数据。
        /// </summary>
        public static void ResetToDefault()
        {
            ApplySettingsFrom(CreateDefault());
        }

        /// <summary>
        /// 把 source 中的设置项复制到当前实例（跳过用户数据），保持对象引用不变，
        /// 已打开的窗口无需重新绑定即可感知变化。
        /// </summary>
        private static void ApplySettingsFrom(AppConfig source)
        {
            var target = Current;
            foreach (var prop in typeof(AppConfig).GetProperties())
            {
                if (!prop.CanRead || !prop.CanWrite) continue;
                if (PreservedPropertyNames.Contains(prop.Name)) continue;
                prop.SetValue(target, prop.GetValue(source));
            }

            Save();
        }

        /// <summary>恢复默认设置时保留的数据与行为字段。</summary>
        private static readonly HashSet<string> PreservedPropertyNames = new()
        {
            nameof(AppConfig.Apps),
            nameof(AppConfig.NoteText),
            nameof(AppConfig.Notes),
            nameof(AppConfig.TodoPanels),
            nameof(AppConfig.Todos),
            nameof(AppConfig.FileBoxes),
            nameof(AppConfig.CollapsedPanelIds),
            nameof(AppConfig.SideDockTop),
            nameof(AppConfig.SideDockExpanded),
            nameof(AppConfig.SideDockOnRight),
            // 开机自启涉及系统注册表，避免只改配置造成状态不一致
            nameof(AppConfig.AutoStart)
        };

        /// <summary>
        /// 从磁盘加载配置。
        /// 以出厂默认值为底逐字段覆盖用户 JSON，因此旧配置里缺失的新字段会自动使用默认值。
        /// 文件不存在、格式错误或整体损坏时返回出厂默认。
        /// </summary>
        private static AppConfig LoadFromDisk()
        {
            try
            {
                var config = CreateDefault();
                if (!File.Exists(ConfigFilePath)) return config;

                var json = File.ReadAllText(ConfigFilePath);
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != JsonValueKind.Object) return config;

                foreach (var prop in doc.RootElement.EnumerateObject())
                {
                    var target = typeof(AppConfig).GetProperty(prop.Name);
                    if (target == null || !target.CanWrite) continue;

                    // null 只允许用于可空值类型（位置字段），其余字段保留默认值
                    if (prop.Value.ValueKind == JsonValueKind.Null &&
                        Nullable.GetUnderlyingType(target.PropertyType) == null)
                        continue;

                    try
                    {
                        var value = prop.Value.Deserialize(target.PropertyType);
                        target.SetValue(config, value);
                    }
                    catch
                    {
                        // 单个字段类型不匹配时保留默认值
                    }
                }

                MigrateLegacyNotes(config);
                return config;
            }
            catch
            {
                // 配置文件损坏，降级为默认配置
                return CreateDefault();
            }
        }

        /// <summary>
        /// 数据升级：把旧版单便签字段 NoteText 迁移到 Notes 列表。
        /// 只在 Notes 为空且 NoteText 有内容时执行一次。
        /// </summary>
        private static void MigrateLegacyNotes(AppConfig config)
        {
            config.Notes ??= new();
            if (config.Notes.Count > 0) return;

            if (!string.IsNullOrWhiteSpace(config.NoteText))
            {
                config.Notes.Add(new AppConfig.NoteEntry { Text = config.NoteText });
                config.NoteText = string.Empty;
            }
        }

        /// <summary>
        /// 创建出厂默认配置。
        /// 这里是所有可自定义设置默认值的唯一来源；
        /// AppConfig 中只保留类型默认值（空列表 / 0 / false）。
        /// </summary>
        private static AppConfig CreateDefault()
        {
            return new AppConfig
            {
                // 首次运行不预置任何应用，Dock 只显示「＋」占位，点击可批量添加已安装应用
                Apps = new(),
                Opacity = 0.85,
                AutoStart = false,
                NoteText = string.Empty,
                Notes = new(),
                NightMode = true,
                Skin = "paper",
                NoteOpacity = 0.5,
                TodoOpacity = 0.5,
                // 「悬浮应用图标」DIY 工具总开关，默认启用
                FloatingAppIconEnabled = true,
                TechIconMode = false,
                SoundEnabled = true,
                ShowAppLabels = false,
                AppLabelColorFollowTone = false,
                DockIconSize = 48,
                AppLabelFontSize = 9,
                IconTone = 192,
                CollapsedPanelIds = new(),
                SideDockTop = null,
                SideDockExpanded = false,
                SideDockOnRight = false,
                ClockEnabled = true,
                ClockOpacity = 0.9,
                ClockScale = 1.0,
                ClockMonochrome = true,
                ClockX = null,
                ClockY = null,
                SpectrumEnabled = true,
                // 频谱柱形辉光默认显示
                SpectrumGlow = true,
                SpectrumTopmost = false,
                SpectrumRadius = 6.0,
                SpectrumScale = 1.0,
                SpectrumOpacity = 0.8,
                SpectrumMonochrome = true,
                SpectrumUseCustomColor = false,
                SpectrumCustomColor = "#FFFFFF",
                SpectrumX = null,
                SpectrumY = null,
                // 后台播放器：默认启用
                MediaPlayerEnabled = true,
                MediaPlayerShowLyrics = true,
                MediaPlayerTopmost = false,
                MediaPlayerScale = 1.0,
                MediaPlayerOpacity = 0.9,
                MediaPlayerMonochrome = true,
                MediaPlayerUseCustomColor = false,
                MediaPlayerCustomColor = "#FFFFFF",
                MediaPlayerX = null,
                MediaPlayerY = null,
                // 桌面整理：默认关闭，可新建多个格子；默认半透明并跟随全局色调
                FileBoxEnabled = false,
                FileBoxOpacity = 0.5,
                FileBoxTopmost = false,
                FileBoxMonochrome = false,
                FileBoxNightMode = false,
                FileBoxUseCustomColor = false,
                FileBoxCustomColor = "#FFFFFF",
                FileBoxes = new(),
                TodoPanels = new(),
                Todos = new()
            };
        }
    }
}
