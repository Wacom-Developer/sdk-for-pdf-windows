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
    public class PDF_FormFields()
    {
        /// <summary>
        /// Explain how to retrieve all type of FormFields
        /// </summary>
        /// <param name="fileName">Pdf File Name</param>
        /// <param name="password">pdf open password</param>
        /// <returns></returns>
        public static StringBuilder GetAllFormFields(string fileName, SecureString pwd)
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
                    for (int i = 1; i <= pdfNumberOfPages; i++)
                    {
                        pdfSdkEngine.openPage(i);
                        sb.Append("Page : " + i);
                        sb.Append(Environment.NewLine);
                        Annotation[] Annotations1 = pdfSdkEngine.getAnnotations();
                        sb.Append("Annotations : " + Annotations1.Length);
                        sb.Append(Environment.NewLine);
                        for (int j = 0; j < Annotations1.Length; j++)
                        {
                            Annotation annotation = Annotations1[j];
                            var annType = annotation.getAnnotationType();
                            sb.Append("AnnotationType : " + annType);
                            sb.Append(Environment.NewLine);

                            if (annType == AnnotationType.FORM_FIELD)
                            {
                                sb.Append("Annotation Name : " + annotation.getName());
                                sb.Append(Environment.NewLine);
                                FormField formField = (FormField)annotation;
                                sb.Append("Form Field : " + formField.getFormType());
                                sb.Append(Environment.NewLine);
                                switch (formField.getFormType())
                                {
                                    case FormType.TEXTFIELD:
                                        TextField textField = (TextField)annotation;
                                        sb.Append(Environment.NewLine);
                                        sb.Append("textField Field Name : " + textField.getName());
                                        sb.Append(Environment.NewLine);
                                        sb.Append("textField Field Value : " + textField.getValue());
                                        sb.Append(Environment.NewLine);
                                        break;
                                    case FormType.CHECKBOX:
                                        CheckBoxField chkBox = (CheckBoxField)annotation;
                                        sb.Append(Environment.NewLine);
                                        sb.Append("chkBox  Name : " + chkBox.getName());
                                        sb.Append(Environment.NewLine);
                                        sb.Append("chkBox  Value : " + chkBox.getValue());
                                        sb.Append(Environment.NewLine);
                                        sb.Append("chkBox  Checked : " + chkBox.isChecked());
                                        sb.Append(Environment.NewLine);
                                        break;
                                    case FormType.RADIOBUTTON:
                                        RadioButtonField radioButton = (RadioButtonField)annotation;
                                        sb.Append(Environment.NewLine);
                                        sb.Append("Radio  Group : " + radioButton.getName());
                                        sb.Append(Environment.NewLine);
                                        sb.Append("Radio  Checked : " + radioButton.getValue());
                                        sb.Append(Environment.NewLine);
                                        string[] optionsItems = radioButton.getOptionsValue();
                                        foreach (var item in optionsItems)
                                        {
                                            var OptRect = radioButton.getOptionRect(item);
                                            var fieldRect = radioButton.getRect();
                                            if ((OptRect.top == fieldRect.top)
                                                &&
                                                (OptRect.bottom == fieldRect.bottom)
                                                &&
                                                (OptRect.left == fieldRect.left)
                                                &&
                                                (OptRect.right == fieldRect.right)
                                                )
                                            {
                                                sb.Append("Radio  Item : " + item);
                                                break;
                                            }
                                        }
                                        sb.Append(Environment.NewLine);

                                        break;
                                    case FormType.SIGNATURE:
                                        Signature signature = (Signature)annotation;
                                        sb.Append(Environment.NewLine);
                                        sb.Append("Signature  Name : " + signature.getName());
                                        sb.Append(Environment.NewLine);
                                        sb.Append("Signature  Status : " + signature.getSigningStatus());
                                        sb.Append(Environment.NewLine);
                                        break;
                                    case FormType.DATEFIELD:
                                        DateField dateField = (DateField)annotation;
                                        sb.Append(Environment.NewLine);
                                        sb.Append("Date Name : " + dateField.getName());
                                        sb.Append(Environment.NewLine);
                                        //TODO
                                        // replace with getText once that it is available
                                        //sb.Append("Date  Value  : " + dateField.getText());
                                        sb.Append(Environment.NewLine);
                                        break;
                                    default:
                                        sb.Append("Form Field Name : " + formField.getName());
                                        sb.Append(Environment.NewLine);
                                        sb.Append("Form Field Value : " + formField.getValue());
                                        sb.Append(Environment.NewLine);
                                        break;
                                }
                                sb.Append("Mandatory : " + formField.isRequired());
                                sb.Append(Environment.NewLine);
                                sb.Append("Annotation Rect : ");
                                sb.Append(Environment.NewLine);
                                sb.Append("Top : " + annotation.getRect().top);
                                sb.Append(Environment.NewLine);
                                sb.Append("Left : " + annotation.getRect().left);
                                sb.Append(Environment.NewLine);
                                sb.Append("Right : " + annotation.getRect().right);
                                sb.Append(Environment.NewLine);
                                sb.Append("Bottom : " + annotation.getRect().bottom);
                                sb.Append(Environment.NewLine);
                                sb.Append("------------------");
                                sb.Append(Environment.NewLine);
                            }
                        }
                        pdfSdkEngine.closePage();
                        sb.Append("===================================");
                        sb.Append(Environment.NewLine);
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


        /// <summary>
        /// Method for find a FormField in the document
        /// </summary>
        /// <param name="fileName">Pdf File Name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="FormFieldName">FormField Name</param>
        /// <returns></returns>
        public static StringBuilder getFormField(string filename,SecureString pwd, string FormFieldName)
        {
            StringBuilder sb = new StringBuilder();
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(filename, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    FormField formField = null;
                    int pdfNumberOfPages = pdfSdkEngine.getPageCount();
                    for (int i = 1; i <= pdfNumberOfPages; i++)
                    {
                        pdfSdkEngine.openPage(i);
                        formField = pdfSdkEngine.getFormField(FormFieldName);
                        if (formField != null)
                        {
                            sb.Append("Found Form Field :");
                            sb.Append(formField.getName());
                            sb.Append(Environment.NewLine);
                            sb.Append("-----------");
                            sb.Append(Environment.NewLine);
                            //cast to your field type if you are looking for Signature field or TextBox etc...
                            // Es :
                            //TextField textField =  (TextField)formField;
                            break;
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

            }
            catch (OpenPDFException ex)
            {
                sb.Clear();
                sb.Append("Error :");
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
            return sb;
        }

        /// <summary>
        /// Method for remove a FormField in the document
        /// </summary>
        /// <param name="fileName">Pdf File Name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="FormFieldName">FormField Name</param>
        /// <returns></returns>
        public static byte[] RemoveFormField(string filename, SecureString pwd, string FormFieldName)
        {
            byte[] data = null;
            try
            {
                PDFEngine pdfSdkEngine = PDFEngine.LoadDocument(filename, Utilities.SecureStringToString(pwd));
                string license = File.ReadAllText("Resource/License.txt");
                pdfSdkEngine.setLicense(license);
                try
                {
                    FormField formField = null;
                    int pdfNumberOfPages = pdfSdkEngine.getPageCount();
                    for (int i = 1; i <= pdfNumberOfPages; i++)
                    {
                        pdfSdkEngine.openPage(i);
                        formField = pdfSdkEngine.getFormField(FormFieldName);
                        if (formField != null)
                        {
                            formField.remove(Utilities.SecureStringToString(pwd));
                            i = pdfNumberOfPages + 1;
                        }
                        pdfSdkEngine.closePage();
                    }
                    data = pdfSdkEngine.saveDocument();

                }
                catch (InvalidLicenseException ex)
                {
                    MessageBox.Show("Error :" + ex.Message);
                    /// Component have not the license
                    data = null;
                }

                catch (Exception ex)
                {
                    MessageBox.Show("Error :" + ex.Message);
                    data = null;
                }
                pdfSdkEngine.closeDocument();
                pdfSdkEngine.Dispose();

            }
            catch (OpenPDFException ex)
            {
                MessageBox.Show("Error :" + ex.Message);
                data = null;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error :" + ex.Message);
                data = null;
            }
            return data;
        }
    }
}
