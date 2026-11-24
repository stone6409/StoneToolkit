using System.Windows;
using PropertyGridDemo.ViewModels;
using StoneToolkit.WpfControl.PropertyGrid;

namespace PropertyGridDemo
{
    /// <summary>
    /// 主窗口。PropertyGrid 的属性变更路由事件在此转发到视图模型的日志集合。
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            DataContext = new MainWindowViewModel();
        }

        private void OnPropertyValueChanged(object sender, PropertyValueChangedEventArgs e)
        {
            if (DataContext is MainWindowViewModel viewModel)
            {
                viewModel.LogChange(e.PropertyName, e.OldValue, e.NewValue);
            }
        }
    }
}
