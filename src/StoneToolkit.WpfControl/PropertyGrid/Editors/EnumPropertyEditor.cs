using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls.Primitives;
using StoneToolkit.WpfControl.PropertyGrid.Editors.CustomControls;
using StoneToolkit.WpfControl.PropertyGrid.Model;

namespace StoneToolkit.WpfControl.PropertyGrid.Editors
{
    /// <summary>
    /// 枚举编辑器：下拉选择，显示名支持 DisplayAttribute / DescriptionAttribute。
    /// </summary>
    public class EnumPropertyEditor : PropertyEditorBase
    {
        protected override FrameworkElement CreateElement(PropertyItem propertyItem)
        {
            PropertyGridEditorComboBox comboBox = new PropertyGridEditorComboBox();
            comboBox.IsEnabled = !propertyItem.IsReadOnly;

            Dictionary<string, object> options = EnumOptionProvider.GetDisplayNameAndValues(propertyItem.PropertyType);
            comboBox.ItemsSource = options;
            comboBox.DisplayMemberPath = "Key";
            comboBox.SelectedValuePath = "Value";

            BindDropDownButtonVisibility(propertyItem, comboBox, PropertyGridEditorComboBox.IsShowDropDownButtonProperty);

            return comboBox;
        }

        protected override DependencyProperty GetTargetProperty()
        {
            return Selector.SelectedValueProperty;
        }
    }
}
