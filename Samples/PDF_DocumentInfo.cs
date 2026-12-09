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
    public class PDF_DocumentInfo
    {
        /// <summary>
        /// Provide all document informations
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <returns></returns>
        public static StringBuilder GetDocumentInfo(string fileName,SecureString pwd)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    DocumentInfo docInfo = pdfSdkEngine.getDocumentInfo();
                    sb.Append("Title : " + docInfo.title);
                    sb.Append(Environment.NewLine);
                    sb.Append("Subject : " + docInfo.subject);
                    sb.Append(Environment.NewLine);
                    sb.Append("Author : " + docInfo.author);
                    sb.Append(Environment.NewLine);
                    sb.Append("creator : " + docInfo.creator);
                    sb.Append(Environment.NewLine);
                    sb.Append("Creation Date : " + docInfo.creationDate);
                    sb.Append(Environment.NewLine);
                    sb.Append("Version : " + docInfo.version);
                    sb.Append(Environment.NewLine);
                    sb.Append("Encripted : " + docInfo.encrypted);
                    sb.Append(Environment.NewLine);
                    sb.Append("Encription Level : " + docInfo.encryptionLevel);
                    sb.Append(Environment.NewLine);
                    sb.Append("Keywords : " + docInfo.keywords);
                    sb.Append(Environment.NewLine);
                    sb.Append("Mod Date : " + docInfo.modDate);
                    sb.Append(Environment.NewLine);
                    sb.Append("Own Pwd Required : " + docInfo.ownerPasswordRequired);
                    sb.Append(Environment.NewLine);
                    sb.Append("User Pwd Required : " + docInfo.userPasswordRequired);
                    sb.Append(Environment.NewLine);
                    sb.Append("Producer : " + docInfo.producer);
                    sb.Append(Environment.NewLine);

                    //Permissions permissions = docInfo.permissions;
                    // for permission please refer to PDF_FilePermission.cs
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
                    sb.Append(Environment.NewLine);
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
                sb.Append(Environment.NewLine);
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


        /// <summary>
        /// Tell if Pdf is Signed or Not
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <returns></returns>
        public static StringBuilder IsSigned(string fileName, SecureString pwd)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    sb.Append("Pdf Is Signed : " );
                    sb.Append(pdfSdkEngine.isSigned());
                    sb.Append(Environment.NewLine);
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
                    sb.Append(Environment.NewLine);
                }
                pdfSdkEngine.closeDocument();
                pdfSdkEngine.Dispose();
                return sb;
            }
            catch (OpenPDFException ex)
            {
                MessageBox.Show("Error :" + ex.Message);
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
