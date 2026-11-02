using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace StoneToolkit.WpfControl
{
    /// <summary>
    /// 带上下微调按钮的整数输入控件。
    /// </summary>
    public class NumericUpDown : Control
    {
        private const string PART_UpButton = "PART_UpButton";
        private const string PART_DownButton = "PART_DownButton";

        private RepeatButton _upButton;
        private RepeatButton _downButton;

        static NumericUpDown()
        {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NumericUpDown), new FrameworkPropertyMetadata(typeof(NumericUpDown)));
        }

        #region Maximum Property

        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register(
            "Maximum", typeof(int), typeof(NumericUpDown), new UIPropertyMetadata(100));

        public int Maximum
        {
            get { return (int)GetValue(MaximumProperty); }
            set { SetValue(MaximumProperty, value); }
        }

        #endregion

        #region Minimum Property

        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register(
            "Minimum", typeof(int), typeof(NumericUpDown), new UIPropertyMetadata(0));

        public int Minimum
        {
            get { return (int)GetValue(MinimumProperty); }
            set { SetValue(MinimumProperty, value); }
        }

        #endregion

        #region Step Property

        public static readonly DependencyProperty StepProperty = DependencyProperty.Register(
            "Step", typeof(int), typeof(NumericUpDown), new UIPropertyMetadata(1));

        public int Step
        {
            get { return (int)GetValue(StepProperty); }
            set { SetValue(StepProperty, value); }
        }

        #endregion

        #region Value Property

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(
            "Value", typeof(int), typeof(NumericUpDown), new UIPropertyMetadata(1, new PropertyChangedCallback(OnValueChanged)));

        public int Value
        {
            get { return (int)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        private static void OnValueChanged(DependencyObject o, DependencyPropertyChangedEventArgs e)
        {
            NumericUpDown numericUpDown = (NumericUpDown)o;
            numericUpDown.RaiseValueChangedEvent(e);
        }

        #endregion

        public event EventHandler<DependencyPropertyChangedEventArgs> ValueChanged;

        private void RaiseValueChangedEvent(DependencyPropertyChangedEventArgs e)
        {
            ValueChanged?.Invoke(this, e);
        }

        public override void OnApplyTemplate()
        {
            base.OnApplyTemplate();

            if (_upButton != null)
            {
                _upButton.Click -= UpButton_Click;
            }

            if (_downButton != null)
            {
                _downButton.Click -= DownButton_Click;
            }

            _upButton = GetTemplateChild(PART_UpButton) as RepeatButton;
            _downButton = GetTemplateChild(PART_DownButton) as RepeatButton;

            if (_upButton != null)
            {
                _upButton.Click += UpButton_Click;
            }

            if (_downButton != null)
            {
                _downButton.Click += DownButton_Click;
            }
        }

        private void DownButton_Click(object sender, RoutedEventArgs e)
        {
            if (Value > Minimum)
            {
                Value -= Step;
                if (Value < Minimum)
                {
                    Value = Minimum;
                }
            }
        }

        private void UpButton_Click(object sender, RoutedEventArgs e)
        {
            if (Value < Maximum)
            {
                Value += Step;
                if (Value > Maximum)
                {
                    Value = Maximum;
                }
            }
        }
    }
}
