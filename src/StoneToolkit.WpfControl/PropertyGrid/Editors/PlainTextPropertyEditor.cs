using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using StoneToolkit.WpfControl.PropertyGrid.Converters;
using StoneToolkit.WpfControl.PropertyGrid.Editors.CustomControls;

namespace StoneToolkit.WpfControl.PropertyGrid.Editors
{
    /// <summary>
    /// 纯文本编辑器：适用于字符串与可经类型转换器往返的简单类型。
    /// 浮点类型、Point/Size/Vector 与 PointCollection 额外套一层显示转换器，避免出现过多小数位。
    /// </summary>
    public class PlainTextPropertyEditor : PropertyEditorBase
    {
        private NumericStringConverter _numericConverter;
        private PointStringConverter _pointConverter;
        private PointCollectionStringConverter _pointCollectionConverter;

        protected override FrameworkElement CreateElement(PropertyItem propertyItem)
        {
            PropertyGridEditorTextBox textBox = new PropertyGridEditorTextBox();
            textBox.IsReadOnly = propertyItem.IsReadOnly;
            textBox.VerticalContentAlignment = VerticalAlignment.Center;

            return textBox;
        }

        protected override DependencyProperty GetTargetProperty()
        {
            return TextBox.TextProperty;
        }

        protected override UpdateSourceTrigger GetUpdateSourceTrigger(PropertyItem propertyItem)
        {
            // 失焦时提交，避免输入过程中被类型转换打断。
            return UpdateSourceTrigger.Default;
        }

        protected override IValueConverter GetConverter(PropertyItem propertyItem)
        {
            Type valueType = propertyItem.PropertyType;
            if (valueType == null)
            {
                return null;
            }

            int digits = GetFloatingPointDigits(propertyItem);

            if (IsFloatingPointType(valueType))
            {
                if (_numericConverter == null)
                {
                    _numericConverter = new NumericStringConverter(valueType, digits);
                }

                return _numericConverter;
            }

            if (PointStringConverter.IsSupported(valueType))
            {
                if (_pointConverter == null)
                {
                    _pointConverter = new PointStringConverter(valueType, digits);
                }

                return _pointConverter;
            }

            if (valueType == typeof(PointCollection))
            {
                if (_pointCollectionConverter == null)
                {
                    _pointCollectionConverter = new PointCollectionStringConverter(digits);
                }

                return _pointCollectionConverter;
            }

            return null;
        }

        private static bool IsFloatingPointType(Type type)
        {
            return (type == typeof(double)) || (type == typeof(float)) || (type == typeof(decimal));
        }

        private static int GetFloatingPointDigits(PropertyItem propertyItem)
        {
            PropertyGrid grid = propertyItem.Grid;

            return (grid != null) ? grid.FloatingPointDigits : PropertyGrid.DefaultFloatingPointDigits;
        }
    }
}
