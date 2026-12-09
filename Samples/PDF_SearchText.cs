using PdfDemo.Helpers;
using PdfDemo.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Security;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.TextFormatting;
using System.Windows.Shapes;
using WacomPDFSDK;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace PdfDemo.Samples
{
    public class PDF_SearchText()
    {
        //This is a class that it is returned when search text inside the PDF,
        //it contains the pageNum, the occurence index inside the page and a TextSearchRect array with all the bounds of the text
        //if you are looking for words(string) that it is on two lines, the first line is complete and the second one not, so we get two rects, one for the first line and one for the second line

        /// <summary>
        /// Find in the pdf text and provide the text bound
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="textFind">text to search</param>
        /// <param name="caseSensitive">boolean for tak in account case sensitivity</param>
        /// <param name="wholeWord">find complete word</param>
        /// <param name="onlyFirst">find only the first</param>
        /// <returns></returns>
        public static StringBuilder getTextArea(string filename,SecureString pwd, string textFind, bool caseSensitive, bool wholeWord, bool onlyFirst)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(filename, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    int page = 0;
                    WacomPDFSDK.TextSearch textSearch = pdfSdkEngine.findText(textFind, caseSensitive, wholeWord, onlyFirst);
                    TextSearchInfo textSearchInfo = textSearch.getNext();
                    while (!textSearchInfo.invalid)
                    {
                        page = textSearchInfo.page;
                        // union of all rectangles
                        FS_RECTF foundRect = new FS_RECTF();
                        foundRect.left = float.MaxValue;
                        foundRect.right = 0;
                        foundRect.top = 0;
                        foundRect.bottom = float.MaxValue;
                        for (int i = 0; i < textSearchInfo.textSearchRects.Count; i++)
                        {
                            TextSearchRect rect = textSearchInfo.textSearchRects[i];
                            if (rect.left < foundRect.left)
                            {
                                foundRect.left = rect.left;
                            }
                            if (rect.right > foundRect.right)
                            {
                                foundRect.right = rect.right;
                            }
                            if (rect.bottom < foundRect.bottom)
                            {
                                foundRect.bottom = rect.bottom;
                            }
                            if (rect.top > foundRect.top)
                            {
                                foundRect.top = rect.top;
                            }
                        }
                        sb.Append("Text Found at Page :" + textSearchInfo.page);
                        sb.Append(Environment.NewLine);
                        sb.Append("Text Occurrence :" + textSearchInfo.ocurrence);
                        sb.Append(Environment.NewLine);
                        sb.Append("Text Rect :");
                        sb.Append(Environment.NewLine);
                        sb.Append("top : " + foundRect.top);
                        sb.Append(Environment.NewLine);
                        sb.Append("left : " + foundRect.left);
                        sb.Append(Environment.NewLine);
                        sb.Append("right : " + foundRect.right);
                        sb.Append(Environment.NewLine);
                        sb.Append("bottom : " + foundRect.bottom);
                        sb.Append(Environment.NewLine);
                        sb.Append("-----------");
                        sb.Append(Environment.NewLine);
                        textSearchInfo = textSearch.getNext();
                    }
                }
                catch (InvalidLicenseException ex)
                {
                    /// Component have not the license
                    sb.Clear();
                    sb.Append("License Invalid :");
                    sb.Append(ex.Message);
                    sb.Append(Environment.NewLine);
                }

                catch (Exception ex)
                {
                    sb.Clear();
                    sb.Append("Error :");
                    sb.Append(ex.Message);
                    sb.Clear();
                }
                pdfSdkEngine.closeDocument();
                pdfSdkEngine.Dispose();
                return sb;
            }
            catch (OpenPDFException ex)
            {
                sb.Clear();
                sb.Append("Error :");
                sb.Append(ex.Message);
                return sb;
            }
            catch (Exception ex)
            {
                sb.Clear();
                sb.Append("Error :");
                sb.Append(ex.Message);
                return sb;
            }
        }
    }
}
