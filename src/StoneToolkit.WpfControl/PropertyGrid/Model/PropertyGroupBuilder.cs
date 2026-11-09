using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace StoneToolkit.WpfControl.PropertyGrid.Model
{
    /// <summary>
    /// 分组 + 排序。
    /// <list type="bullet">
    /// <item>分类模式：分类按 <c>CategoryOrder</c> → 首次出现顺序排列，组内按显示顺序。</item>
    /// <item>字母模式：单组，组内仅按显示名（字母 / 拼音）。</item>
    /// <item>嵌套层：单组，组内按显示顺序。</item>
    /// </list>
    /// </summary>
    internal static class PropertyGroupBuilder
    {
        /// <summary>
        /// 构建分组集合。
        /// </summary>
        /// <param name="items">
        /// 属性项集合，顺序需为属性描述符顺序（<see cref="PropertyGrid"/> 与
        /// <see cref="PropertyItemBase"/> 均按此顺序传入），未指定顺序的分类据此排列。
        /// </param>
        /// <param name="mode">分组与排序模式。</param>
        /// <param name="expandedStates">
        /// 分类名 → 展开状态的记忆表，用于重建后恢复折叠状态；
        /// 传 <c>null</c> 表示全部展开。空名分组不参与记忆。
        /// </param>
        /// <param name="categoryOrder">
        /// 分类显示顺序；传 <c>null</c> 或空列表表示完全按首次出现顺序排列。
        /// </param>
        internal static ObservableCollection<PropertyGroup> Build(
            IEnumerable<PropertyItem> items,
            PropertyGroupMode mode,
            IDictionary<string, bool> expandedStates,
            IList categoryOrder)
        {
            List<PropertyItem> source = new List<PropertyItem>();

            if (items != null)
            {
                foreach (PropertyItem item in items)
                {
                    if (item != null)
                    {
                        source.Add(item);
                    }
                }
            }

            ObservableCollection<PropertyGroup> groups = new ObservableCollection<PropertyGroup>();

            if (mode != PropertyGroupMode.Categorized)
            {
                source.Sort((mode == PropertyGroupMode.Alphabetical)
                    ? PropertyItemComparer.Alphabetical
                    : PropertyItemComparer.DeclarationOrder);

                groups.Add(new PropertyGroup(string.Empty, source, true));
                return groups;
            }

            // 第一趟：按传入顺序（属性声明顺序）记录分类首次出现，并分桶。
            List<string> categorySequence = new List<string>();
            Dictionary<string, List<PropertyItem>> buckets = new Dictionary<string, List<PropertyItem>>(StringComparer.Ordinal);

            for (int i = 0; i < source.Count; i++)
            {
                PropertyItem item = source[i];
                string category = item.Category;
                if (string.IsNullOrEmpty(category))
                {
                    category = PropertyMetadataResolver.UncategorizedName;
                }

                List<PropertyItem> bucket;
                if (!buckets.TryGetValue(category, out bucket))
                {
                    bucket = new List<PropertyItem>();
                    buckets.Add(category, bucket);
                    categorySequence.Add(category);
                }

                bucket.Add(item);
            }

            // 第二趟：决定分类输出顺序。
            List<string> finalOrder = ResolveCategoryOrder(categorySequence, buckets, categoryOrder);

            // 第三趟：组内排序并输出。
            for (int i = 0; i < finalOrder.Count; i++)
            {
                string name = finalOrder[i];
                List<PropertyItem> bucket = buckets[name];
                bucket.Sort(PropertyItemComparer.DeclarationOrder);

                groups.Add(new PropertyGroup(name, bucket, ResolveExpanded(name, expandedStates)));
            }

            return groups;
        }

        /// <summary>
        /// 显式顺序优先；显式列表中不存在于当前对象的分类被跳过；
        /// 未列入的分类按首次出现顺序追加在末尾。
        /// </summary>
        private static List<string> ResolveCategoryOrder(
            List<string> categorySequence,
            Dictionary<string, List<PropertyItem>> buckets,
            IList categoryOrder)
        {
            List<string> finalOrder = new List<string>(categorySequence.Count);

            if ((categoryOrder == null) || (categoryOrder.Count == 0))
            {
                finalOrder.AddRange(categorySequence);
                return finalOrder;
            }

            HashSet<string> emitted = new HashSet<string>(StringComparer.Ordinal);

            for (int i = 0; i < categoryOrder.Count; i++)
            {
                string wanted = categoryOrder[i] as string;
                if (string.IsNullOrEmpty(wanted) || !buckets.ContainsKey(wanted))
                {
                    continue;
                }

                if (emitted.Add(wanted))
                {
                    finalOrder.Add(wanted);
                }
            }

            for (int i = 0; i < categorySequence.Count; i++)
            {
                string name = categorySequence[i];
                if (emitted.Add(name))
                {
                    finalOrder.Add(name);
                }
            }

            return finalOrder;
        }

        private static bool ResolveExpanded(string name, IDictionary<string, bool> expandedStates)
        {
            if (string.IsNullOrEmpty(name) || (expandedStates == null))
            {
                return true;
            }

            bool isExpanded;
            return expandedStates.TryGetValue(name, out isExpanded) ? isExpanded : true;
        }
    }
}
