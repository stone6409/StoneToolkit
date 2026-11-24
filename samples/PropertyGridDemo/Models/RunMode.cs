using System.ComponentModel.DataAnnotations;

namespace PropertyGridDemo.Models
{
    /// <summary>
    /// 设备运行模式，使用 <see cref="DisplayAttribute"/> 提供中文显示名。
    /// </summary>
    public enum RunMode
    {
        [Display(Name = "手动")]
        Manual,

        [Display(Name = "自动")]
        Auto,

        [Display(Name = "维护")]
        Maintenance
    }
}
