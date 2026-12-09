using PdfDemo.Helpers;
using System;
using System.Collections.Generic;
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
    public class PDF_FilePermission()
    {


        /// <summary>
        /// Explain how to use certification level and document permission
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">user pdf password</param>
        /// <returns></returns>
        public static StringBuilder DetermineFilePermissions(string fileName, SecureString password)
        {
            bool CanSign = false;
            bool CanSignPreDefined = false;
            bool CanAddSigArea = false;
            bool CanDraw = false;
            bool CanComment = false;
            bool CanFormFill = false;
            bool CanPrint = false;
            bool CanPrintHQ = false;

            StringBuilder sb = new StringBuilder();
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(fileName, Utilities.SecureStringToString(password));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    // Work out settings from any certification.        
                    int certifyLevel = 0;

                    switch (pdfSdkEngine.getCertificationLevel())
                    {
                        case CertificationMode.NO_CHANGES_ALLOWED: certifyLevel = 1; break;
                        case CertificationMode.FILLING_FORMS: certifyLevel = 2; break;
                        case CertificationMode.ADDING_ANNOTATIONS: certifyLevel = 3; break;
                    }

                    CanSign = certifyLevel == 0 || certifyLevel == 3;
                    CanSignPreDefined = CanSign || certifyLevel == 2;
                    CanDraw = certifyLevel == 0 || certifyLevel == 3;
                    CanComment = certifyLevel == 0 || certifyLevel == 3;
                    CanFormFill = certifyLevel == 0 || certifyLevel == 2 || certifyLevel == 3;
                    CanPrint = true;
                    CanPrintHQ = true;

                    DocumentInfo documentInfo = pdfSdkEngine.getDocumentInfo();
                    // Identify owner permission
                    if (documentInfo.encrypted && !documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitAll))
                    {

                        // Adding a signature, signature area both ‘Modify content’ and ‘Commenting’ permissions.
                        CanSign = CanSign && (documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitModifyDocument) &&
                                              documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitAnnotations));

                        // Signing a pre-defined signature area requires either ‘Modify content’, ‘Commenting’ or ‘Fill form fields’ permission.
                        CanSignPreDefined = CanSignPreDefined && (documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitFormsFill) ||
                                                                  documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitAnnotations) ||
                                                                  documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitModifyDocument));

                        // Adding , deleting or modifying ink annotations and sticky notes requires ‘Commenting’ permission.
                        CanDraw = CanDraw && documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitAnnotations);
                        CanComment = CanComment && documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitAnnotations);

                        // Filling or modifying form fields requires either ‘Modify content’, ‘Commenting’ or ‘Fill form fields’ permission.
                        CanFormFill = CanFormFill && (documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitFormsFill) ||
                                                      documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitAnnotations) ||
                                                      documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitModifyDocument));

                        CanPrint = CanPrint && documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitPrint);
                        CanPrintHQ = CanPrintHQ && documentInfo.permissions.hasPermission(WacomPDFSDK.PdfUserAccessPermission.PermitFullQualityPrint);
                    }
                    CanAddSigArea = CanSign && !pdfSdkEngine.isSigned();
                    sb.Append("CanSign :");
                    sb.Append(CanSign);
                    sb.Append(Environment.NewLine);
                    sb.Append("CanSignPreDefined :");
                    sb.Append(CanSignPreDefined);
                    sb.Append(Environment.NewLine);
                    sb.Append("CanDraw :");
                    sb.Append(CanDraw);
                    sb.Append(Environment.NewLine);
                    sb.Append("CanComment :");
                    sb.Append(CanComment);
                    sb.Append(Environment.NewLine);
                    sb.Append("CanFormFill :");
                    sb.Append(CanFormFill);
                    sb.Append(Environment.NewLine);
                    sb.Append("CanPrint :");
                    sb.Append(CanPrint);
                    sb.Append(Environment.NewLine);
                    sb.Append("CanPrintHQ :");
                    sb.Append(CanPrintHQ);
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
