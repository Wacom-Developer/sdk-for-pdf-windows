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
    public class PDF_DateField()
    {
        /// <summary>
        /// Add A Datefield to the Pdf
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="numPage">page number</param>
        /// <param name="rectDtField">rectangle area where create</param>
        /// <param name="dateName">TextField Name </param>
        /// <param name="m_dateFormat">Date Format to use</param>
        /// <param name="dtValue">Data Text that doen't respect data format</param>
        /// <param name="timestamp">Data Text that respect data format</param>
        /// <returns>pdf updated</returns>
        public static byte[] AddDateField(string fileName,SecureString pwd, int numPage, RectF rectDtField, string dateName, string m_dateFormat, string dtValue, long timestamp)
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
                    DateField dateField = new DateField();
                    dateField.setName(dateName);
                    dateField.setDateFormat(m_dateFormat);
                    if (dtValue != null)
                    {
                        dateField.setText(dtValue);// It doesn't take in account date format
                    }
                    else
                    {
                        dateField.setDate(timestamp); // Take in account data format
                    }
                    dateField.setRect(rectDtField.left, rectDtField.bottom, rectDtField.right, rectDtField.top);
                    pdfSdkEngine.addFormFieldToDocument(dateField);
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
        public static byte[] UpdateDateField(string fileName,SecureString pwd, int numPage, string dateName, string m_dateFormat, string dtValue, long timestamp)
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
                    DateField dateField = (DateField)pdfSdkEngine.getFormField(dateName);
                    dateField.setDateFormat(m_dateFormat);
                    if (dtValue != null)
                    {
                        dateField.setText(dtValue); //It doesn't take in account date format
                    }
                    else
                    {
                        dateField.setDate(timestamp); //Take in account data format
                    }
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
