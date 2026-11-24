using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Windows.Media;
using StoneToolkit.Common.ComponentModel;
using StoneToolkit.WpfControl.PropertyGrid.Attributes;

namespace PropertyGridDemo.Models
{
    /// <summary>
    /// 设备配置（PropertyGrid 的根演示对象），覆盖各类编辑器与属性特性。
    /// </summary>
    public sealed class DeviceSettings : ObservableObject
    {
        private const int DefaultSampleInterval = 500;

        private string _deviceName = "PLC-01";
        private RunMode _mode = RunMode.Auto;
        private bool _isSamplingEnabled = true;
        private int _sampleInterval = DefaultSampleInterval;
        private Color _accentColor = Colors.DodgerBlue;

        /// <summary>
        /// 创建设备配置的默认实例。
        /// </summary>
        public static DeviceSettings CreateDefault()
        {
            return new DeviceSettings();
        }

        /// <summary>纯文本编辑器：<c>PlainTextPropertyEditor</c>。</summary>
        [Category("设备")]
        [Display(Name = "设备名称", Description = "设备在工程中的显示名称", Order = 1)]
        public string DeviceName
        {
            get => _deviceName;
            set
            {
                if (_deviceName == value)
                {
                    return;
                }

                _deviceName = value;
                RaisePropertyChanged(nameof(DeviceName));
            }
        }

        /// <summary>只读编辑器：只读属性 + <see cref="ReadOnlyAttribute"/>。</summary>
        [Category("设备")]
        [Display(Name = "设备编号", Description = "由系统分配，不可修改", Order = 2)]
        [ReadOnly(true)]
        public string DeviceId { get; } = "A1B2-C3D4";

        /// <summary>枚举编辑器：显示名取自 <see cref="DisplayAttribute"/>。</summary>
        [Category("设备")]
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

        /// <summary>
        /// 布尔编辑器。此处演示 <see cref="PropertyOrderAttribute"/> 路径：
        /// <see cref="DisplayAttribute"/> 未设置 Order，排序回退到 PropertyOrder。
        /// </summary>
        [Category("设备")]
        [Display(Name = "启用采集", Description = "关闭后停止采集数据")]
        [PropertyOrder(4)]
        public bool IsSamplingEnabled
        {
            get => _isSamplingEnabled;
            set
            {
                if (_isSamplingEnabled == value)
                {
                    return;
                }

                _isSamplingEnabled = value;
                RaisePropertyChanged(nameof(IsSamplingEnabled));
            }
        }

        /// <summary>默认值演示：非默认值时编辑器字体加粗。</summary>
        [Category("设备")]
        [Display(Name = "采样周期(ms)", Description = "默认值为 500，修改后编辑器字体加粗", Order = 5)]
        [DefaultValue(DefaultSampleInterval)]
        public int SampleInterval
        {
            get => _sampleInterval;
            set
            {
                if (_sampleInterval == value)
                {
                    return;
                }

                _sampleInterval = value;
                RaisePropertyChanged(nameof(SampleInterval));
            }
        }

        /// <summary>颜色编辑器：<c>ColorPropertyEditor</c> → <c>ColorPicker</c>。</summary>
        [Category("外观")]
        [Display(Name = "主题色", Description = "点击下拉按钮选择颜色", Order = 1)]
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

        /// <summary>可展开对象：依赖 <see cref="AlarmSettings"/> 上的 <see cref="ExpandableObjectConverter"/>。</summary>
        [Category("报警")]
        [Display(Name = "报警设置", Description = "展开后可编辑各报警阈值", Order = 1)]
        public AlarmSettings Alarm { get; } = new AlarmSettings();
    }
}
