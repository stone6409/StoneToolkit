using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Media;
using StoneToolkit.WpfCommon.Utilities;

namespace StoneToolkit.WpfCommon.Controls
{
    /// <summary>
    /// DataGrid 通用辅助方法。
    /// </summary>
    public static class DataGridHelper
    {
        /// <summary>
        /// 沿视觉树向上查找指定类型的祖先元素，视觉树找不到时回退到逻辑树。
        /// </summary>
        public static T FindAncestor<T>(DependencyObject source) where T : DependencyObject
        {
            if (source == null)
            {
                return null;
            }

            DependencyObject parent = VisualTreeHelper.GetParent(source);
            while (parent != null)
            {
                if (parent is T typedParent)
                {
                    return typedParent;
                }

                parent = VisualTreeHelper.GetParent(parent);
            }

            var element = source as FrameworkElement;
            while (element != null)
            {
                DependencyObject logicalParent = element.Parent;
                if (logicalParent is T typedLogicalParent)
                {
                    return typedLogicalParent;
                }

                element = logicalParent as FrameworkElement;
            }

            return null;
        }

        /// <summary>
        /// 三态排序：升序 → 降序 → 取消排序。
        /// </summary>
        public static void ToggleSortDirection(DataGrid dataGrid, DataGridSortingEventArgs e)
        {
            if (e.Column.SortDirection == ListSortDirection.Descending)
            {
                ICollectionView view = CollectionViewSource.GetDefaultView(dataGrid.ItemsSource);
                if (view != null && view.SortDescriptions != null)
                {
                    view.SortDescriptions.Clear();
                    e.Column.SortDirection = null;
                }
                e.Handled = true;
            }
            dataGrid.Focus();
        }

        /// <summary>
        /// 按当前行在网格中的顺序刷新行头序号（从 1 开始）。
        /// </summary>
        public static void RefreshRowNumbers(DataGrid dataGrid)
        {
            if (dataGrid == null)
            {
                return;
            }
            foreach (var item in dataGrid.Items)
            {
                var row = (DataGridRow)dataGrid.ItemContainerGenerator.ContainerFromItem(item);
                if (row != null)
                {
                    row.Header = row.GetIndex() + 1;
                }
            }
            dataGrid.Focus();
        }

        /// <summary>
        /// 获取指定行指定列的单元格；单元格被虚拟化时先滚动到可视区域再取，取不到返回 null。
        /// </summary>
        public static DataGridCell TryGetCell(DataGrid dataGrid, DataGridRow rowContainer, int column)
        {
            if (rowContainer != null)
            {
                DataGridCellsPresenter presenter = UiHelpers.GetVisualChild<DataGridCellsPresenter>(rowContainer);
                if (presenter == null)
                {
                    /* if the row has been virtualized away, call its ApplyTemplate() method
                     * to build its visual tree in order for the DataGridCellsPresenter
                     * and the DataGridCells to be created */
                    rowContainer.ApplyTemplate();
                    presenter = UiHelpers.GetVisualChild<DataGridCellsPresenter>(rowContainer);
                }
                if (presenter != null)
                {
                    DataGridCell cell = presenter.ItemContainerGenerator.ContainerFromIndex(column) as DataGridCell;
                    if (cell == null)
                    {
                        /* bring the column into view
                         * in case it has been virtualized away */
                        dataGrid.ScrollIntoView(rowContainer, dataGrid.Columns[column]);
                        cell = presenter.ItemContainerGenerator.ContainerFromIndex(column) as DataGridCell;
                    }
                    return cell;
                }
            }
            return null;
        }

        /// <summary>
        /// 让指定索引的行获得焦点（不改变选中状态）。
        /// </summary>
        public static void FocusRowByIndex(DataGrid dataGrid, int rowIndex)
        {
            var row = dataGrid.ItemContainerGenerator.ContainerFromIndex(rowIndex) as DataGridRow;
            if (row != null)
            {
                DataGridCell cell = TryGetCell(dataGrid, row, 0);
                if (cell != null)
                {
                    cell.Focus();
                }
            }
        }

        /// <summary>
        /// 让指定数据项对应的单元格获得焦点（不改变选中状态）；行不存在时让网格本身获得焦点。
        /// </summary>
        public static void FocusCellByItem(DataGrid dataGrid, object item, int column = 0)
        {
            var row = dataGrid.ItemContainerGenerator.ContainerFromItem(item) as DataGridRow;
            if (row != null)
            {
                DataGridCell cell = TryGetCell(dataGrid, row, column);
                if (cell != null)
                {
                    cell.Focus();
                }
            }
            else
            {
                dataGrid.Focus();
            }
        }
    }
}
