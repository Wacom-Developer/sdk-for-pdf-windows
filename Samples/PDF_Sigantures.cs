using PdfDemo.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.IsolatedStorage;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WacomPDFSDK;

namespace PdfDemo.Samples
{
    public class PDF_Sigantures()
    {
        /// <summary>
        /// Retrieve all signature in the document
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <returns></returns>
        ///
        public static StringBuilder GetSignatures(string fileName,SecureString pwd)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    int pdfNumberOfPages = pdfSdkEngine.getPageCount();
                    for (int page = 1; page <= pdfNumberOfPages; page++)
                    {
                        pdfSdkEngine.openPage(page);
                        Signature[] signatures = pdfSdkEngine.getSignatures();
                        for (int i = 0; i < signatures.Length; i++)
                        {
                            Signature signature = signatures[i];
                            sb.Append("Signature Name : " + signature.getName());
                            sb.Append(Environment.NewLine);
                            sb.Append("Sign Status : " + signature.getSigningStatus());
                            sb.Append(Environment.NewLine);
                            if (signature.getSigningStatus() == SigningStatus.NO_SIGNED)
                            {
                                sb.Append("Signature Name : " + signature.getName());
                                sb.Append(Environment.NewLine);
                                sb.Append("page : " + signature.getPageIndex()[0]);
                                sb.Append(Environment.NewLine);
                            }
                            else
                            {
                                sb.Append("Signature Name : " + signature.getName());
                                sb.Append(Environment.NewLine);
                                bool isValid = signature.getSigningStatus() == SigningStatus.VALID || signature.getSigningStatus() == SigningStatus.UNKNOWN;
                                sb.Append("Is Valid : " + isValid);
                                sb.Append(Environment.NewLine);
                                bool hasUpdates = signature.getSigningStatus() == SigningStatus.UNKNOWN;
                                sb.Append("Has Updates : " + hasUpdates);
                                sb.Append(Environment.NewLine);

                                if (!isValid)
                                {
                                    sb.Append("Signature Corrupted ");
                                    sb.Append(Environment.NewLine);
                                }
                                else
                                {
                                    sb.Append(hasUpdates ? "Document modified after the signature" : "Signature Valid ");
                                    sb.Append(Environment.NewLine);
                                }
                                sb.Append("page : " + signature.getPageIndex()[0]);
                                sb.Append(Environment.NewLine);
                                sb.Append("Signatory : " + signature.getSignatory());
                                sb.Append(Environment.NewLine);
                                sb.Append("Reason : " + signature.getReason());
                                sb.Append(Environment.NewLine);
                                sb.Append("Contact : " + signature.getContactInfo());
                                sb.Append(Environment.NewLine);
                                sb.Append("Location : " + signature.getLocation());
                                sb.Append(Environment.NewLine);
                                sb.Append("Sign Date : " + signature.getSigningDate());
                                sb.Append(Environment.NewLine);
                                try
                                {
                                    byte[] metaData = signature.getMetaData();
                                    sb.Append("MetaData : " + System.Text.Encoding.UTF8.GetString(metaData));
                                    sb.Append(Environment.NewLine);
                                }
                                catch (Exception)
                                {
                                }
                                sb.Append("DigitalId : " + signature.getCertificateIssuer());
                                sb.Append(Environment.NewLine);
                            }
                            sb.Append("Annotation Rect : ");
                            sb.Append(Environment.NewLine);
                            sb.Append("Top : " + signature.getRect().top);
                            sb.Append(Environment.NewLine);
                            sb.Append("Left : " + signature.getRect().left);
                            sb.Append(Environment.NewLine);
                            sb.Append("Right : " + signature.getRect().right);
                            sb.Append(Environment.NewLine);
                            sb.Append("Bottom : " + signature.getRect().bottom);
                            sb.Append(Environment.NewLine);
                            sb.Append("------------------");
                        }
                        pdfSdkEngine.closePage();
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
        /// <summary>
        /// Add and Empty Signature Field
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="numPage">page number</param>
        /// <param name="rect">rectangle area where create</param>
        /// <param name="fieldName">signature field name</param>
        /// <returns>pdf updated</returns>
        public static byte[] AddNewSignatures(string fileName,SecureString pwd, int numPage, RectF rect, string SignatureName)
        {
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(pwd));
                byte[] data;
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    pdfSdkEngine.openPage(numPage);
                    //      For create automatically a signature name use this method
                    //      string SigName = pdfSdkEngine.createSignatureField(numPage, rect.left, rect.bottom, (rect.right - rect.left), (rect.top - rect.bottom), 0);
                    string SigName = pdfSdkEngine.createSignatureField(SignatureName, numPage, rect.left, rect.bottom, (rect.right - rect.left), (rect.top - rect.bottom), 0);
                    pdfSdkEngine.closePage();
                    data = pdfSdkEngine.saveDocument();
                }
                catch (InvalidLicenseException ex)
                {
                    /// Component have not the license
                    data = null;
                    MessageBox.Show("Error :" + ex.Message);
                }
                catch (PageNotOpenException ex)
                {
                    MessageBox.Show("Page Not Opened or Doesn't exist :" + ex.Message);
                    data = null;
                }
                catch (Exception ex)
                {
                    data = null;
                    MessageBox.Show("Error :" + ex.Message);
                }
                pdfSdkEngine.closeDocument();
                pdfSdkEngine.Dispose();
                return data;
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
