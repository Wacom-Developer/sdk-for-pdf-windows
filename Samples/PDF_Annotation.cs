using PdfDemo.Helpers;
using PdfDemo.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WacomPDFSDK;

namespace PdfDemo.Samples
{
    public class PDF_Annotation()
    {
        /// <summary>
        /// Provide  all Annotation type present in the pdf
        /// </summary>
        /// <param name="fileName">Pdf File Name</param>
        /// <param name="password">pdf open password</param>
        /// <returns>provide info to be printed</returns>
        public static StringBuilder GetAllAnnotation(string fileName,SecureString pwd)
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
                            switch (annType)
                            {
                                case AnnotationType.UKNOWN:
                                    sb.Append("AnnotationType : " + annType);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Annotation Name : " + annotation.getName());
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Top : " + annotation.getRect().top);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Left : " + annotation.getRect().left);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Right : " + annotation.getRect().right);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Bottom : " + annotation.getRect().bottom);
                                    sb.Append(Environment.NewLine);
                                    break;
                                case AnnotationType.STICKY_NOTE:
                                    StickyNoteAnnotation stickyNote = (StickyNoteAnnotation)annotation;
                                    sb.Append("Annotation Name : " + stickyNote.getName());
                                    sb.Append(Environment.NewLine);
                                    sb.Append("AnnotationType : " + annType);
                                    sb.Append(Environment.NewLine);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Top : " + stickyNote.getRect().top);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Left : " + stickyNote.getRect().left);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Right : " + stickyNote.getRect().right);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Bottom : " + stickyNote.getRect().bottom);
                                    sb.Append(Environment.NewLine);
                                    break;
                                case AnnotationType.HIGHLIGHT:
                                    sb.Append("AnnotationType : " + annType);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Annotation Name : " + annotation.getName());
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Top : " + annotation.getRect().top);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Left : " + annotation.getRect().left);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Right : " + annotation.getRect().right);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Bottom : " + annotation.getRect().bottom);
                                    sb.Append(Environment.NewLine);
                                    break;
                                case AnnotationType.UNDERLINE:
                                    sb.Append("AnnotationType : " + annType);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Annotation Name : " + annotation.getName());
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Top : " + annotation.getRect().top);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Left : " + annotation.getRect().left);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Right : " + annotation.getRect().right);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Bottom : " + annotation.getRect().bottom);
                                    sb.Append(Environment.NewLine);
                                    break;
                                case AnnotationType.STRIKEOUT:
                                    sb.Append("AnnotationType : " + annType);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Annotation Name : " + annotation.getName());
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Top : " + annotation.getRect().top);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Left : " + annotation.getRect().left);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Right : " + annotation.getRect().right);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Bottom : " + annotation.getRect().bottom);
                                    sb.Append(Environment.NewLine);
                                    break;
                                case AnnotationType.FREEHAND:
                                    sb.Append("Annotation Name : " + annotation.getName());
                                    sb.Append(Environment.NewLine);
                                    sb.Append("AnnotationType : " + annType);
                                    sb.Append(Environment.NewLine);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Top : " + annotation.getRect().top);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Left : " + annotation.getRect().left);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Right : " + annotation.getRect().right);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Bottom : " + annotation.getRect().bottom);
                                    sb.Append(Environment.NewLine);
                                    break;
                                case AnnotationType.FORM_FIELD:
                                    break;
                                default:
                                    break;
                            }

                            sb.Append("------------------");
                            sb.Append(Environment.NewLine);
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
                    sb.Append("Error :");
                    sb.Append(ex.Message);
                    sb.Append(Environment.NewLine);
                    sb.Clear();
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
        /// Retrieve all Free Hand  (ink annotation)
        /// </summary>
        /// <param name="fileName">Pdf File Name</param>
        /// <param name="password">pdf open password</param>
        /// <returns>provide info to be printed</returns>
        public static StringBuilder GetFreeHand(string fileName ,SecureString pwd)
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
                        Annotation[] Annotations = pdfSdkEngine.getAnnotations();
                        sb.Append("Annotations : " + Annotations.Length);
                        sb.Append(Environment.NewLine);
                        for (int j = 0; j < Annotations.Length; j++)
                        {
                            Annotation annotation = Annotations[j];
                            var annType = annotation.getAnnotationType();
                            switch (annType)
                            {
                                case AnnotationType.UKNOWN:
                                    break;
                                case AnnotationType.STICKY_NOTE:
                                    break;
                                case AnnotationType.HIGHLIGHT:
                                    break;
                                case AnnotationType.UNDERLINE:
                                    break;
                                case AnnotationType.STRIKEOUT:
                                    break;
                                case AnnotationType.FREEHAND:
                                    sb.Append("Free Hand Name : " + annotation.getName());
                                    sb.Append(Environment.NewLine);
                                    sb.Append("AnnotationType : " + annType);
                                    sb.Append(Environment.NewLine);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Top : " + annotation.getRect().top);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Left : " + annotation.getRect().left);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Right : " + annotation.getRect().right);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Bottom : " + annotation.getRect().bottom);
                                    sb.Append(Environment.NewLine);
                                    break;
                                case AnnotationType.FORM_FIELD:

                                    break;
                                default:
                                    break;
                            }

                            sb.Append("------------------");
                            sb.Append(Environment.NewLine);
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
        /// Add Free Hand Annotation to the pdf (ink Annotation)
        /// </summary>
        /// <param name="fileName">Pdf File Name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="lPointAnnot">all strokes  </param>
        /// <param name="numPage">page number</param>
        /// <param name="name">Annotation Name</param>
        /// <param name="xPdfPos">X pdf position</param>
        /// <param name="yPdfPos">Y pdf position</param>
        /// <param name="annotationSize">Size for the Annotation</param>
        /// <param name="AnnotColor">Color</param>
        /// <returns>pdf updated</returns>
        public static byte[] AddFreeHand(string fileName, SecureString pwd, List<PointAnnot> lPointAnnot, int numPage, string name, int xPdfPos, int yPdfPos, System.Drawing.Size annotationSize, Color AnnotColor)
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
                    FreeInkPath freeInkPath = PrepareAnnotation(lPointAnnot, AnnotColor);
                    FreeInkAnnotation freeInkAnnotation = new FreeInkAnnotation(freeInkPath);
                    freeInkAnnotation.setName(name);
                    pdfSdkEngine.addAnnotation(freeInkAnnotation, xPdfPos, yPdfPos, annotationSize.Width, annotationSize.Height);
                    pdfSdkEngine.closePage();
                    return pdfSdkEngine.saveDocument();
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
        /// Provide  all Sticky Note present in the pdf
        /// </summary>
        /// <returns>provide info to be printed</returns>
        public static StringBuilder GetStickyNotes(string fileName, SecureString pwd)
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
                        Annotation[] Annotations = pdfSdkEngine.getAnnotations();
                        sb.Append("Annotations : " + Annotations.Length);
                        sb.Append(Environment.NewLine);
                        for (int j = 0; j < Annotations.Length; j++)
                        {
                            Annotation annotation = Annotations[j];
                            var annType = annotation.getAnnotationType();
                            switch (annType)
                            {
                                case AnnotationType.UKNOWN:
                                    break;
                                case AnnotationType.STICKY_NOTE:
                                    StickyNoteAnnotation stickyNote = (StickyNoteAnnotation)annotation;
                                    sb.Append("Sticky Note Name : " + stickyNote.getName());
                                    sb.Append(Environment.NewLine);
                                    sb.Append("AnnotationType : " + annType);
                                    sb.Append(Environment.NewLine);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Top : " + stickyNote.getRect().top);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Left : " + stickyNote.getRect().left);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Right : " + stickyNote.getRect().right);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Bottom : " + stickyNote.getRect().bottom);
                                    sb.Append(Environment.NewLine);
                                    sb.Append("Test : " + stickyNote.getStringFromDictionary(stickyNote.getName()));
                                    sb.Append(Environment.NewLine);
                                    break;
                                case AnnotationType.HIGHLIGHT:
                                    break;
                                case AnnotationType.UNDERLINE:
                                    break;
                                case AnnotationType.STRIKEOUT:
                                    break;
                                case AnnotationType.FREEHAND:

                                    break;
                                case AnnotationType.FORM_FIELD:

                                    break;
                                default:
                                    break;
                            }

                            sb.Append("------------------");
                            sb.Append(Environment.NewLine);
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
        /// Add Sticky Notes
        /// </summary>
        /// <param name="fileName">Pdf File Name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="name">Sticky Note Name</param>
        /// <param name="text">Sticky Note Text</param>
        /// <param name="numPage">page number</param>
        /// <param name="xPdfPos">X pdf position</param>
        /// <param name="yPdfPos">Y pdf position</param>
        /// <returns>pdf updated</returns>
        public static byte[] AddStickyNotes(string fileName, SecureString pwd, string name, string text, int numPage, int xPdfPos, int yPdfPos)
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
                    StickyNoteAnnotation annotation = new StickyNoteAnnotation(text);
                    annotation.setName(name);
                    pdfSdkEngine.addAnnotation(annotation, xPdfPos, yPdfPos, 5, 5);
                    pdfSdkEngine.closePage();
                    return pdfSdkEngine.saveDocument();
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
        /// Add Sticky Notes
        /// </summary>
        /// <param name="fileName">Pdf File Name</param>
        /// <param name="password">pdf open password</param>
        /// <param name="name">Annotation Name</param>
        /// <returns>pdf updated</returns>
        public static byte[] RemoveAnnotation(string fileName, SecureString pwd, string name)
        {
            byte[] data = null;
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
                        Annotation[] Annotations = pdfSdkEngine.getAnnotations();
                        for (int j = 0; j < Annotations.Length; j++)
                        {
                            Annotation annotation = Annotations[j];
                            if (annotation.getName().Equals(name)) {
                                annotation.remove(Utilities.SecureStringToString(pwd));
                                j = Annotations.Length + 1;
                                i = pdfNumberOfPages + 1;
                            }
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

        private static FreeInkPath PrepareAnnotation(List<PointAnnot> lPointAnnot, Color color)
        {
            FreeInkPath freeInkPath = new FreeInkPath();
            //Read the first line of text
            int stroke = 0;
            foreach (PointAnnot pointAnnot in lPointAnnot)
            {
                if (pointAnnot.stroke > stroke)
                {
                    freeInkPath.createNewStroke(Utilities.ColorToUInt(color), 1);
                    freeInkPath.moveTo(pointAnnot.X, pointAnnot.Y);
                    stroke = pointAnnot.stroke;
                }
                else
                {
                    freeInkPath.lineTo(pointAnnot.X, pointAnnot.Y);
                }
            }
            return freeInkPath;

        }

    }
}
