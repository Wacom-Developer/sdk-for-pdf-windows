using ColorFontPickerWPF;
using Microsoft.Win32;
using PdfDemo.Helpers;
using PdfDemo.Models;
using PdfDemo.Samples;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using WacomPDFSDK;
using Windows.Data.Pdf;
using static System.Net.Mime.MediaTypeNames;
using Size = System.Drawing.Size;

namespace PdfDemo
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainDemo : Window
    {
        System.Drawing.Color AnnotColor = System.Drawing.Color.Blue;
        OpenFileDialog openFolderDialog = new OpenFileDialog();
        string currentFolder = Directory.GetCurrentDirectory();
        public MainDemo()
        {
            InitializeComponent();
            BtnAnnotColDial.Background = new SolidColorBrush(System.Windows.Media.Color.FromArgb(AnnotColor.A, AnnotColor.R, AnnotColor.G, AnnotColor.B));
            var dirInfo = Directory.CreateDirectory(currentFolder + "\\output");
            if (dirInfo.Exists) {
                currentFolder = dirInfo.FullName;
            }
            else
            {
                MessageBox.Show("User have no writing rights , program could not work correctly");
            }

        }

        private string OpenFileExplorerDialogBox(string filter)
        {
            string fileName = string.Empty;
            openFolderDialog.Filter = filter;
            if (openFolderDialog.ShowDialog() == true)
            {
                fileName = openFolderDialog.FileName;

            }
            return fileName;

        }

        private void AddLog(string message)
        {
            TxtLog.Text += message + Environment.NewLine;
        }

        private void SetNewSignature(WacomPDFSDK.RectF signRect)
        {
            try
            {
                signRect.top = float.Parse(TxtSignTop.Text, CultureInfo.InvariantCulture.NumberFormat);
            }
            catch (Exception)
            {

                signRect.top = 800f;
            }

            try
            {
                signRect.bottom = float.Parse(TxtSignBottom.Text, CultureInfo.InvariantCulture.NumberFormat);
            }
            catch (Exception)
            {

                signRect.bottom = 715f;
            }
            try
            {
                signRect.left = float.Parse(TxtSignLeft.Text, CultureInfo.InvariantCulture.NumberFormat);
            }
            catch (Exception)
            {

                signRect.left = 60f;
            }
            try
            {
                signRect.right = float.Parse(TxtSignRight.Text, CultureInfo.InvariantCulture.NumberFormat);
            }
            catch (Exception)
            {

                signRect.right = 240f;
            }


        }

        private int SetPage()
        {
            int page = 0;
            try
            {
                page = int.Parse(TxtSignPage.Text, CultureInfo.InvariantCulture.NumberFormat);
            }
            catch (Exception)
            {

                page = 1;
            }
            return page;

        }

        internal List<PointAnnot> GetListPoint(string fileName, int x, int y)
        {
            List<PointAnnot> lPointAnnot = new List<PointAnnot>();
            StreamReader sr = new StreamReader(fileName);
            //Read the first line of text
            string line = sr.ReadLine();
            int stroke = 0;
            //Continue to read until you reach end of file
            while (line != null)
            {
                string[] strStrokeXY = line.Split(',');
                PointAnnot pointAnnot = new PointAnnot();
                pointAnnot.stroke = int.Parse(strStrokeXY[0]);
                pointAnnot.X = int.Parse(strStrokeXY[1]) + x;
                pointAnnot.Y = int.Parse(strStrokeXY[2]) + y;
                lPointAnnot.Add(pointAnnot);
                line = sr.ReadLine();
            }
            //close the file
            sr.Close();
            sr.Dispose();
            return lPointAnnot;
        }

        private Size getPointAnnotSize(List<PointAnnot> lPointAnnot)
        {
            Size size = new Size();
            int minX = 999999999;
            int minY = 999999999;
            int maxX = 0;
            int maxY = 0;
            foreach (PointAnnot p in lPointAnnot)
            {
                if (p.X < minX) minX = p.X;
                if (p.Y < minY) minY = p.Y;
                if (p.X > maxX) maxX = p.X;
                if (p.Y > maxY) maxY = p.Y;
            }
            size.Width = (maxX - minX) + 2;
            size.Height = (maxY - minY) + 2;
            return size;
        }


        private void BtnOpenFileExplorer_Click(object sender, RoutedEventArgs e)
        {
            TxtPdfFile.Text = OpenFileExplorerDialogBox("Pdf files (*.pdf)|*.pdf");
        }

        private void BtnGetNumPages_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Number of Pages---------");
            AddLog("Number of Pages : " + PDF_NumberOfPages.GetNumPages(TxtPdfFile.Text, PbPdfPdw.SecurePassword));
            AddLog("===================================");

        }

        private void BtnGetDocInfo_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Info Document---------");
            StringBuilder sb = PDF_DocumentInfo.GetDocumentInfo(TxtPdfFile.Text, PbPdfPdw.SecurePassword);
            AddLog(sb.ToString());
            AddLog("===================================");
        }


        private void BtnPageRotation_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Info Page Rotation---------");
            StringBuilder sb = PDF_PageRotation.GetPageRotation(TxtPdfFile.Text, PbPdfPdw.SecurePassword);
            AddLog(sb.ToString());
            AddLog("===================================");
        }

        private void BtnPagesSize_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Size Pages ---------");
            List<Size> pagesSize = PDF_PageSize.GetPagesSize(TxtPdfFile.Text, PbPdfPdw.SecurePassword);

            for (int i = 0; i < pagesSize.Count; i++)
            {
                var size = pagesSize[i];
                AddLog("Page : " + (i+1) + " Width : " + size.Width + " Height : " + size.Height);
            }
            AddLog("===================================");
        }

        private void BtnGetHash_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Get Hash ---------");
            StringBuilder sb = PDF_Hash.GetHash(TxtPdfFile.Text, PbPdfPdw.SecurePassword);
            AddLog(sb.ToString());
            AddLog("===================================");
        }
        private void BtnGetFilePermission_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Get File Permission ---------");
            StringBuilder sb = PDF_FilePermission.DetermineFilePermissions(TxtPdfFile.Text, PbPdfPdw.SecurePassword);
            AddLog(sb.ToString());
            AddLog("===================================");

        }

        private void BtnRenderPages_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Render Pages---------");
            int pdfNumberOfPages = PDF_NumberOfPages.GetNumPages(TxtPdfFile.Text, PbPdfPdw.SecurePassword);
            int ImageWidth = int.Parse(TxtPageWidth.Text);
            int ImageHeight = int.Parse(TxtPageHeight.Text);
            bool bRenderAnnot = (bool)ChkRenderAnnot.IsChecked;

            for (int i = 1; i <= pdfNumberOfPages; i++)
            {
                byte[] imageData = PDF_RenderPages.GetPageImage(TxtPdfFile.Text, PbPdfPdw.SecurePassword, i, bRenderAnnot, ImageWidth, ImageHeight);
                if (imageData != null)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(currentFolder);
                    sb.Append(Path.DirectorySeparatorChar);
                    sb.Append("Page");
                    sb.Append(i);
                    sb.Append(".png");
                    SaveBitmapSourceImageToFile(sb.ToString(),
                                            BitmapSource.Create(ImageWidth, ImageHeight, 96d, 96d, PixelFormats.Bgra32, null, imageData, ImageWidth * 4));
                }
                else
                {
                    AddLog("Function not Done");
                }
                AddLog("Page" + i + ".png");
            }
            AddLog("===================================");
        }

        private void SaveBitmapSourceImageToFile(string filePath, BitmapSource image)
        {
            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                BitmapEncoder encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(image));
                encoder.Save(fileStream);
            }
        }


        private void BtnRepair_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Repair Pdf---------");
            byte[] pdfData = PDF_RepairPdf.GetFileRepaired(TxtPdfFile.Text, PbPdfPdw.SecurePassword);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_repaired.pdf");
                string fileName = sb.ToString();
                File.WriteAllBytes(fileName, pdfData);
                AddLog("Repaire the Pdf");
                AddLog("Created :" + fileName);
            }
            else
            {
                AddLog("Function not Done");
            }
        }


        private void BtnGetFormFields_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----FormFields---------");
            StringBuilder sb = PDF_FormFields.GetAllFormFields(TxtPdfFile.Text,PbPdfPdw.SecurePassword);
            AddLog(sb.ToString());
        }





        private void BtnGetSignatures_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Info Signature---------");
            StringBuilder sb = PDF_Sigantures.GetSignatures(TxtPdfFile.Text, PbPdfPdw.SecurePassword);
            AddLog(sb.ToString());
            AddLog("===================================");
        }

        private void BtnAddSignature_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Add Signature---------");
            int numPage = int.Parse(TxtAcroPage.Text);
            RectF rectSign = new RectF();
            rectSign.top = float.Parse(TxtAcroTop.Text);
            rectSign.bottom = float.Parse(TxtAcroBottom.Text);
            rectSign.left = float.Parse(TxtAcroLeft.Text);
            rectSign.right = float.Parse(TxtAcroRight.Text);
            byte[] pdfData = PDF_Sigantures.AddNewSignatures(TxtPdfFile.Text, PbPdfPdw.SecurePassword, numPage, rectSign, TxtAcroName.Text);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_AddedSignature.pdf");
                File.WriteAllBytes(sb.ToString(), pdfData);
                AddLog("FormField Signature Added");
                AddLog("Created :"+ sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }


        private void BtnAddTextField_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Add TextField---------");
            int numPage = int.Parse(TxtAcroPage.Text);
            RectF rectTextField = new RectF();
            rectTextField.top = float.Parse(TxtAcroTop.Text);
            rectTextField.bottom = float.Parse(TxtAcroBottom.Text);
            rectTextField.left = float.Parse(TxtAcroLeft.Text);
            rectTextField.right = float.Parse(TxtAcroRight.Text);
            byte[] pdfData = PDF_TextFiled.AddTextBox(TxtPdfFile.Text, PbPdfPdw.SecurePassword, numPage, rectTextField, TxtAcroName.Text, TxtAcroValue.Text);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_AddedText.pdf");
                File.WriteAllBytes(sb.ToString(), pdfData);
                AddLog("FormField Text Added");
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }

        private void BtnUpdateTextField_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Add TextField---------");
            int numPage = int.Parse(TxtAcroPage.Text);
            byte[] pdfData = PDF_TextFiled.UpdateTextBox(TxtPdfFile.Text, PbPdfPdw.SecurePassword, numPage, TxtAcroName.Text, TxtAcroValue.Text);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_UpdatedText.pdf");
                File.WriteAllBytes(sb.ToString(), pdfData);
                AddLog("FormField Updated");
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }
        private void BtnRemoveFormField_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Remove FormField---------");
            byte[] pdfData = PDF_FormFields.RemoveFormField(TxtPdfFile.Text, PbPdfPdw.SecurePassword, TxtAcroName.Text);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_RemovedFormField.pdf");
                File.WriteAllBytes(sb.ToString(), pdfData);
                AddLog("FormField Removed");
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }
        private void BtnAddDateField_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Add DateField---------");
            int numPage = int.Parse(TxtAcroPage.Text);
            DateTimeOffset dto = new DateTimeOffset(DateTime.UtcNow);
            long timestamp = 0;
            string value = null;
            if (ChkSetTimeStamp.IsChecked == false)
            {
                value = TxtDtValue.Text;
            }
            else
            {
                timestamp = dto.ToUnixTimeSeconds();
            }
            RectF rectTextField = new RectF();
            rectTextField.top = float.Parse(TxtAcroTop.Text);
            rectTextField.bottom = float.Parse(TxtAcroBottom.Text);
            rectTextField.left = float.Parse(TxtAcroLeft.Text);
            rectTextField.right = float.Parse(TxtAcroRight.Text);
            byte[] pdfData = PDF_DateField.AddDateField(TxtPdfFile.Text, PbPdfPdw.SecurePassword, numPage, rectTextField, TxtAcroName.Text, TxtDtFormat.Text, value, timestamp);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_AddedDate.pdf");
                File.WriteAllBytes(sb.ToString(), pdfData);
                AddLog("FormField Date Added");
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }

        private void BtnUpdateDateField_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Update DateField---------");
            int numPage = int.Parse(TxtAcroPage.Text);
            DateTimeOffset dto = new DateTimeOffset(DateTime.UtcNow);
            long timestamp = 0;
            string value = null;
            if (ChkSetTimeStamp.IsChecked == false)
            {
                value = TxtDtValue.Text;
            }
            else
            {
                timestamp = dto.ToUnixTimeSeconds();
            }
            byte[] pdfData = PDF_DateField.UpdateDateField(TxtPdfFile.Text, PbPdfPdw.SecurePassword, numPage, TxtAcroName.Text, TxtDtFormat.Text, value, timestamp);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_UpdatedDate.pdf");
                File.WriteAllBytes(sb.ToString(), pdfData);
                AddLog("FormField Date Updated");
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }

        private void BtnAddRadio_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Add Radio---------");
            int numPage = int.Parse(TxtAcroPageR.Text);
            RectF rectRadio1 = new RectF();
            rectRadio1.top = float.Parse(TxtAcroTopR1.Text);
            rectRadio1.bottom = float.Parse(TxtAcroBottomR1.Text);
            rectRadio1.left = float.Parse(TxtAcroLeftR1.Text);
            rectRadio1.right = float.Parse(TxtAcroRightR1.Text);

            RectF rectRadio2 = new RectF();
            rectRadio2.top = float.Parse(TxtAcroTopR2.Text);
            rectRadio2.bottom = float.Parse(TxtAcroBottomR2.Text);
            rectRadio2.left = float.Parse(TxtAcroLeftR2.Text);
            rectRadio2.right = float.Parse(TxtAcroRightR2.Text);
            byte[] pdfData = PDF_RadioButton.AddRadioButton(TxtPdfFile.Text, PbPdfPdw.SecurePassword, numPage, rectRadio1, rectRadio2, TxtRadioGroup.Text,TxtRadioField1.Text, TxtRadioField2.Text, (bool)ChkSelectRadioB.IsChecked);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_AddedRadio.pdf");
                File.WriteAllBytes(sb.ToString(), pdfData);
                AddLog("FormField Radio Added");
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }

        private void BtnUpdateRadio_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Add Radio---------");
            int numPage = int.Parse(TxtAcroPageR.Text);
            byte[] pdfData = PDF_RadioButton.UpdateRadioButton(TxtPdfFile.Text, PbPdfPdw.SecurePassword, numPage, TxtRadioGroup.Text, TxtRadioField1.Text);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_UpdatedRadio.pdf");
                File.WriteAllBytes(sb.ToString(), pdfData);
                AddLog("FormField Radio Updated");
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }

        private void BtnAddCheckBox_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Add CheckBox---------");
            int numPage = int.Parse(TxtAcroPageR.Text);
            RectF rectCheckBox = new RectF();
            rectCheckBox.top = float.Parse(TxtAcroTopC.Text);
            rectCheckBox.bottom = float.Parse(TxtAcroBottomC.Text);
            rectCheckBox.left = float.Parse(TxtAcroLeftC.Text);
            rectCheckBox.right = float.Parse(TxtAcroRightC.Text);
            byte[] pdfData = PDF_CheckBox.AddCheckBox(TxtPdfFile.Text, PbPdfPdw.SecurePassword, numPage, rectCheckBox, TxtChkName.Text, TxtChkLabel.Text, (bool)ChkSelectCheckB.IsChecked);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_AddedChkBox.pdf");
                File.WriteAllBytes(sb.ToString(), pdfData);
                AddLog("FormField ChkBox Added");
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }

        private void BtnUpdateCheckBox_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Add CheckBox---------");
            int numPage = int.Parse(TxtAcroPageR.Text);
            byte[] pdfData = PDF_CheckBox.UpdateCheckBox(TxtPdfFile.Text, PbPdfPdw.SecurePassword, numPage, TxtChkName.Text, (bool)ChkSelectCheckB.IsChecked);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_UpdatedChkBox.pdf");
                File.WriteAllBytes(sb.ToString(), pdfData);
                AddLog("FormField ChkBox Updated");
                AddLog("Created :" + sb.ToString());

            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }

        private void BtnSignExisting_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Sign Existing ---------");
            byte[] pdfSigned = Pdf_SignDoc.SignExisting(TxtPdfFile.Text, PbPdfPdw.SecurePassword, TxtSignatureName.Text, (bool)ChkSignInfo.IsChecked, (bool)ChkSignWindowsStore.IsChecked);
            if (pdfSigned != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_SignExist.pdf");
                File.WriteAllBytes(sb.ToString(), pdfSigned);
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");


        }

        private void BtnSignExistingAutoRendering_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Sign Existing Autorendering ---------");
            byte[] pdfSigned = Pdf_SignDoc.SignExistingAutoRendering(TxtPdfFile.Text, PbPdfPdw.SecurePassword, TxtSignatureName.Text, (bool)ChkSignInfo.IsChecked, (bool)ChkSignWindowsStore.IsChecked);
            if (pdfSigned != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_SignExistAutoRendering.pdf");
                File.WriteAllBytes(sb.ToString(), pdfSigned);
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }

        private void BtnSignNew_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Sign New  ---------");
            int page = SetPage();
            WacomPDFSDK.RectF signRect = new WacomPDFSDK.RectF();
            SetNewSignature(signRect);
            byte[] pdfSigned = Pdf_SignDoc.SignNewField(TxtPdfFile.Text, PbPdfPdw.SecurePassword, page, (bool)ChkSignInfo.IsChecked, signRect, (bool)ChkSignWindowsStore.IsChecked);
            if (pdfSigned != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_NewSign.pdf");
                File.WriteAllBytes(sb.ToString(), pdfSigned);
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");

        }

        private void BtnSignNewAutoRendering_Click(object sender, RoutedEventArgs e)
        {

            AddLog("-----Sign New Autorendering ---------");
            int page = SetPage();
            WacomPDFSDK.RectF signRect = new WacomPDFSDK.RectF();
            SetNewSignature(signRect);
            byte[] pdfSigned = Pdf_SignDoc.SignNewFieldAutorendering(TxtPdfFile.Text, PbPdfPdw.SecurePassword, page, (bool)ChkSignInfo.IsChecked, signRect, (bool)ChkSignWindowsStore.IsChecked);
            if (pdfSigned != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_NewSignAutoRendering.pdf");
                File.WriteAllBytes(sb.ToString(), pdfSigned);
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");

        }

        private void BtnSearchText_Click(object sender, RoutedEventArgs e)
        {

            AddLog("-----Search Text ---------");
            bool caseSensiteve = (bool)ChkCaseSensitive.IsChecked;
            bool wholeWord = (bool)ChkWholeWord.IsChecked;
            bool onlyFirst = false;
            StringBuilder sb = PDF_SearchText.getTextArea(TxtPdfFile.Text, PbPdfPdw.SecurePassword, TxtTextSearch.Text, caseSensiteve, wholeWord, onlyFirst);
            AddLog(sb.ToString());
            AddLog("=========================");
        }

        private void BtnCleanLog_Click(object sender, RoutedEventArgs e)
        {
            TxtLog.Text = string.Empty;

        }

        private void BtnGetAllAnnot_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Get All Annotation---------");
            StringBuilder sb = PDF_Annotation.GetAllAnnotation(TxtPdfFile.Text, PbPdfPdw.SecurePassword);
            AddLog(sb.ToString());
            AddLog("===================================");
        }

        private void BtnGetInkAnnot_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Get Ink Annot---------");
            StringBuilder sb = PDF_Annotation.GetFreeHand(TxtPdfFile.Text, PbPdfPdw.SecurePassword);
            AddLog(sb.ToString());
            AddLog("===================================");
        }

        private void BtnAnnotColDial_Click(object sender, RoutedEventArgs e)
        {
            ColorDialog colorDialog = new ColorDialog();
            colorDialog.SelectedColor = ((SolidColorBrush)BtnAnnotColDial.Background).Color;
            if (colorDialog.ShowDialog() == true)
            {
                BtnAnnotColDial.Background = new SolidColorBrush(colorDialog.SelectedColor);
                AnnotColor = System.Drawing.Color.FromArgb(colorDialog.SelectedColor.A, colorDialog.SelectedColor.R, colorDialog.SelectedColor.G, colorDialog.SelectedColor.B);
            }
        }

        private void BtnAddInkAnnot_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Add Ink Annot---------");
            ComboBoxItem typeItem = (ComboBoxItem)CmbAnnotFile.SelectedItem;
            int xPdfPos = int.Parse(TxtAnnotX.Text);
            int yPdfPos = int.Parse(TxtAnnotY.Text);
            int numPage = int.Parse(TxtAnnotPage.Text);

            var FileName = System.IO.Path.GetFullPath("Resource/" + typeItem.Content.ToString());

            // Load the PointAnnot
            //// If you have annotation based on x0y0 you need add also the x and y where you want place otherwise they 
            //// will not visible, and it will be created only the annotation rectangle
            List<PointAnnot> lPointAnnot = GetListPoint(FileName, xPdfPos, yPdfPos);
            // Get the Size for the Annotation
            Size annotationSize = getPointAnnotSize(lPointAnnot);
            byte[] pdfAnnot = PDF_Annotation.AddFreeHand(TxtPdfFile.Text,PbPdfPdw.SecurePassword, lPointAnnot, numPage,TxtAnnotName.Text, xPdfPos, yPdfPos, annotationSize, AnnotColor);
            if (pdfAnnot != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_AddInkAnnot.pdf");
                File.WriteAllBytes(sb.ToString(), pdfAnnot);
                AddLog("Ink Annotation Added");
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }

        private void BtnGetStickyNote_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Get Sticky Note---------");
            StringBuilder sb = PDF_Annotation.GetStickyNotes(TxtPdfFile.Text, PbPdfPdw.SecurePassword);
            AddLog(sb.ToString());
            AddLog("===================================");

        }
        private void BtnAddStickyNote_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Set Sticky Note---------");
            int xPdfPos = int.Parse(TxtAnnotX.Text);
            int yPdfPos = int.Parse(TxtAnnotY.Text);
            int numPage = int.Parse(TxtAnnotPage.Text);
            byte[] pdfSticky = PDF_Annotation.AddStickyNotes(TxtPdfFile.Text, PbPdfPdw.SecurePassword,TxtAnnotName.Text, "Sticky Note Sample" , numPage, xPdfPos, yPdfPos);
            if (pdfSticky != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_AddStickyNote.pdf");
                File.WriteAllBytes(sb.ToString(), pdfSticky);
                AddLog("Sticky Note Added");
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");
        }
        private void BtnRemoveAnnotation_Click(object sender, RoutedEventArgs e)
        {
            AddLog("-----Remove Annotation---------");
            byte[] pdfData = PDF_Annotation.RemoveAnnotation(TxtPdfFile.Text, PbPdfPdw.SecurePassword, TxtAnnotName.Text);
            if (pdfData != null)
            {
                StringBuilder sb = new StringBuilder();
                sb.Append(currentFolder);
                sb.Append(Path.DirectorySeparatorChar);
                sb.Append(Path.GetFileNameWithoutExtension(TxtPdfFile.Text));
                sb.Append("_RemoveAnnotation.pdf");
                File.WriteAllBytes(sb.ToString(), pdfData);
                AddLog("Removed Annotation");
                AddLog("Created :" + sb.ToString());
            }
            else
            {
                AddLog("Function not Done");
            }
            AddLog("===================================");

        }


    }
}