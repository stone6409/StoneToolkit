using System.Collections;
using System.Collections.Generic;

namespace StoneToolkit.WpfControl.PropertyGrid.Sources
{
    /// <summary>
    /// 按当前选择状态选择合适的属性来源：
    /// 有多个选中对象时用多对象来源，否则用单对象来源。
    /// </summary>
    internal static class PropertySourceFactory
    {
        internal static IPropertySource Create(object selectedObject, IList selectedObjects, bool isCategorized)
        {
            if ((selectedObjects != null) && (selectedObjects.Count > 0))
            {
                List<object> targets = new List<object>(selectedObjects.Count);
                for (int i = 0; i < selectedObjects.Count; i++)
                {
                    object item = selectedObjects[i];
                    if (item != null)
                    {
                        targets.Add(item);
                    }
                }

                if (targets.Count > 0)
                {
                    return new MultiObjectPropertySource(targets, isCategorized);
                }
            }

            return new ObjectPropertySource(selectedObject, isCategorized, null);
        }
    }
}
