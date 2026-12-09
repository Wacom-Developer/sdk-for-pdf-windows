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
    public class PDF_RenderPages()
    {
        /// <summary>
        /// Render pdf page as image
        /// Ration is not respected, image will be scratch if size provided doesn't respect the ratio
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="pageNum">page number</param>
        /// <param name="renderAnnot">if render pdf annotation or not</param>
        /// <param name="imageWidth">image width</param>
        /// <param name="imageHeight">image height</param>
        /// <returns></returns>
        public static byte[] GetPageImage(string fileName,SecureString pwd,  int pageNum, bool renderAnnot, int imageWidth, int imageHeight)
        {
            try
            {
                byte[] imageData;
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {

                    pdfSdkEngine.openPage(pageNum);
                    int pdfWidth = (int)pdfSdkEngine.getPageWidth();
                    int pdfHeight = (int)pdfSdkEngine.getPageHeight();
                    if (imageWidth == 0) imageWidth = pdfWidth;
                    if (imageHeight == 0) imageHeight = pdfHeight;
                    imageData = new byte[imageWidth * imageHeight * 4];

                    pdfSdkEngine.renderPage(imageData, imageWidth, imageHeight, imageWidth * 4, 0, 0, imageWidth, imageHeight, renderAnnot, PixelsFormat.Bitmap_BGRA);
                    pdfSdkEngine.closePage();
                }
                catch (InvalidLicenseException ex)
                {
                    /// Component have not the license
                    imageData = null;
                    MessageBox.Show("Error :" + ex.Message);
                }
                catch (PageNotOpenException ex)
                {
                    MessageBox.Show("Page Not Opened or Doesn't exist :" + ex.Message);
                    imageData = null;
                }
                catch (Exception ex)
                {
                    imageData = null;
                    MessageBox.Show("Error :" + ex.Message);
                }
                pdfSdkEngine.closeDocument();
                pdfSdkEngine.Dispose();
                return imageData;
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
