using PdfDemo.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace PdfDemo.Helpers
{
    public class Utilities
    {

        internal static uint ColorToUInt(System.Drawing.Color color)
        {
            return (uint)((color.R << 24) | (color.G << 16) | (color.B << 8) | color.A);
        }


        /// <summary>
        /// Convert secure string to string
        /// </summary>
        /// <param name="str">secure pwd</param>
        /// <returns>pwd</returns>
        public static string SecureStringToString(SecureString str)
        {
            if (str == null || str.Length == 0) return null;

            IntPtr strPtr = IntPtr.Zero;
            try
            {
                strPtr = Marshal.SecureStringToGlobalAllocUnicode(str);
                return Marshal.PtrToStringUni(strPtr);
            }
            finally
            {
                Marshal.ZeroFreeGlobalAllocUnicode(strPtr);
            }
        }
    }
}
