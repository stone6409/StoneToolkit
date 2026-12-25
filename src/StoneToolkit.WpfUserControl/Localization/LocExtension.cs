using System;
using System.Windows.Markup;

namespace StoneToolkit.WpfUserControl.Localization
{
    /// <summary>
    /// XAML 文案标记扩展，用法：<c>Title="{loc:Loc About_Title}"</c>。
    /// 在 XAML 加载时按当前界面语言取值（静态解析）。
    /// 本库的窗口都是模态对话框，语言切换时不会同时打开，故不需要热切换。
    /// </summary>
    [MarkupExtensionReturnType(typeof(string))]
    public class LocExtension : MarkupExtension
    {
        public LocExtension()
        {
        }

        public LocExtension(string key)
        {
            Key = key;
        }

        /// <summary>资源键</summary>
        [ConstructorArgument("key")]
        public string Key { get; set; }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return Strings.Get(Key);
        }
    }
}
