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
    public class PDF_Hash()
    {
        /// <summary>
        /// Retrive the pdf hash usable for the signature binding
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <returns></returns>
        public static StringBuilder GetHash(string filename,SecureString pwd)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(filename, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    var documentHash = pdfSdkEngine.getDocumentHash(HashType.SHA512);
                    string b64 = Convert.ToBase64String(documentHash.getData());
                    sb.Append("Hash : Type - ");
                    sb.Append(documentHash.getType());
                    sb.Append(" - Doc Lenght: ");
                    sb.Append(documentHash.getDocumentLength());
                    sb.Append(" - Data: ");
                    sb.Append(b64);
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
                    sb.Append("Error :");
                    sb.Append(ex.Message);
                    sb.Append(Environment.NewLine);
                }
                pdfSdkEngine.closeDocument();
                pdfSdkEngine.Dispose();
                return sb;
            }
            catch (OpenPDFException ex)
            {
                sb.Append("Error :");
                sb.Append(ex.Message);
                sb.Append(Environment.NewLine);
                sb.Clear();
                return sb;
            }
            catch (Exception ex)
            {
                sb.Clear();
                sb.Append("Error :");
                sb.Append(ex.Message);
                sb.Append(Environment.NewLine);
                return sb;
            }
        }
    }
}
