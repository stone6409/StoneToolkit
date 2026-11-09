using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Controls;

namespace StoneToolkit.WpfControl.PropertyGrid
{
    /// <summary>
    /// 承载属性项的容器控件，负责派发 PreparePropertyItem / ClearPropertyItem 路由事件。
    /// 这两个路由事件只在本类型注册一次，<see cref="PropertyGrid"/> 上的同名成员是它的别名。
    /// </summary>
    public class PropertyItemsControl : ItemsControl
    {
        static PropertyItemsControl()
        {
            // 必须覆写 DefaultStyleKey：否则 WPF 会用 ItemsControl 作键到主题字典找样式，
            // 拿不到本类的模板（其中包含滚动容器），表现为内容超出视口时没有滚动条。
            DefaultStyleKeyProperty.OverrideMetadata(
                typeof(PropertyItemsControl), new FrameworkPropertyMetadata(typeof(PropertyItemsControl)));
        }

        #region 路由事件

        public static readonly RoutedEvent PreparePropertyItemEvent = EventManager.RegisterRoutedEvent(
            "PreparePropertyItem", RoutingStrategy.Bubble, typeof(PropertyItemEventHandler), typeof(PropertyItemsControl));

        public static readonly RoutedEvent ClearPropertyItemEvent = EventManager.RegisterRoutedEvent(
            "ClearPropertyItem", RoutingStrategy.Bubble, typeof(PropertyItemEventHandler), typeof(PropertyItemsControl));

        public event PropertyItemEventHandler PreparePropertyItem
        {
            add { AddHandler(PreparePropertyItemEvent, value); }
            remove { RemoveHandler(PreparePropertyItemEvent, value); }
        }

        public event PropertyItemEventHandler ClearPropertyItem
        {
            add { AddHandler(ClearPropertyItemEvent, value); }
            remove { RemoveHandler(ClearPropertyItemEvent, value); }
        }

        internal static void RaisePreparePropertyItemEvent(UIElement source, PropertyItemBase propertyItem, object item)
        {
            source.RaiseEvent(new PropertyItemEventArgs(PreparePropertyItemEvent, source, propertyItem, item));
        }

        internal static void RaiseClearPropertyItemEvent(UIElement source, PropertyItemBase propertyItem, object item)
        {
            source.RaiseEvent(new PropertyItemEventArgs(ClearPropertyItemEvent, source, propertyItem, item));
        }

        #endregion

        #region 容器生命周期

        protected override void PrepareContainerForItemOverride(DependencyObject element, object item)
        {
            base.PrepareContainerForItemOverride(element, item);

            PropertyItemBase propertyItem = element as PropertyItemBase;
            if (propertyItem != null)
            {
                RaisePreparePropertyItemEvent(this, propertyItem, item);
            }
        }

        protected override void ClearContainerForItemOverride(DependencyObject element, object item)
        {
            PropertyItemBase propertyItem = element as PropertyItemBase;
            if (propertyItem != null)
            {
                RaiseClearPropertyItemEvent(this, propertyItem, item);
            }

            base.ClearContainerForItemOverride(element, item);
        }

        protected override AutomationPeer OnCreateAutomationPeer()
        {
            return new UIAutomation.ItemsControlAutomationPeer(this);
        }

        #endregion
    }
}
