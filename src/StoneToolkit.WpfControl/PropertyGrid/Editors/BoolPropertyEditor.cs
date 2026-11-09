using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls.Primitives;
using StoneToolkit.WpfControl.PropertyGrid.Editors.CustomControls;

namespace StoneToolkit.WpfControl.PropertyGrid.Editors
{
    /// <summary>
    /// 布尔编辑器：下拉选择 true / false。
    /// </summary>
    public class BoolPropertyEditor : PropertyEditorBase
    {
        private static readonly List<bool> OptionValues = new List<bool> { true, false };

        protected override FrameworkElement CreateElement(PropertyItem propertyItem)
        {
            PropertyGridEditorComboBox comboBox = new PropertyGridEditorComboBox();
            comboBox.IsEnabled = !propertyItem.IsReadOnly;
            comboBox.ItemsSource = OptionValues;

            BindDropDownButtonVisibility(propertyItem, comboBox, PropertyGridEditorComboBox.IsShowDropDownButtonProperty);

            return comboBox;
        }

        protected override DependencyProperty GetTargetProperty()
        {
            return Selector.SelectedValueProperty;
        }
    }
}
