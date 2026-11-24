using System.ComponentModel;

namespace PropertyGridDemo.Models
{
    /// <summary>
    /// 报警级别，使用 <see cref="DescriptionAttribute"/> 提供中文显示名（验证显示名回退链）。
    /// </summary>
    public enum LogLevel
    {
        [Description("提示")]
        Info,

        [Description("警告")]
        Warning,

        [Description("故障")]
        Error
    }
}
