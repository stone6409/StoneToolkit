using System.Collections.Generic;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;
using System.Windows.Controls;
using System.Windows.Media;

namespace StoneToolkit.WpfControl.PropertyGrid.UIAutomation
{
    /// <summary>
    /// 属性项的自动化对等体：名称取 DisplayName，子元素跳过折叠的 Expander。
    /// </summary>
    public class PropertyItemAutomationPeer : GenericAutomationPeer
    {
        public PropertyItemAutomationPeer(PropertyItemBase owner)
            : base(owner)
        {
        }

        protected override string GetNameCore()
        {
            string name = AutomationProperties.GetName(base.Owner);
            if (!string.IsNullOrEmpty(name))
            {
                return name;
            }

            return ((PropertyItemBase)base.Owner).DisplayName;
        }

        protected override List<AutomationPeer> GetChildrenCore()
        {
            List<AutomationPeer> list = new List<AutomationPeer>();
            GetChildPeers(base.Owner, list);
            return list;
        }

        private void GetChildPeers(UIElement element, List<AutomationPeer> list)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(element); i++)
            {
                if (VisualTreeHelper.GetChild(element, i) is FrameworkElement frameworkElement
                    && (!(frameworkElement is Expander) || ((Expander)frameworkElement).IsExpanded))
                {
                    AutomationPeer automationPeer = UIElementAutomationPeer.CreatePeerForElement(frameworkElement);
                    if (automationPeer != null)
                    {
                        list.Add(automationPeer);
                    }
                    else
                    {
                        GetChildPeers(frameworkElement, list);
                    }
                }
            }
        }
    }
}
