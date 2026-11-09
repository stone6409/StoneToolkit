using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using StoneToolkit.WpfCommon.Converters;

namespace StoneToolkit.WpfControl.PropertyGrid.Editors
{
    /// <summary>
    /// 只读文本编辑器：把值转成字符串单向显示，用于无法转换的类型。
    /// </summary>
    public class ReadOnlyTextPropertyEditor : PropertyEditorBase
    {
        private ObjectToStringConverter _converter;

        protected override FrameworkElement CreateElement(PropertyItem propertyItem)
        {
            TextBox textBox = new TextBox();
            textBox.IsReadOnly = true;
            textBox.IsReadOnlyCaretVisible = false;
            textBox.BorderThickness = new Thickness(0);
            textBox.Background = System.Windows.Media.Brushes.Transparent;
            textBox.Padding = new Thickness(3, 2, 3, 2);
            textBox.VerticalContentAlignment = VerticalAlignment.Center;

            return textBox;
        }

        protected override DependencyProperty GetTargetProperty()
        {
            return TextBox.TextProperty;
        }

        protected override BindingMode GetBindingMode(PropertyItem propertyItem)
        {
            return BindingMode.OneWay;
        }

        protected override IValueConverter GetConverter(PropertyItem propertyItem)
        {
            if (_converter == null)
            {
                _converter = new ObjectToStringConverter();
            }

            return _converter;
        }
    }
}
