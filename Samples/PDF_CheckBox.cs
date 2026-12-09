using PdfDemo.Helpers;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls.Primitives;
using WacomPDFSDK;

namespace PdfDemo.Samples
{
    public class PDF_CheckBox()
    {
        /// <summary>
        /// Add a CheckBox to the Pdf
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="numPage">page number</param>
        /// <param name="rectChkBox">rectangle area where create</param>
        /// <param name="chkName">CheckBox Name </param>
        /// <param name="chkValue">Value when selected</param>
        /// <param name="selected">If must be checked or not </param>
        /// <returns>pdf updated</returns>
        public static byte[] AddCheckBox(string fileName, SecureString pwd, int numPage, RectF rectChkBox, string chkName, string chkValue, bool selected)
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
                    CheckBoxField checkBoxField = new CheckBoxField();
                    checkBoxField.setName(chkName);
                    checkBoxField.setValue(chkValue);
                    checkBoxField.setChecked(selected);
                    checkBoxField.setRect(rectChkBox.left, rectChkBox.bottom, rectChkBox.right, rectChkBox.top);
                    pdfSdkEngine.addFormFieldToDocument(checkBoxField);
                    pdfSdkEngine.closePage();
                    data = pdfSdkEngine.saveDocument();
                }
                catch (InvalidLicenseException ex)
                {
                    MessageBox.Show("Error :" + ex.Message);
                    /// Component have not the license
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

        /// <summary>
        /// Update CheckBox 
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="numPage">page number</param>
        /// <param name="field">CheckBox Name</param>
        /// <param name="selected">If must be checked or not </param>
        /// <returns>pdf updated</returns>
        public static byte[] UpdateCheckBox(string fileName,SecureString pwd, int numPage, string field, bool selected)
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
                    CheckBoxField checkBoxField = (CheckBoxField)pdfSdkEngine.getFormField(field);
                    checkBoxField.setChecked(selected);
                    pdfSdkEngine.closePage();
                    data = pdfSdkEngine.saveDocument();
                }
                catch (InvalidLicenseException ex)
                {
                    MessageBox.Show("Error :" + ex.Message);
                    /// Component have not the license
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
