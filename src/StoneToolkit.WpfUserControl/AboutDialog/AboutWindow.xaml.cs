using System;
using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Navigation;
using StoneToolkit.Common.Logging;
using StoneToolkit.WpfUserControl.Localization;

namespace StoneToolkit.WpfUserControl.AboutDialog
{
    /// <summary>
    /// Interaction logic for AboutWindow.xaml
    /// </summary>
    public partial class AboutWindow : Window
    {
        public AboutWindow()
        {
            InitializeComponent();

            DataContext = new AboutViewModel();
        }

        /// <summary>
        /// 设置附加信息（如授权状态）。为空则隐藏该行。
        /// 由宿主在 ShowDialog 之前调用，通用库本身不感知授权。
        /// </summary>
        public void SetExtraInfo(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                ExtraInfoText.Visibility = Visibility.Collapsed;
                return;
            }

            ExtraInfoText.Text = text;
            ExtraInfoText.Visibility = Visibility.Visible;
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {

        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void CheckUpdateButton_Click(object sender, RoutedEventArgs e)
        {
            // 打开更新检查页面或执行更新检查逻辑
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://yourcompany.com/update",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show(Strings.Format("About_CannotOpenUpdatePage", ex.Message), Strings.Get("About_ErrorTitle"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // 打开日志文件夹按钮点击事件
        private void OpenLogsFolderButton_Click(object sender, RoutedEventArgs e)
        {
            if (DataContext is AboutViewModel viewModel)
            {
                OpenLogsFolder(viewModel.LogsFolderPath);
            }
        }

        // 打开日志文件夹
        public void OpenLogsFolder(string logsFolderPath)
        {
            try
            {
                if (string.IsNullOrEmpty(logsFolderPath))
                {
                    SystemLogger.Warn("日志文件夹路径为空，无法打开");
                    return;
                }

                if (!Directory.Exists(logsFolderPath))
                {
                    SystemLogger.Warn($"日志文件夹不存在: {logsFolderPath}");
                    MessageBox.Show(Strings.Format("About_LogsFolderMissing", logsFolderPath), Strings.Get("About_TipTitle"),
                        MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }

                // 使用资源管理器打开日志文件夹
                Process.Start(new ProcessStartInfo
                {
                    FileName = logsFolderPath,
                    UseShellExecute = true
                });

                SystemLogger.Info($"成功打开日志文件夹: {logsFolderPath}");
            }
            catch (Exception ex)
            {
                SystemLogger.Error($"打开日志文件夹失败: {ex.Message}", ex);
                MessageBox.Show(Strings.Format("About_CannotOpenLogsFolder", ex.Message), Strings.Get("About_ErrorTitle"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // 处理超链接点击
        private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
        {
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = e.Uri.AbsoluteUri,
                    UseShellExecute = true
                });
                e.Handled = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(Strings.Format("About_CannotOpenLink", ex.Message), Strings.Get("About_ErrorTitle"),
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}