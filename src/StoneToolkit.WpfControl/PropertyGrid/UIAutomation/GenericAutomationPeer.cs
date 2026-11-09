using System.Windows;
using System.Windows.Automation;
using System.Windows.Automation.Peers;

namespace StoneToolkit.WpfControl.PropertyGrid.UIAutomation
{
    /// <summary>
    /// 通用自动化对等体：为无专用对等体的自定义控件提供 ClassName / AutomationId / Name。
    /// </summary>
    public class GenericAutomationPeer : FrameworkElementAutomationPeer
    {
        public GenericAutomationPeer(FrameworkElement owner)
            : base(owner)
        {
        }

        protected override string GetClassNameCore()
        {
            string classNameCore = base.GetClassNameCore();
            if (!string.IsNullOrEmpty(classNameCore))
            {
                return classNameCore;
            }

            return base.Owner.GetType().Name;
        }

        protected override string GetAutomationIdCore()
        {
            string automationIdCore = base.GetAutomationIdCore();
            if (!string.IsNullOrEmpty(automationIdCore))
            {
                return automationIdCore;
            }

            return GetNameCore();
        }

        protected override string GetNameCore()
        {
            string name = AutomationProperties.GetName(base.Owner);
            if (!string.IsNullOrEmpty(name))
            {
                return name;
            }

            return GetClassNameCore();
        }
    }
}
