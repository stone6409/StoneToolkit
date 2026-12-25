using System.Globalization;
using System.Resources;

namespace StoneToolkit.WpfUserControl.Localization
{
    /// <summary>
    /// 界面文案访问入口（中文 / 英文）。
    /// 语言由 <see cref="CultureInfo.CurrentUICulture"/> 决定（宿主可自行设置，如 SharpWpf 的 LocalizationManager）；
    /// 中性资源（Resources/Strings.resx）为英文，中文在 Resources/Strings.zh-CN.resx。
    /// </summary>
    public static class Strings
    {
        private static readonly ResourceManager ResourceManager =
            new ResourceManager("StoneToolkit.WpfUserControl.Resources.Strings", typeof(Strings).Assembly);

        /// <summary>按键取文案。键缺失时返回 <c>!key!</c>，便于自查遗漏。</summary>
        public static string Get(string key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return string.Empty;
            }

            string value = ResourceManager.GetString(key, CultureInfo.CurrentUICulture);
            return value ?? "!" + key + "!";
        }

        /// <summary>按键取文案并按当前 UI 语言格式化（资源值中用 {0} 占位）</summary>
        public static string Format(string key, params object[] args)
        {
            return string.Format(CultureInfo.CurrentUICulture, Get(key), args);
        }
    }
}
