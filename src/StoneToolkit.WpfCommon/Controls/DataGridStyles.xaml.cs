using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;

namespace StoneToolkit.WpfCommon.Controls
{
    public partial class DataGridStyles
    {
        private object _lastMouseDownSource;

        private void DataGridCell_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            _lastMouseDownSource = sender;
        }

        private void DataGridCell_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (_lastMouseDownSource == null || _lastMouseDownSource != sender)
            {
                _lastMouseDownSource = null;
                return;
            }

            var cell = sender as DataGridCell;
            if (cell != null && !cell.IsEditing && !cell.IsReadOnly)
            {
                var dataGrid = DataGridHelper.FindAncestor<DataGrid>(cell);
                if (dataGrid != null)
                {
                    dataGrid.CommitEdit();
                    if (dataGrid.SelectionUnit == DataGridSelectionUnit.FullRow)
                    {
                        if (dataGrid.SelectedItems.Count == 1)
                        {
                            if (dataGrid.SelectionMode != DataGridSelectionMode.Single)
                            {
                                dataGrid.SelectedItems.Clear();
                            }
                            dataGrid.SelectedItem = null;
                        }
                        var row = DataGridHelper.FindAncestor<DataGridRow>(cell);
                        if (row != null && !row.IsSelected)
                        {
                            row.IsSelected = true;
                        }
                    }
                    else
                    {
                        dataGrid.UnselectAllCells();
                    }
                    if (cell.Column is DataGridTemplateColumn &&
                        (cell.Column as DataGridTemplateColumn).CellEditingTemplate == null &&
                        (cell.Column as DataGridTemplateColumn).CellEditingTemplateSelector == null)
                    {
                        return;
                    }
                    if (!cell.IsFocused)
                    {
                        cell.Focus();
                    }
                    if (!cell.IsSelected)
                    {
                        cell.IsSelected = true;
                    }

                    //解决DoNet4.0平台CellEditingTemplateSelector无效的兼容性问题，需手动代码切换
                    var currentRow = DataGridHelper.FindAncestor<DataGridRow>(cell);
                    if (currentRow != null && cell.Column is DataGridTemplateColumn
                        && (cell.Column as DataGridTemplateColumn).CellEditingTemplateSelector != null)
                    {
                        (cell.Column as DataGridTemplateColumn).CellEditingTemplate = (cell.Column as DataGridTemplateColumn).CellEditingTemplateSelector.SelectTemplate(currentRow.Item, dataGrid);
                    }
                    cell.IsEditing = true;
                }
            }
        }

        private void DataGridSelectAllButton_Click(object sender, RoutedEventArgs e)
        {
            var dataGrid = DataGridHelper.FindAncestor<DataGrid>(sender as DependencyObject);
            if (dataGrid != null)
            {
                dataGrid.CommitEdit();
                dataGrid.Focus();
            }
        }

        private void RowHeader_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var dataGrid = DataGridHelper.FindAncestor<DataGrid>(sender as DependencyObject);
            if (dataGrid != null)
            {
                dataGrid.Focus();
            }
        }
    }
}
