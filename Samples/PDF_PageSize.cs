using PdfDemo.Helpers;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WacomPDFSDK;
using Size = System.Drawing.Size;

namespace PdfDemo.Samples
{
    public class PDF_PageSize()
    {
        /// <summary>
        /// Provide the page Size
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <returns></returns>
        public static List<Size> GetPagesSize(string fileName,SecureString pwd)
        {
            List<Size> pagesSize = new List<Size>();
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    int pdfNumberOfPages = pdfSdkEngine.getPageCount();
                    for (int i = 1; i <= pdfNumberOfPages; i++)
                    {
                        pdfSdkEngine.openPage(i);
                        Size size = new Size();
                        size.Width = (int)pdfSdkEngine.getPageWidth();
                        size.Height = (int)pdfSdkEngine.getPageHeight();
                        pagesSize.Add(size);
                        pdfSdkEngine.closePage();
                    }
                }
                catch (InvalidLicenseException ex)
                {
                    /// Component have not the license
                    pagesSize.Clear();
                    MessageBox.Show("Error :" + ex.Message);
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Error :" + ex.Message);
                    pagesSize.Clear();
                }
                pdfSdkEngine.closeDocument();
                pdfSdkEngine.Dispose();
                return pagesSize;
            }
            catch (OpenPDFException ex)
            {
                MessageBox.Show("Error :" + ex.Message);
                pagesSize.Clear();
                return pagesSize;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error :" + ex.Message);
                pagesSize.Clear();
                return pagesSize;
            }
        }
    }
}
