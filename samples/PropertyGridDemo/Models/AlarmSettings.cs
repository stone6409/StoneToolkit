using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using StoneToolkit.Common.ComponentModel;

namespace PropertyGridDemo.Models
{
    /// <summary>
    /// 报警设置。标注 <see cref="ExpandableObjectConverter"/> 后，PropertyGrid 会把它渲染为可展开节点，
    /// 折叠时以 <see cref="ToString"/> 结果作为摘要显示。
    /// </summary>
    [TypeConverter(typeof(ExpandableObjectConverter))]
    public sealed class AlarmSettings : ObservableObject
    {
        private double _highLimit = 80.0;
        private double _lowLimit = 20.0;
        private LogLevel _level = LogLevel.Warning;

        [Display(Name = "上限阈值", Description = "测量值超过该阈值时触发上限报警", Order = 1)]
        public double HighLimit
        {
            get => _highLimit;
            set
            {
                if (_highLimit.Equals(value))
                {
                    return;
                }

                _highLimit = value;
                RaisePropertyChanged(nameof(HighLimit));
            }
        }

        [Display(Name = "下限阈值", Description = "测量值低于该阈值时触发下限报警", Order = 2)]
        public double LowLimit
        {
            get => _lowLimit;
            set
            {
                if (_lowLimit.Equals(value))
                {
                    return;
                }

                _lowLimit = value;
                RaisePropertyChanged(nameof(LowLimit));
            }
        }

        [Display(Name = "报警级别", Order = 3)]
        public LogLevel Level
        {
            get => _level;
            set
            {
                if (_level == value)
                {
                    return;
                }

                _level = value;
                RaisePropertyChanged(nameof(Level));
            }
        }

        public override string ToString()
        {
            return $"上限 {_highLimit} / 下限 {_lowLimit} / {_level}";
        }
    }
}
