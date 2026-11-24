using System.Collections;
using System.Collections.ObjectModel;
using PropertyGridDemo.Models;
using StoneToolkit.Common.ComponentModel;

namespace PropertyGridDemo.ViewModels
{
    /// <summary>
    /// 主窗口视图模型：负责演示场景切换、实时预览数据源与属性变更日志。
    /// </summary>
    public sealed class MainWindowViewModel : ObservableObject
    {
        private const int MaxLogEntries = 100;

        private int _selectedScenarioIndex;
        private object? _selectedObject;
        private IList? _selectedObjectsOverride;
        private bool _isCategorized = true;
        private string _statusText = "就绪";

        public MainWindowViewModel()
        {
            Device = DeviceSettings.CreateDefault();

            Sensors = new ObservableCollection<object>
            {
                SensorSettings.Create("入口温度传感器", true, 65.5),
                SensorSettings.Create("出口温度传感器", false, 72.0)
            };

            Scenarios = new ObservableCollection<string>
            {
                "设备配置（单对象）",
                "报警配置（单对象）",
                "传感器（多对象公共属性）"
            };

            ChangeLog = new ObservableCollection<string>();

            ApplyScenario(0);
        }

        /// <summary>设备配置对象，同时作为右侧实时预览的数据源。</summary>
        public DeviceSettings Device { get; }

        /// <summary>多对象演示用的传感器集合。</summary>
        public ObservableCollection<object> Sensors { get; }

        /// <summary>演示场景列表。</summary>
        public ObservableCollection<string> Scenarios { get; }

        /// <summary>属性变更日志（最新在最前）。</summary>
        public ObservableCollection<string> ChangeLog { get; }

        /// <summary>当前演示场景索引。</summary>
        public int SelectedScenarioIndex
        {
            get => _selectedScenarioIndex;
            set
            {
                if (_selectedScenarioIndex == value)
                {
                    return;
                }

                _selectedScenarioIndex = value;
                RaisePropertyChanged(nameof(SelectedScenarioIndex));
                ApplyScenario(value);
            }
        }

        /// <summary>单对象模式下的选中对象。</summary>
        public object? SelectedObject
        {
            get => _selectedObject;
            private set
            {
                if (ReferenceEquals(_selectedObject, value))
                {
                    return;
                }

                _selectedObject = value;
                RaisePropertyChanged(nameof(SelectedObject));
            }
        }

        /// <summary>多对象模式下的选中对象集合。</summary>
        public IList? SelectedObjects
        {
            get => _selectedObjectsOverride;
            private set
            {
                if (ReferenceEquals(_selectedObjectsOverride, value))
                {
                    return;
                }

                _selectedObjectsOverride = value;
                RaisePropertyChanged(nameof(SelectedObjects));
            }
        }

        /// <summary>是否按分类分组。</summary>
        public bool IsCategorized
        {
            get => _isCategorized;
            set
            {
                if (_isCategorized == value)
                {
                    return;
                }

                _isCategorized = value;
                RaisePropertyChanged(nameof(IsCategorized));
            }
        }

        /// <summary>状态栏文本。</summary>
        public string StatusText
        {
            get => _statusText;
            private set
            {
                if (_statusText == value)
                {
                    return;
                }

                _statusText = value;
                RaisePropertyChanged(nameof(StatusText));
            }
        }

        /// <summary>
        /// 记录一次属性变更（由 PropertyGrid 的 PropertyValueChanged 路由事件驱动）。
        /// </summary>
        public void LogChange(string propertyName, object? oldValue, object? newValue)
        {
            ChangeLog.Insert(0, $"[{DateTime.Now:HH:mm:ss}] {propertyName}: {Format(oldValue)} → {Format(newValue)}");

            while (ChangeLog.Count > MaxLogEntries)
            {
                ChangeLog.RemoveAt(ChangeLog.Count - 1);
            }

            StatusText = $"已修改：{propertyName}";
        }

        private void ApplyScenario(int index)
        {
            switch (index)
            {
                case 1:
                    SelectedObjects = null;
                    SelectedObject = Device.Alarm;
                    break;

                case 2:
                    SelectedObject = null;
                    SelectedObjects = Sensors;
                    break;

                default:
                    SelectedObjects = null;
                    SelectedObject = Device;
                    break;
            }
        }

        private static string Format(object? value)
        {
            return value switch
            {
                null => "(null)",
                string text => "\"" + text + "\"",
                _ => value.ToString() ?? "(null)"
            };
        }
    }
}
