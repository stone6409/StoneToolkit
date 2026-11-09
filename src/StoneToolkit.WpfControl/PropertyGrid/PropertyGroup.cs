using System.Collections.Generic;
using System.ComponentModel;

namespace StoneToolkit.WpfControl.PropertyGrid
{
    /// <summary>
    /// 属性分组：分类模式下的一个分类容器；字母模式与嵌套层只有一个名称为空的分组。
    /// 分组可展开/收起，展开状态支持双向绑定。
    /// </summary>
    public sealed class PropertyGroup : INotifyPropertyChanged
    {
        private bool _isExpanded;

        internal PropertyGroup(string name, IReadOnlyList<PropertyItem> items, bool isExpanded)
        {
            Name = name;
            Items = items;
            _isExpanded = isExpanded;
        }

        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>分组名称（分类名）。</summary>
        public string Name { get; private set; }

        /// <summary>该分组下的属性项，已按显示顺序排好。</summary>
        public IReadOnlyList<PropertyItem> Items { get; private set; }

        /// <summary>
        /// 分组是否展开。收起后属性项仍然保留（<see cref="Items"/> 不变），仅不显示。
        /// </summary>
        public bool IsExpanded
        {
            get { return _isExpanded; }
            set
            {
                if (_isExpanded == value)
                {
                    return;
                }

                _isExpanded = value;

                PropertyChangedEventHandler handler = PropertyChanged;
                if (handler != null)
                {
                    handler(this, new PropertyChangedEventArgs("IsExpanded"));
                }
            }
        }
    }
}
