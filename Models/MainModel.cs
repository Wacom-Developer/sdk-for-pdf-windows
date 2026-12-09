using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PdfDemo.Models
{
    public class FS_RECTF
    {
        // The x-coordinate of the left-top corner.
        internal float left;
        // The y-coordinate of the left-top corner.
        internal float top;
        // The x-coordinate of the right-bottom corner.
        internal float right;
        // The y-coordinate of the right-bottom corner.
        internal float bottom;
    }

    #region class PointAnnot
    public class PointAnnot
        {
        internal int stroke; // Stroke Number
        internal int X;     // X;
        internal int Y;     // Y;
    }

    #endregion // class PointAnnot



}
