using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Windows.Media;
using StoneToolkit.Common.ComponentModel;

namespace PropertyGridDemo.Models
{
    /// <summary>
    /// 传感器配置（扁平结构），用于演示 <c>SelectedObjectsOverride</c> 的多对象公共属性编辑。
    /// </summary>
    public sealed class SensorSettings : ObservableObject
    {
        private string _name;
        private bool _enabled;
        private RunMode _mode = RunMode.Auto;
        private double _threshold;
        private Color _accentColor = Colors.SeaGreen;

        private SensorSettings(string name, bool enabled, double threshold)
        {
            _name = name;
            _enabled = enabled;
            _threshold = threshold;
        }

        /// <summary>
        /// 创建传感器配置实例。
        /// </summary>
        public static SensorSettings Create(string name, bool enabled, double threshold)
        {
            return new SensorSettings(name, enabled, threshold);
        }

        [Category("传感器")]
        [Display(Name = "名称", Order = 1)]
        public string Name
        {
            get => _name;
            set
            {
                if (_name == value)
                {
                    return;
                }

                _name = value;
                RaisePropertyChanged(nameof(Name));
            }
        }

        [Category("传感器")]
        [Display(Name = "启用", Order = 2)]
        public bool Enabled
        {
            get => _enabled;
            set
            {
                if (_enabled == value)
                {
                    return;
                }

                _enabled = value;
                RaisePropertyChanged(nameof(Enabled));
            }
        }

        [Category("传感器")]
        [Display(Name = "运行模式", Order = 3)]
        public RunMode Mode
        {
            get => _mode;
            set
            {
                if (_mode == value)
                {
                    return;
                }

                _mode = value;
                RaisePropertyChanged(nameof(Mode));
            }
        }

        [Category("传感器")]
        [Display(Name = "阈值", Order = 4)]
        public double Threshold
        {
            get => _threshold;
            set
            {
                if (_threshold.Equals(value))
                {
                    return;
                }

                _threshold = value;
                RaisePropertyChanged(nameof(Threshold));
            }
        }

        [Category("外观")]
        [Display(Name = "标识色", Order = 1)]
        public Color AccentColor
        {
            get => _accentColor;
            set
            {
                if (_accentColor == value)
                {
                    return;
                }

                _accentColor = value;
                RaisePropertyChanged(nameof(AccentColor));
            }
        }

        public override string ToString()
        {
            return $"{_name}（阈值 {_threshold}）";
        }
    }
}
