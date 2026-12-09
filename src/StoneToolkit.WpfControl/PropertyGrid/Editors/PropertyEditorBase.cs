using System;
using System.Windows;
using System.Windows.Data;

namespace StoneToolkit.WpfControl.PropertyGrid.Editors
{
    /// <summary>
    /// 编辑器基类：负责创建编辑元素并把它的目标属性绑定到 <see cref="PropertyItem.Value"/>。
    /// 值回写由属性项经节点转交给值访问器完成，编辑器不直接接触业务对象。
    /// </summary>
    public abstract class PropertyEditorBase
    {
        /// <summary>创建编辑元素并建立值绑定。</summary>
        public FrameworkElement ResolveEditor(PropertyItem propertyItem)
        {
            if (propertyItem == null)
            {
                throw new ArgumentNullException(nameof(propertyItem));
            }

            FrameworkElement element = CreateElement(propertyItem);
            if (element == null)
            {
                return null;
            }

            ApplyBinding(propertyItem, element);
            return element;
        }

        /// <summary>创建编辑元素本体（不建立绑定）。</summary>
        protected abstract FrameworkElement CreateElement(PropertyItem propertyItem);

        /// <summary>编辑元素上参与值绑定的目标属性。</summary>
        protected abstract DependencyProperty GetTargetProperty();

        protected virtual BindingMode GetBindingMode(PropertyItem propertyItem)
        {
            return propertyItem.IsReadOnly ? BindingMode.OneWay : BindingMode.TwoWay;
        }

        protected virtual UpdateSourceTrigger GetUpdateSourceTrigger(PropertyItem propertyItem)
        {
            return UpdateSourceTrigger.PropertyChanged;
        }

        protected virtual IValueConverter GetConverter(PropertyItem propertyItem)
        {
            return null;
        }

        /// <summary>
        /// 把编辑器的"显示下拉按钮"开关绑定到属性项的选中状态。
        /// <para>
        /// 内置的下拉类编辑器（布尔 / 枚举 / 颜色）已改为常驻显示下拉按钮，不再调用此方法；
        /// 保留给需要「选中后才出现下拉按钮」的自定义编辑器使用。
        /// </para>
        /// </summary>
        protected static void BindDropDownButtonVisibility(PropertyItem propertyItem, DependencyObject target, DependencyProperty property)
        {
            Binding binding = new Binding("IsSelected");
            binding.Source = propertyItem;
            BindingOperations.SetBinding(target, property, binding);
        }

        private void ApplyBinding(PropertyItem propertyItem, FrameworkElement element)
        {
            Binding binding = new Binding("Value")
            {
                Source = propertyItem,
                Mode = GetBindingMode(propertyItem),
                UpdateSourceTrigger = GetUpdateSourceTrigger(propertyItem),
                Converter = GetConverter(propertyItem)
            };

            BindingOperations.SetBinding(element, GetTargetProperty(), binding);
        }
    }
}
