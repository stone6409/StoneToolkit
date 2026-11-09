using System.Windows;
using System.Windows.Controls;

namespace StoneToolkit.WpfControl.PropertyGrid.Editors.CustomControls
{
    /// <summary>
    /// PropertyGrid 专用文本框（用于应用专属默认样式）。
    /// </summary>
    public class PropertyGridEditorTextBox : TextBox
    {
        static PropertyGridEditorTextBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PropertyGridEditorTextBox), new FrameworkPropertyMetadata(typeof(PropertyGridEditorTextBox)));
        }
    }
}
