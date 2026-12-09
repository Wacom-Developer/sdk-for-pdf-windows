using PdfDemo.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WacomPDFSDK;

namespace PdfDemo.Samples
{
    public class PDF_OpenPdf()
    {
        /// <summary>
        /// how to implement the open for an encrypted pdf 
        /// Pdf can have user password and owner password
        /// </summary>
        /// <param name="fileName">Pdf file name</param>
        /// <param name="password">user pdf password</param>
        /// <returns></returns>
        public static  StringBuilder FileOpen(string fileName, SecureString password)
        {
            PDFEngine pdfSdkEngine;
            StringBuilder sb = new StringBuilder();
            try
            {
                string pwd = Utilities.SecureStringToString(password);
                pdfSdkEngine = PDFEngine.LoadDocument(fileName, pwd);
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    if (pwd == null || pwd.Length == 0)
                    {
                        // the document has been loaded, so there is no user password
                        // Check if it is encrypted and request owner password if you need apply pdf restriction.
                        // and get the possibility of open it with owner password.
                        DocumentInfo documentInfo = pdfSdkEngine.getDocumentInfo();
                        if (documentInfo.ownerPasswordRequired)
                        {
                            pdfSdkEngine.closeDocument();
                            pdfSdkEngine.Dispose();
                            // request owner securestring pwd and convert in string
                            // string ownpwd = SecureStringToString(password)
                            sb.Append("Required Owner PWD");
                            string ownpwd = "ownpwd";
                            // Test password entered by user by trying to load document again.
                            pdfSdkEngine = PDFEngine.LoadDocument(fileName, ownpwd);
                        }
                    }

                }
                catch (InvalidLicenseException lic_ex)
                {
                    /// Component have not the license
                    sb.Clear();
                    sb.Append("License Invalid :");
                    sb.Append(lic_ex.Message);
                    sb.Append(Environment.NewLine);
                }
                pdfSdkEngine.closeDocument();
                pdfSdkEngine.Dispose();
            }

            catch (OpenPDFException ex)
            {
                sb.Clear();
                sb.Append("Error :");
                sb.Append(ex.Message);
                sb.Append(Environment.NewLine);
                //needs a password
                //Request a password and try to open again
            }
            catch (Exception ex)
            {
                sb.Clear();
                sb.Append("Error :");
                sb.Append(ex.Message);
                sb.Append(Environment.NewLine);
            }
            return sb;
        }


    }
}
