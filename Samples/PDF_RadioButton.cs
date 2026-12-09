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
    public class PDF_RadioButton()
    {
        /// <summary>
        /// Add a RadioButton to the Pdf
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="numPage">page number</param>
        /// <param name="rectRadio">rectangle area where create</param>
        /// <param name="group">Radio Grop</param>
        /// <param name="radioElement">Radio Element Value</param>
        /// <param name="selected">If must be selected or not</param>
        /// <returns>pdf updated</returns>
        public static byte[] AddRadioButton(string fileName,SecureString pwd, int numPage, RectF rectRadio1, RectF rectRadio2, string group, string radioElement1, string radioElement2, bool selected)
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
                    RadioButtonField radioButtonField = (RadioButtonField)pdfSdkEngine.getFormField(group);
                    if (radioButtonField == null)
                    {
                        radioButtonField = new RadioButtonField();
                        radioButtonField.setName(group);
                        radioButtonField.setValue(radioElement1);
                        //radioButtonField.setValue(radioElement);
                        if (selected)
                        {
                            radioButtonField.addOption(radioElement1, rectRadio1, true);
                        }
                        else
                        {
                            radioButtonField.addOption(radioElement1, rectRadio1, false);
                        }
                        radioButtonField.addOption(radioElement2, rectRadio2, false);
                        pdfSdkEngine.addFormFieldToDocument(radioButtonField);
                    }
                    else
                    {
                        if (selected)
                        {
                            radioButtonField.addOption(radioElement1, rectRadio1, true);
                            radioButtonField.addOption(radioElement2, rectRadio2, false);

                        }
                        else
                        {
                            radioButtonField.addOption(radioElement1, rectRadio1, false);
                            radioButtonField.addOption(radioElement2, rectRadio2, false);
                        }
                    }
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
        /// Select a RadioButton element
        /// </summary>
        /// <param name="fileName">pdf file name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="numPage">page number</param>
        /// <param name="Group">Radio Grop</param>
        /// <param name="radioElement">Radio Element Value</param>
        /// <param name="selected">If must be selected or not</param>
        /// <returns>pdf updated</returns>
        public static byte[] UpdateRadioButton(string fileName, SecureString pwd, int numPage, string Group, string radioElement)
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
                    RadioButtonField radioButtonField = (RadioButtonField)pdfSdkEngine.getFormField(Group);
                    radioButtonField.selectValue(radioElement);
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
