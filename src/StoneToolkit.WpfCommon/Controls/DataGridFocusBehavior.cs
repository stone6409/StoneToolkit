using System.Windows;
using System.Windows.Controls;

namespace StoneToolkit.WpfCommon.Controls
{
    /// <summary>
    /// DataGrid 焦点行为：将附加属性置为 true 时，让 SelectedItem 对应的单元格获得焦点。
    /// </summary>
    public static class DataGridFocusBehavior
    {
        /// <summary>
        /// 是否请求把焦点移动到当前选中项对应的单元格。
        /// </summary>
        public static readonly DependencyProperty IsFocusRequestedProperty =
            DependencyProperty.RegisterAttached(
                "IsFocusRequested",
                typeof(bool),
                typeof(DataGridFocusBehavior),
                new UIPropertyMetadata(false, OnIsFocusRequestedChanged));

        public static bool GetIsFocusRequested(DependencyObject element)
        {
            if (element == null)
            {
                throw new System.ArgumentNullException(nameof(element));
            }

            return (bool)element.GetValue(IsFocusRequestedProperty);
        }

        public static void SetIsFocusRequested(DependencyObject element, bool value)
        {
            if (element == null)
            {
                throw new System.ArgumentNullException(nameof(element));
            }

            element.SetValue(IsFocusRequestedProperty, value);
        }

        private static void OnIsFocusRequestedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var dataGrid = d as DataGrid;
            if (dataGrid == null || !(bool)e.NewValue || dataGrid.SelectedItem == null)
            {
                return;
            }

            DataGridHelper.FocusCellByItem(dataGrid, dataGrid.SelectedItem);
        }
    }
}
