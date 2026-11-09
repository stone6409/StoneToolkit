using System.Windows;

namespace StoneToolkit.WpfControl.PropertyGrid.Editors
{
    /// <summary>
    /// 颜色编辑器：复用 <see cref="ColorPicker"/> 的下拉色板。
    /// </summary>
    public class ColorPropertyEditor : PropertyEditorBase
    {
        protected override FrameworkElement CreateElement(PropertyItem propertyItem)
        {
            ColorPicker colorPicker = new ColorPicker();
            colorPicker.IsEnabled = !propertyItem.IsReadOnly;

            BindDropDownButtonVisibility(propertyItem, colorPicker, ColorPicker.IsShowDropDownButtonProperty);

            return colorPicker;
        }

        protected override DependencyProperty GetTargetProperty()
        {
            return ColorPicker.SelectedColorProperty;
        }
    }
}
