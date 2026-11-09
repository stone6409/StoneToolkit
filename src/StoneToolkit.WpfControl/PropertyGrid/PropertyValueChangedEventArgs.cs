using System.Windows;

namespace StoneToolkit.WpfControl.PropertyGrid
{
    /// <summary>
    /// PropertyValueChanged 路由事件的参数。
    /// </summary>
    public class PropertyValueChangedEventArgs : RoutedEventArgs
    {
        public PropertyValueChangedEventArgs(RoutedEvent routedEvent, object source, string propertyName, object oldValue, object newValue)
            : base(routedEvent, source)
        {
            PropertyName = propertyName;
            NewValue = newValue;
            OldValue = oldValue;
        }

        public string PropertyName { get; set; }

        public object NewValue { get; set; }

        public object OldValue { get; set; }
    }
}
