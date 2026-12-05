using System.Collections.Generic;

namespace WDM.Models
{
    /// <summary>
    /// 应用配置模型。
    /// 包含 Dock 所需的全部持久化数据：
    ///   1. 用户添加的应用列表
    ///   2. 全局外观设置（透明度等）
    ///   3. 行为开关（开机自启）
    ///
    /// 设计原则：
    ///   - 纯 POCO（Plain Old CLR Object），不依赖任何 WPF 类型，便于 JSON 序列化 / 反序列化。
    ///   - 这里只保留"类型默认值"（空列表 / 0 / false），
    ///     真正的出厂默认值统一在 SettingsService.CreateDefault() 中定义，避免两处数值不一致。
    /// </summary>
    public class AppConfig
    {
        /// <summary>
        /// Dock 上显示的应用列表（仅保存路径和名称，图标运行时提取）。
        /// </summary>
        public List<AppEntry> Apps { get; set; } = new();

        /// <summary>
        /// 窗口透明度，范围 [0.2, 1.0]。
        /// 过低会导致无法点击/操作，因此下限设为 0.2。
        /// </summary>
        public double Opacity { get; set; }

        /// <summary>
        /// 是否在系统启动时自动运行本程序。
        /// </summary>
        public bool AutoStart { get; set; }

        /// <summary>
        /// 便签内容（旧版单便签字段，仅用于升级迁移）。
        /// 新版本使用 Notes 列表，加载时会把这里的文本迁移过去。
        /// </summary>
        public string NoteText { get; set; } = string.Empty;

        /// <summary>
        /// 桌面便签列表：每个便签对应一个独立面板。
        /// </summary>
        public List<NoteEntry> Notes { get; set; } = new();

        /// <summary>
        /// 旧版夜间模式开关，仅保留用于兼容历史配置，已不再驱动界面。
        /// 新的外观由 Skin 决定。
        /// </summary>
        public bool NightMode { get; set; }

        /// <summary>
        /// 当前皮肤 Id：dark=暗夜冰蓝，paper=裸色小麦，mint=浅清桃粉，latte=美式拿铁。
        /// 皮肤定义在 ThemeService 中，新增皮肤不需要改界面。
        /// </summary>
        public string Skin { get; set; } = string.Empty;

        /// <summary>便签面板透明度（默认 1，保持原有观感）。</summary>
        public double NoteOpacity { get; set; }

        /// <summary>待办面板透明度（默认 1，保持原有观感）。</summary>
        public double TodoOpacity { get; set; }

        /// <summary>
        /// 「悬浮应用图标」DIY 工具总开关（默认启用）。
        /// 关闭后 Dock 图标退回默认彩色、隐藏应用名，且忽略 TechIconMode。
        /// </summary>
        public bool FloatingAppIconEnabled { get; set; }

        /// <summary>图标模式：false=默认彩色；true=科技霓虹。</summary>
        public bool TechIconMode { get; set; }

        /// <summary>是否播放鼠标悬浮音效。</summary>
        public bool SoundEnabled { get; set; }

        /// <summary>全局：在 Dock 图标下方显示应用名称（多行发光文字，不挤压图标）。</summary>
        public bool ShowAppLabels { get; set; }

        /// <summary>应用名颜色跟随全局色调（true），否则默认白色。</summary>
        public bool AppLabelColorFollowTone { get; set; }

        /// <summary>Dock 图标像素大小：28~64，默认 48。</summary>
        public int DockIconSize { get; set; }

        /// <summary>应用名文字像素大小：7~16，默认 10。</summary>
        public int AppLabelFontSize { get; set; }

        /// <summary>
        /// 科技图标色调（色相，0~360°）。默认 192° 接近原来的冰蓝色。
        /// </summary>
        public double IconTone { get; set; }

        /// <summary>
        /// 收起到侧边栏的面板稳定 Id 列表（重启后恢复收起状态）。
        /// 便签用 NoteEntry.PanelId，待办用 TodoPanelEntry.Id。
        /// </summary>
        public List<string> CollapsedPanelIds { get; set; } = new();

        /// <summary>侧边栏上次的垂直位置（WPF DIP），null 表示垂直居中。</summary>
        public double? SideDockTop { get; set; }

        /// <summary>关闭程序时侧边列表是否处于展开状态。</summary>
        public bool SideDockExpanded { get; set; }

        /// <summary>侧边栏停靠在屏幕右侧（否则左侧）。</summary>
        public bool SideDockOnRight { get; set; }

        /// <summary>是否在桌面显示悬浮时间（DIY Tools），默认显示。</summary>
        public bool ClockEnabled { get; set; }

        /// <summary>悬浮时间文字透明度（0.2~1.0）。</summary>
        public double ClockOpacity { get; set; }

        /// <summary>悬浮时间整体大小（0.8~1.8）。</summary>
        public double ClockScale { get; set; }

        /// <summary>悬浮时间黑白模式：true 时忽略全局色调，显示中性白字。</summary>
        public bool ClockMonochrome { get; set; }

        /// <summary>悬浮时间上次的窗口位置（WPF DIP），null 表示使用默认位置。</summary>
        public double? ClockX { get; set; }
        public double? ClockY { get; set; }

        // ==================== DIY Tools：音乐频谱 ====================

        /// <summary>是否在桌面显示音乐频谱。</summary>
        public bool SpectrumEnabled { get; set; }

        /// <summary>频谱柱形是否显示辉光（默认显示）。</summary>
        public bool SpectrumGlow { get; set; }

        /// <summary>频谱窗口是否置顶（false = 置底，不遮挡其他应用）。</summary>
        public bool SpectrumTopmost { get; set; }

        /// <summary>柱形圆角大小。</summary>
        public double SpectrumRadius { get; set; }

        /// <summary>整体大小（0.6~1.8）。</summary>
        public double SpectrumScale { get; set; }

        /// <summary>透明度（0.2~1.0）。</summary>
        public double SpectrumOpacity { get; set; }

        /// <summary>黑白模式：true 时忽略色调，显示白字白柱。</summary>
        public bool SpectrumMonochrome { get; set; }

        /// <summary>是否使用自定义颜色（false = 跟随全局色调）。</summary>
        public bool SpectrumUseCustomColor { get; set; }

        /// <summary>自定义颜色（#RRGGBB）。</summary>
        public string SpectrumCustomColor { get; set; } = string.Empty;

        /// <summary>频谱上次的窗口位置（WPF DIP）。</summary>
        public double? SpectrumX { get; set; }
        public double? SpectrumY { get; set; }

        // ==================== DIY Tools：后台播放器 ====================

        /// <summary>是否在桌面显示后台播放器（SMTC 控制 + 歌曲信息 + 歌词）。</summary>
        public bool MediaPlayerEnabled { get; set; }

        /// <summary>是否在面板下方显示歌词（默认显示）。</summary>
        public bool MediaPlayerShowLyrics { get; set; }

        /// <summary>播放器窗口是否置顶（false = 置底，不遮挡其他应用）。</summary>
        public bool MediaPlayerTopmost { get; set; }

        /// <summary>整体大小（0.8~1.6）。</summary>
        public double MediaPlayerScale { get; set; }

        /// <summary>透明度（0.2~1.0）。</summary>
        public double MediaPlayerOpacity { get; set; }

        /// <summary>黑白模式：true 时忽略色调，显示白字。</summary>
        public bool MediaPlayerMonochrome { get; set; }

        /// <summary>是否使用自定义颜色（false = 跟随全局色调）。</summary>
        public bool MediaPlayerUseCustomColor { get; set; }

        /// <summary>自定义颜色（#RRGGBB）。</summary>
        public string MediaPlayerCustomColor { get; set; } = string.Empty;

        /// <summary>播放器上次的窗口位置（WPF DIP），null 表示默认位置。</summary>
        public double? MediaPlayerX { get; set; }
        public double? MediaPlayerY { get; set; }

        // ==================== 桌面整理（DIY） ====================

        /// <summary>桌面整理工具是否启用（启用后开机自动恢复全部格子）。</summary>
        public bool FileBoxEnabled { get; set; }

        /// <summary>格子透明度（0.2~1.0）。</summary>
        public double FileBoxOpacity { get; set; }

        /// <summary>是否启用置顶显示。</summary>
        public bool FileBoxTopmost { get; set; }

        /// <summary>是否使用日间 / 夜间模式（白色透明 / 黑色透明格子）。</summary>
        public bool FileBoxMonochrome { get; set; }

        /// <summary>日间 / 夜间模式下是否使用夜间模式（黑色透明格子）；false 为日间（白色透明格子）。</summary>
        public bool FileBoxNightMode { get; set; }

        /// <summary>是否使用自定义颜色（false = 跟随全局色调）。</summary>
        public bool FileBoxUseCustomColor { get; set; }

        /// <summary>自定义颜色（#RRGGBB）。</summary>
        public string FileBoxCustomColor { get; set; } = string.Empty;

        /// <summary>全部桌面整理格子（每个格子是一个独立小窗口）。</summary>
        public List<FileBoxEntry> FileBoxes { get; set; } = new();

        /// <summary>一个桌面整理格子：标题、位置、折叠状态与快捷方式。</summary>
        public class FileBoxEntry
        {
            public string Id { get; set; } = string.Empty;
            public string Title { get; set; } = "新格子";
            public double X { get; set; }
            public double Y { get; set; }

            /// <summary>格子宽度（DIP），0 表示使用默认宽度。</summary>
            public double Width { get; set; }

            /// <summary>格子高度（DIP），0 表示按内容自动高度。</summary>
            public double Height { get; set; }

            public bool Collapsed { get; set; }
            public List<FileBoxItem> Items { get; set; } = new();
        }

        /// <summary>格子里的一个快捷方式 / 文件。</summary>
        public class FileBoxItem
        {
            public string Path { get; set; } = string.Empty;
            public string Name { get; set; } = string.Empty;

            /// <summary>移入格子前缓存的原始图标，避免快捷方式移动后丢失自定义图标。</summary>
            public string? IconPath { get; set; }
        }

        /// <summary>
        /// 表示一张便签（文本内容 + 屏幕位置与大小）。
        /// Width / Height 为 0 表示还没有布局信息，打开时使用默认位置。
        /// </summary>
        public class NoteEntry
        {
            /// <summary>面板稳定 Id（用于侧边栏收起状态的持久化关联，首次打开时生成）。</summary>
            public string PanelId { get; set; } = string.Empty;

            /// <summary>关联的记录 Id（用于同步 records.json）</summary>
            public string RecordId { get; set; } = string.Empty;

            /// <summary>自定义标题</summary>
            public string Title { get; set; } = "便签";

            /// <summary>便签文本</summary>
            public string Text { get; set; } = string.Empty;

            /// <summary>窗口左边距</summary>
            public double X { get; set; }

            /// <summary>窗口上边距</summary>
            public double Y { get; set; }

            /// <summary>窗口宽度</summary>
            public double Width { get; set; }

            /// <summary>窗口高度</summary>
            public double Height { get; set; }
        }

        /// <summary>
        /// 待办面板的窗口布局与内容（每个面板各自独立）。
        /// </summary>
        public class TodoPanelEntry
        {
            /// <summary>面板唯一 Id（用于记录面板按面板归类，旧配置加载时补全）。</summary>
            public string Id { get; set; } = string.Empty;

            /// <summary>自定义标题</summary>
            public string Title { get; set; } = "待办事项";

            public double X { get; set; }
            public double Y { get; set; }
            public double Width { get; set; }
            public double Height { get; set; }

            /// <summary>该面板自己的待办事项</summary>
            public List<TodoEntry> Items { get; set; } = new();
        }

        /// <summary>
        /// 已打开的待办面板布局列表（启动时按此恢复）。
        /// </summary>
        public List<TodoPanelEntry> TodoPanels { get; set; } = new();

        /// <summary>
        /// 待办事项列表（桌面待办面板的数据）。
        /// </summary>
        public List<TodoEntry> Todos { get; set; } = new();

        /// <summary>
        /// 表示一条待办事项（文本、完成状态、星标）。
        /// </summary>
        public class TodoEntry
        {
            /// <summary>关联的记录 Id（用于同步 records.json）</summary>
            public string RecordId { get; set; } = string.Empty;

            /// <summary>待办内容</summary>
            public string Text { get; set; } = string.Empty;

            /// <summary>是否已完成</summary>
            public bool IsDone { get; set; }

            /// <summary>是否标为重要（星标）</summary>
            public bool IsImportant { get; set; }
        }

        /// <summary>
        /// 表示一条应用配置记录（仅路径和显示名）。
        /// 与运行时的 AppItem 区分开：AppItem 是 ViewModel 层带图标和通知的对象，
        /// 而 AppEntry 是存储层的轻量数据。
        /// </summary>
        public class AppEntry
        {
            /// <summary>可执行文件或快捷方式的完整路径</summary>
            public string Path { get; set; } = string.Empty;

            /// <summary>显示名称（用户可自定义）</summary>
            public string Name { get; set; } = string.Empty;
        }
    }
}
