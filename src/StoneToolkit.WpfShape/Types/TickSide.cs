using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StoneToolkit.WpfShape.Types
{
    /// <summary>
    /// 刻度贴靠的矩形边。刻度恒朝矩形内部延伸，刻度值恒贴在对边。
    /// </summary>
    public enum TickSide
    {
        /// <summary>
        /// 刻度贴左边（垂直）/ 下边（水平），刻度值贴右边（垂直）/ 上边（水平）。
        /// </summary>
        LeftOrBottom,

        /// <summary>
        /// 刻度贴右边（垂直）/ 上边（水平），刻度值贴左边（垂直）/ 下边（水平）。
        /// </summary>
        RightOrTop
    }
}
