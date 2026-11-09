using System.Windows;
using System.Windows.Controls;

namespace StoneToolkit.WpfControl.PropertyGrid.Editors.CustomControls
{
    /// <summary>
    /// 属性网格专用下拉框：可隐藏下拉按钮，双击可循环切换选项。
    /// </summary>
    [TemplatePart(Name = PartEditableTextBox, Type = typeof(TextBox))]
    public class PropertyGridEditorComboBox : ComboBox
    {
        private const string PartEditableTextBox = "PART_EditableTextBox";

        private TextBox _textBox;

        static PropertyGridEditorComboBox()
        {
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(PropertyGridEditorComboBox), new FrameworkPropertyMetadata(typeof(PropertyGridEditorComboBox)));
        }

        public static readonly DependencyProperty IsShowDropDownButtonProperty = DependencyProperty.Register(
            "IsShowDropDownButton", typeof(bool), typeof(PropertyGridEditorComboBox), new PropertyMetadata(true));

        /// <summary>是否显示下拉按钮。</summary>
        public bool IsShowDropDownButton
        {
            get { return (bool)GetValue(IsShowDropDownButtonProperty); }
            set { SetValue(IsShowDropDownButtonProperty, value); }
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_textBox != null)
            {
                _textBox.MouseDoubleClick -= OnTextDoubleClick;
            }

            _textBox = GetTemplateChild(PartEditableTextBox) as TextBox;
            if (_textBox != null)
            {
                _textBox.MouseDoubleClick += OnTextDoubleClick;
            }
        }

        private void OnTextDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            int count = Items.Count;
            if (count == 0)
            {
                return;
            }

            int next = SelectedIndex + 1;
            SelectedIndex = (next >= count) ? 0 : next;
        }
    }
}
