using PdfDemo.Helpers;
using PdfDemo.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Cryptography.Pkcs;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media;
using WacomPDFSDK;

namespace PdfDemo.Samples
{
    public class Pdf_SignDoc()
    {
        /// <summary>
        /// Apply Signature to an existing Signature Field
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="signatureName">signature name</param>
        /// <param name="signInfo">if add signature info or not</param>
        /// <returns>pdf updated</returns>
        public static byte[] SignExisting(string fileName, SecureString pwd, string signatureName, bool signInfo, bool keyStore)
        {
            byte[] data = null;
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    FormField formField = null;
                    int pdfNumberOfPages = pdfSdkEngine.getPageCount();
                    for (int i = 1; i <= pdfNumberOfPages; i++)
                    {
                        pdfSdkEngine.openPage(i);
                        formField = pdfSdkEngine.getFormField(signatureName);
                        if (formField != null)
                        {
                            break;
                        }
                        pdfSdkEngine.closePage();
                    }
                    if (formField != null && formField.getFormType() == FormType.SIGNATURE)
                    {
                        string now = PdfDateTimeHelper.PDFDateTimeStringToHumanReadableString(PdfDateTimeHelper.DateTimeToPDFString(DateTime.Now));
                        string sigText = File.ReadAllText("Resource/signature.txt");
                        sigText = sigText.Replace("\r", "").Replace("\n", ""); // Remove all CR & LF from sigText.
                        SignatureData signatureData = new SignatureData();
                        signatureData.signatoryName = "Who Sign";
                        signatureData.signingReason = "Reason for Sign";

                        if (!pdfSdkEngine.isSigned())
                        {
                            signatureData.certificationMode = CertificationMode.ADDING_ANNOTATIONS;
                        }
                        signatureData.image = (Bitmap)Bitmap.FromFile("Resource/signature.png");
                        signatureData.drawSigObj = false;
                        signatureData.fieldName = formField.getName();
                        signatureData.metaData = sigText; // if you don't wont embed biometric data set to null;
                        signatureData.rotation = pdfSdkEngine.getPageRotation();
                        signatureData.drawTextInfo = signInfo;

                        //
                        byte[] certificateData = null;
                        string certificatePass = null;
                        if (keyStore)
                        {
                            signatureData.signExternal = ExternalSignFromWindows;
                        }
                        else
                        {
                            certificateData = File.ReadAllBytes("Resource/DemoSignCert.p12");
                            certificatePass = "123456789";
                        }
                        pdfSdkEngine.signDocument(signatureData, certificateData, certificatePass, 0, 0, 0, 0);
                        pdfSdkEngine.closePage();
                        data = pdfSdkEngine.saveDocument();
                    }
                }

                catch (InvalidLicenseException ex)
                {
                    /// Component have not the license
                    data = null;
                    MessageBox.Show("Error :" + ex.Message);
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
                return  null;
            }
        }

        /// <summary>
        /// Apply Signature to an existing Signature Field doing the rendering from fss
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="signatureName">signature name</param>
        /// <param name="signInfo">if add signature info or not</param>
        /// <returns>pdf updated</returns>

        public static byte[] SignExistingAutoRendering(string fileName, SecureString pwd, string signatureName, bool signInfo, bool keyStore)
        {
            byte[] data = null;
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    // Retrieve the Signature Field
                    FormField formField = null;
                    int pdfNumberOfPages = pdfSdkEngine.getPageCount();
                    for (int i = 1; i <= pdfNumberOfPages; i++)
                    {
                        pdfSdkEngine.openPage(i);
                        formField = pdfSdkEngine.getFormField(signatureName);
                        if (formField != null)
                        {
                            break;
                        }
                        pdfSdkEngine.closePage();
                    }
                    if (formField != null && formField.getFormType() == FormType.SIGNATURE)
                    {
                        string now = PdfDateTimeHelper.PDFDateTimeStringToHumanReadableString(PdfDateTimeHelper.DateTimeToPDFString(DateTime.Now));
                        string sigText = File.ReadAllText("Resource/signature.txt");
                        sigText = sigText.Replace("\r", "").Replace("\n", ""); // Remove all CR & LF from sigText.
                        SignatureData signatureData = new SignatureData();
                        signatureData.signatoryName = "Who Sign";
                        signatureData.signingReason = "Reason for Sign";
                        signatureData.signatureText = sigText; //pdf library will create the image from fss
                        if (!pdfSdkEngine.isSigned())
                        {
                            signatureData.certificationMode = CertificationMode.ADDING_ANNOTATIONS;
                        }
                        signatureData.drawSigObj = true;
                        signatureData.minInkWidth = 1.5f;
                        signatureData.maxInkWidth = 3.5f;

                        System.Windows.Media.Color colour = Colors.Black;
                        signatureData.inkColor = (colour.R << 16) + (colour.G << 8) + colour.B;
                        signatureData.fieldName = formField.getName();

                        signatureData.fontName = FontName.CourierNew;
                        signatureData.metaData = sigText; // if you don't wont embed biometric data set to null;
                        signatureData.rotation = pdfSdkEngine.getPageRotation();
                        signatureData.drawTextInfo = signInfo;
                        byte[] certificateData = null;
                        string certificatePass = null;
                        if (keyStore)
                        {
                            signatureData.signExternal = ExternalSignFromWindows;
                        }
                        else
                        {
                            certificateData = File.ReadAllBytes("Resource/DemoSignCert.p12");
                            certificatePass = "123456789";
                        }
                        try
                        {
                            pdfSdkEngine.signDocument(signatureData, certificateData, certificatePass, 0, 0, 0, 0);
                            pdfSdkEngine.closePage();
                            return pdfSdkEngine.saveDocument();
                        }
                        catch (Exception ex)
                        {

                            data = null;
                        }
                    }
                }

                catch (InvalidLicenseException ex)
                {
                    /// Component have not the license
                    data = null;
                    MessageBox.Show("Error :" + ex.Message);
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



        /// <summary>
        /// Create a new Signature 
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="page">page where create the signature</param>
        /// <param name="signInfo">if add signature info or not</param>
        /// <param name="signRect">rectangle area where create</param>
        /// <returns>pdf updated</returns>
        public static byte[] SignNewField(string fileName, SecureString pwd, int page, bool signInfo, RectF signRect, bool keyStore)
        {
            byte[] data = null;
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    try
                    {
                        pdfSdkEngine.openPage(page);

                        string now = PdfDateTimeHelper.PDFDateTimeStringToHumanReadableString(PdfDateTimeHelper.DateTimeToPDFString(DateTime.Now));
                        string sigText = File.ReadAllText("Resource/signature.txt");
                        sigText = sigText.Replace("\r", "").Replace("\n", ""); // Remove all CR & LF from sigText.
                        SignatureData signatureData = new SignatureData();
                        signatureData.signatoryName = "Who Sign";
                        signatureData.signingReason = "Reason for Sign";

                        if (!pdfSdkEngine.isSigned())
                        {
                            signatureData.certificationMode = CertificationMode.ADDING_ANNOTATIONS;
                        }
                        signatureData.image = (Bitmap)Bitmap.FromFile("Resource/signature.png");
                        signatureData.drawSigObj = false;
                        signatureData.metaData = sigText; // if you don't wont embed biometric data set to null;
                        signatureData.rotation = pdfSdkEngine.getPageRotation();
                        signatureData.drawTextInfo = signInfo;

                        //
                        byte[] certificateData = null;
                        String certificatePass = null;
                        if (keyStore)
                        {
                            signatureData.signExternal = ExternalSignFromWindows;
                        }
                        else
                        {
                            certificateData = File.ReadAllBytes("Resource/DemoSignCert.p12");
                            certificatePass = "123456789";
                        }
                        pdfSdkEngine.signDocument(signatureData, certificateData, certificatePass, signRect.left, signRect.bottom, signRect.right, signRect.top);
                        pdfSdkEngine.closePage();
                        data = pdfSdkEngine.saveDocument();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error :" + ex.Message);
                        data = null;
                    }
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




        /// <summary>
        /// Create a new Signature doing the rendering from fss
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="page">page where create the signature</param>
        /// <param name="signInfo">if add signature info or not</param>
        /// <param name="signRect">rectangle area where create</param>
        /// <returns>pdf updated</returns>
        public static byte[] SignNewFieldAutorendering(string fileName, SecureString pwd, int page, bool signInfo, RectF signRect, bool keyStore)
        {
            byte[] data = null;
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {

                    pdfSdkEngine.openPage(page);

                    string now = PdfDateTimeHelper.PDFDateTimeStringToHumanReadableString(PdfDateTimeHelper.DateTimeToPDFString(DateTime.Now));
                    string sigText = File.ReadAllText("Resource/signature.txt");
                    sigText = sigText.Replace("\r", "").Replace("\n", ""); // Remove all CR & LF from sigText.


                    SignatureData signatureData = new SignatureData();
                    signatureData.signatoryName = "Name Signer";
                    signatureData.signingReason = "Test Sign Pdf Lib";
                    signatureData.signatureText = sigText; // pdf library will create the image from fss 
                    if (!pdfSdkEngine.isSigned())
                    {
                        signatureData.certificationMode = CertificationMode.ADDING_ANNOTATIONS;
                    }
                    signatureData.drawSigObj = true;
                    signatureData.minInkWidth = 1.5f;
                    signatureData.maxInkWidth = 3.5f;

                    System.Windows.Media.Color colour = Colors.Black;
                    signatureData.inkColor = (colour.R << 16) + (colour.G << 8) + colour.B;

                    signatureData.fontName = FontName.CourierNew;
                    signatureData.metaData = sigText; // if you don't wont embed biometric data set to null;
                    signatureData.rotation = pdfSdkEngine.getPageRotation();
                    signatureData.drawTextInfo = signInfo;
                    byte[] certificateData = null;
                    String certificatePass = null;
                    if (keyStore)
                    {
                        signatureData.signExternal = ExternalSignFromWindows;
                    }
                    else
                    {
                        certificateData = File.ReadAllBytes("Resource/DemoSignCert.p12");
                        certificatePass = "123456789";
                    }
                    pdfSdkEngine.signDocument(signatureData, certificateData, certificatePass, signRect.left, signRect.bottom, signRect.right, signRect.top);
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


        /// <summary>
        /// Method for use a certificate hosted in the Windows Key Store
        /// </summary>
        /// <param name="dataPtr"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        private static String ExternalSignFromWindows(IntPtr dataPtr, int size)
        {
            byte[] dataToSign = new byte[size];
            Marshal.Copy(dataPtr, dataToSign, 0, size);
            //Used the serialcode for "Resource/DemoSignCert.p12" loaded in Windows Key Store
            Certificate m_certificate = CertificateHelper.LoadFromCurrentUserStore("00ac5a68fb57bbb5b86e6de23fc1f957");
            if (m_certificate == null)
            {
                m_certificate = CertificateHelper.LoadFromLacalMachineStore("00ac5a68fb57bbb5b86e6de23fc1f957");
            }
            byte[] pkcs7Message = SignMsg(dataToSign, m_certificate.X509Cert, true);
            StringBuilder hex = new StringBuilder(pkcs7Message.Length * 2);
            foreach (byte b in pkcs7Message)
            {
                hex.AppendFormat("{0:x2}", b);
            }
            return hex.ToString();
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataPtr"></param>
        /// <param name="size"></param>
        /// <returns></returns>
        /*private String ExternalSignFromHsm(IntPtr dataPtr, int size)
        //{
        // Implement  HSM method 
        // 
        //}
        */

        /// <summary>
        /// Sign the message with the private key of the signer.
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="signerCert">private key</param>
        /// <param name="detached"></param>
        /// <returns></returns>
        private static byte[] SignMsg(Byte[] msg, X509Certificate2 signerCert, bool detached)
        {
            ContentInfo contentInfo = new ContentInfo(msg);
            SignedCms signedCms = new SignedCms(contentInfo, detached);
            CmsSigner cmsSigner = new CmsSigner(signerCert);
            cmsSigner.IncludeOption = X509IncludeOption.EndCertOnly;
            signedCms.ComputeSignature(cmsSigner, false);
            return signedCms.Encode();
        }

    }
}
