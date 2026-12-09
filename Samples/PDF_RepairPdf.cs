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
    public class PDF_RepairPdf()
    {
        /// <summary>
        /// if pdf is corrupted will be repaired
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <returns></returns>
        public static byte[] GetFileRepaired(string filename,SecureString pwd)
        {
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(filename, Utilities.SecureStringToString(pwd));
                byte[] repaired;
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {

                    repaired = pdfSdkEngine.repairDocument();
                }
                catch (InvalidLicenseException)
                {
                    /// Component have not the license
                    repaired = null;
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Error :" + ex.Message);
                    repaired = null;
                }
                pdfSdkEngine.closeDocument();
                pdfSdkEngine.Dispose();
                return repaired;
            }
            catch (OpenPDFException ex)
            {
                MessageBox.Show("Error :" + ex.Message);

                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error :" + ex.Message);

                return null;
            }
        }
    }
}
