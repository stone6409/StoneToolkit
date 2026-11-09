using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation.Peers;
using System.Windows.Media;

namespace StoneToolkit.WpfControl.PropertyGrid.UIAutomation
{
    /// <summary>
    /// 为属性项容器提供可见子元素对等体集合。
    /// </summary>
    public class ItemsControlAutomationPeer : GenericAutomationPeer
    {
        public ItemsControlAutomationPeer(FrameworkElement owner)
            : base(owner)
        {
        }

        protected override List<AutomationPeer> GetChildrenCore()
        {
            List<AutomationPeer> list = new List<AutomationPeer>();
            GetChildPeers(base.Owner, list);
            return list;
        }

        private void GetChildPeers(UIElement element, List<AutomationPeer> list)
        {
            Rect bounds = new Rect(0.0, 0.0, ((FrameworkElement)base.Owner).ActualWidth, ((FrameworkElement)base.Owner).ActualHeight);
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
            {
                if (!(VisualTreeHelper.GetChild(element, i) is FrameworkElement frameworkElement))
                {
                    continue;
                }

                AutomationPeer automationPeer = UIElementAutomationPeer.CreatePeerForElement(frameworkElement);
                if (automationPeer != null
                    && !(automationPeer is ScrollViewerAutomationPeer)
                    && !(automationPeer is GroupItemAutomationPeer)
                    && !automationPeer.IsOffscreen())
                {
                    Rect elementBounds = frameworkElement.TransformToAncestor(base.Owner).TransformBounds(new Rect(0.0, 0.0, frameworkElement.RenderSize.Width, frameworkElement.RenderSize.Height));
                    if (bounds.IntersectsWith(elementBounds))
                    {
                        list.Add(automationPeer);
                    }
                }
                else
                {
                    GetChildPeers(frameworkElement, list);
                }
            }
        }
    }
}
