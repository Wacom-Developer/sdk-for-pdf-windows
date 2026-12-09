using PdfDemo.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WacomPDFSDK;

namespace PdfDemo.Samples
{
    public class PDF_NumberOfPages()
    {
        /// <summary>
        /// Return the number of pages contained in a pdf
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <returns></returns>
        public static int GetNumPages(string fileName,SecureString pwd)
        {
            int numPages = 0;
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    numPages = pdfSdkEngine.getPageCount();
                }
                catch (InvalidLicenseException ex)
                {
                    /// Component have not the license
                    MessageBox.Show("Error :" + ex.Message);
                    numPages = 0;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error :" + ex.Message);
                    numPages = 0;
                }
                pdfSdkEngine.closeDocument();
                pdfSdkEngine.Dispose();
                return numPages;
            }
            catch (OpenPDFException ex)
            {
                MessageBox.Show("Error :"+ ex.Message);

                return numPages;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error :" + ex.Message);
                return numPages;
            }

        }
    }
}
