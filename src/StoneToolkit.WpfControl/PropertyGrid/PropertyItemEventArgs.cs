using System.Windows;

namespace StoneToolkit.WpfControl.PropertyGrid
{
    /// <summary>
    /// PreparePropertyItem / ClearPropertyItem 路由事件的参数。
    /// </summary>
    public class PropertyItemEventArgs : RoutedEventArgs
    {
        public PropertyItemEventArgs(RoutedEvent routedEvent, object source, PropertyItemBase propertyItem, object item)
            : base(routedEvent, source)
        {
            PropertyItem = propertyItem;
            Item = item;
        }

        public PropertyItemBase PropertyItem { get; private set; }

        public object Item { get; private set; }
    }
}
