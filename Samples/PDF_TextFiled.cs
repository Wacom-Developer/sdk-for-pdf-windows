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
    public class PDF_TextFiled()
    {
        /// <summary>
        /// Add A Text Box to the Pdf
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="numPage">page number</param>
        /// <param name="rectTextField">rectangle area where create</param>
        /// <param name="fieldName">TextField Name</param>
        /// <param name="fieldValue">TextField Value</param>
        /// <returns>pdf updated</returns>
        public static byte[] AddTextBox(string fileName, SecureString pwd, int numPage, RectF rectTextField, string fieldName, string fieldValue)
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
                    TextField textField = new TextField();
                    textField.setName(fieldName);
                    textField.setText(fieldValue);
                    textField.setRect(rectTextField.left, rectTextField.bottom, rectTextField.right, rectTextField.top);
                    pdfSdkEngine.addFormFieldToDocument(textField);
                    pdfSdkEngine.closePage();
                    data = pdfSdkEngine.saveDocument();
                }

                catch (InvalidLicenseException ex)
                {
                    /// Component have not the license
                    MessageBox.Show("Error :" + ex.Message);

                    data = null;
                }
                catch ( PageNotOpenException ex)
                {
                    MessageBox.Show("Page Not Opened or Doesn't exist :" + ex.Message);
                    data = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error :" + ex.Message);
                    data = null;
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
        /// Update the TextField Value
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="numPage">page number</param>
        /// <param name="fieldName">TextField Name to be updated</param>
        /// <param name="fieldValue">New TextField Value</param>
        /// <returns>pdf updated</returns>
        public static byte[] UpdateTextBox(string fileName, SecureString pwd, int numPage, string fieldName, string fieldValue)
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
                    TextField textField = (TextField)pdfSdkEngine.getFormField(fieldName);
                    textField.setText(fieldValue);
                    textField.setValue(fieldValue);
                    pdfSdkEngine.closePage();
                    data = pdfSdkEngine.saveDocument();
                }
                catch (InvalidLicenseException ex)
                {
                    /// Component have not the license
                    MessageBox.Show("Error :" + ex.Message);

                    data = null;
                }
                catch (PageNotOpenException ex)
                {
                    MessageBox.Show("Page Not Opened or Doesn't exist :" + ex.Message);
                    data = null;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error :" + ex.Message);
                    data = null;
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
