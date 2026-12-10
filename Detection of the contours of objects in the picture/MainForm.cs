/******************************************************************************************************
 * Program name    : Detection of the contours of objects in the picture                              *
 * Program version : 1.0                                                                              *
 * Created in      : IDE SharpDevelop ver. 4.4                                                        *
 * Code author     : Perić Željko                                                                     *
 * Code language   : C#, вер. 4.0                                                                     *
 * Date            : 17.04.2015 - 03.05.2015                                                          *
 * Last Updated on : 10.12.2026                                                                       *
 * Updated in      : MS Visual Studio 2026                                                            *
 * Code language   : C#, вер. 8.0                                                                     *
 *                                                                                                    *
 * Program description : Program detects contours (edges) of objects in an image                      *
 *                       saved at JPEG or BMP standard 24 bits RGB format.                            *
 *                                                                                                    *
 * 			Detection of edge points is performed by algorithm which represents a variation of        *
 * 			"Difference Edge Detection" algorithm shown at Code Project site by                       *
 * 			author Christian Graus, software developer, Australia.                                    *
 *          ( http://www.codeproject.com/Members/ChristianGraus )                                     *
 *                                                                                                    *
 *          This algorithm is based on the assumption that the contour (edge) of the object           *
 *          at the image is noticeable with the naked eye if there is a significant difference        *
 *          between the color of pairs of oposing pixels positioned directly around the               *
 *          observed point that belongs to the edge of object. This refers to the pairs               *
 *          of points which can form the straight line that passes through the observed point.        *
 *                                                                                                    *
 *                   0 0 0   0 1 0   1 0 0   0 0 1   2 - observed point                               *
 *                   1 2 1   0 2 0   0 2 0   0 2 0   1 - a pair of oposing points                     *
 *                   0 0 0   0 1 0   0 0 1   1 0 0                                                    *
 *                                                                                                    *
 *          In the essence, we must find the maximum value of color differences,                      *
 *          for four pairs of oposing points and if this value is different from                      *
 *          the pre-defined, we assign a different value for the color to the observed point.         *
 *          At the resulting picture this point becomes edge point. At the link below,                *
 *          You can view the implementation of the algorithm in C # programming language,             *
 *          showing excellent results in detecting edges of objects in the image,                     *
 *          as well as several different algorithms for the same purposes.                            *
 *  ( http://www.codeproject.com/Articles/2056/Image-Processing-for-Dummies-with-C-and-GDI-Part )     *
 *                                                                                                    *
 *          A variation of the previous algorithm consists in the fact that instead of color values,  *
 *          we observe brightness value of pairs of opposing points in the image. If the maximum      *
 *          value for the brightness difference of pairs of opposing points is less than the lower    *
 *          limit of the brightness , point is changing its base color to Black, and if it is greater *
 *          than the value of the upper limit of brightness point changes its base color to White.    *
 *                                                                                                    *
 *                 Program controls :                                                                 *
 *                                                                                                    *
 *                 - Click on the original image will open a dialog to load a new image               *
 *                 - Click on the resulting image will open a dialog to save a result image           *
 *                 - Changing the limit values for brightness of points, automatically starts         *
 *                   New processing of the original image                                             *
 *                 - Changing the type of display of the processed image, automatically starts        *
 *                   New processing of the original image                                             *
 *                 - Resizing the window proportionally scales the image panels and controls          *
 *                                                                                                    *
 *                                                                                                    *
 *                                                                              All the best,         *
 *                                                                              Author                *
 *                                                                                                    *
 ******************************************************************************************************/

using System;
using System.Drawing;
using System.Windows.Forms;
using Detection_of_the_contours_of_objects_in_the_picture.IO;
using Detection_of_the_contours_of_objects_in_the_picture.Processing;
using Detection_of_the_contours_of_objects_in_the_picture.UI;

namespace Detection_of_the_contours_of_objects_in_the_picture
{
    public partial class MainForm : Form
    {
        private readonly IContourDetector _contourDetector;
        private readonly ImageFileService _fileService;
        private readonly Timer _debounceTimer;
        private Bitmap _originalImage;

        public MainForm()
        {
            InitializeComponent();

            Load_Image_Dialog.Filter = "Image Files (*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff)|*.jpg;*.jpeg;*.png;*.bmp;*.gif;*.tif;*.tiff|All Files (*.*)|*.*";
            Save_Image_Dialog.Filter = "PNG Image (*.png)|*.png|JPEG Image (*.jpg)|*.jpg|Bitmap Image (*.bmp)|*.bmp|TIFF Image (*.tif)|*.tif|GIF Image (*.gif)|*.gif";

            // Omogućavanje Drag & Drop prevlačenja slika na Image_1
            Image_1.AllowDrop = true;

            _contourDetector = new DifferenceEdgeDetector();
            _fileService = new ImageFileService();

            _debounceTimer = new Timer { Interval = 30 };
            _debounceTimer.Tick += DebounceTimer_Tick;
        }

        #region - Input-Output part of the program -

        private void Image_1_Click(object sender, EventArgs e)
        {
            if (Load_Image_Dialog.ShowDialog() != DialogResult.OK)
                return;

            LoadImageFromFile(Load_Image_Dialog.FileName);
        }

        private void Image_1_DragEnter(object sender, DragEventArgs e)
        {
            if (e.Data != null && e.Data.GetDataPresent(DataFormats.FileDrop))
            {
                string[] files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files != null && files.Length > 0 && _fileService.IsSupportedExtension(files[0]))
                {
                    e.Effect = DragDropEffects.Copy;
                    return;
                }
            }

            e.Effect = DragDropEffects.None;
        }

        private void Image_1_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data == null || !e.Data.GetDataPresent(DataFormats.FileDrop))
                return;

            string[] files = e.Data.GetData(DataFormats.FileDrop) as string[];
            if (files != null && files.Length > 0)
            {
                Load_Image_Dialog.FileName = files[0];
                LoadImageFromFile(files[0]);
            }
        }

        private void LoadImageFromFile(string filePath)
        {
            try
            {
                Bitmap loadedBmp = _fileService.Load24BitRgbBitmap(filePath);

                _debounceTimer.Stop();

                if (_originalImage != null)
                {
                    _originalImage.Dispose();
                }

                _originalImage = loadedBmp;
                Image_1.Image = _originalImage;

                _contourDetector.LoadSourceImage(_originalImage);
                Image_2.Image = _contourDetector.ResultBitmap;

                RunContourDetection();
            }
            catch (Exception ex) when (ex is NotSupportedException || ex is InvalidOperationException || ex is ArgumentException)
            {
                MessageBox.Show(ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }

        private void Image_2_Click(object sender, EventArgs e)
        {
            if (Image_2.Image == null)
                return;

            while (true)
            {
                if (Save_Image_Dialog.ShowDialog() != DialogResult.OK)
                    break;

                if (string.Equals(Save_Image_Dialog.FileName, Load_Image_Dialog.FileName, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("You have selected a document that is currently in use\nand it is not possible to overwrite it.",
                                    "Error!",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Exclamation);
                    continue;
                }

                try
                {
                    _fileService.SaveImage(Image_2.Image, Save_Image_Dialog.FileName);
                    break;
                }
                catch (NotSupportedException ex)
                {
                    MessageBox.Show(ex.Message, "Error!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }

        #endregion

        #region - Processing coordination -

        private ContourDetectionOptions GetCurrentOptions()
        {
            DisplayMode mode = DisplayMode.Rgb;
            if (Black_White.Checked)
                mode = DisplayMode.BlackAndWhite;
            else if (Gray_Scale.Checked)
                mode = DisplayMode.GrayScale;

            return new ContourDetectionOptions(
                (float)Lower_Brightness_Limit.Value,
                (float)Upper_Brightness_Limit.Value,
                mode,
                Invert_Edge_Color.Checked);
        }

        private void RunContourDetection()
        {
            if (!_contourDetector.HasImage)
                return;

            _contourDetector.DetectContours(GetCurrentOptions());
            Image_2.Invalidate();
        }

        private void ScheduleProcessing()
        {
            if (!_contourDetector.HasImage)
                return;

            _debounceTimer.Stop();
            _debounceTimer.Start();
        }

        private void ProcessImmediate()
        {
            _debounceTimer.Stop();
            RunContourDetection();
        }

        #endregion

        #region - UI Event Handlers -

        private void DebounceTimer_Tick(object sender, EventArgs e)
        {
            _debounceTimer.Stop();
            RunContourDetection();
        }

        private void Invert_Edge_Color_CheckedChanged(object sender, EventArgs e) => ProcessImmediate();

        private void RGB_CheckedChanged(object sender, EventArgs e)
        {
            if (RGB.Checked)
                ProcessImmediate();
        }

        private void Black_White_CheckedChanged(object sender, EventArgs e)
        {
            if (Black_White.Checked)
                ProcessImmediate();
        }

        private void Gray_Scale_CheckedChanged(object sender, EventArgs e)
        {
            if (Gray_Scale.Checked)
                ProcessImmediate();
        }

        private void Lower_Brightness_Limit_ValueChanged(object sender, EventArgs e) => ScheduleProcessing();

        private void Upper_Brightness_Limit_ValueChanged(object sender, EventArgs e) => ScheduleProcessing();

        private void MainForm_Load(object sender, EventArgs e) => UpdateLayout();

        private void MainForm_Resize(object sender, EventArgs e) => UpdateLayout();

        private void UpdateLayout()
        {
            ResponsiveLayoutHelper.ArrangeDualPanelLayout(
                this,
                Image_1,
                Image_2,
                Избор_Одступања_Осветљења,
                Избор_Врсте_Приказа);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _debounceTimer.Stop();
            _debounceTimer.Dispose();
            _contourDetector.Dispose();
            if (_originalImage != null)
            {
                _originalImage.Dispose();
            }
            base.OnFormClosed(e);
        }

        #endregion
    }
}

/************************************************************************
 * Program Licence :                                                    *
 *                                                                      *
 * Copyright 2015 , Perić Željko                                        *
 * (periczeljkosmederevo@yahoo.com)                                     *
 *                                                                      *
 * According to it's main purpose , this program is licensed            *
 * under the therms of 'Free Software' licence agreement.               *
 *                                                                      *
 * If You do not know what those therms applies to                      *
 * please read explanation at the following link :                      *
 * (http://www.gnu.org/philosophy/free-sw.html.en)                      *
 *                                                                      *
 * Since it is Free Software this program has no warranty of any kind.  *
 ************************************************************************
 * Ethical Notice :                                                     *
 *                                                                      *
 * It is not ethical to change program code signed by it's author       *
 * and then to redistribute it under the same author name ,             *
 * especially if it is incorrect.                                       *
 *                                                                      *
 * It is recommended that if You make improvement in program code ,     *
 * to make remarks of it and then to sign it with Your own name ,       *
 * for further redistribution as new major version of program.          *
 *                                                                      *
 * Author name and references of old program code version should be     *
 * kept , for tracking history of program development.                  *
 *                                                                      *
 * For any further information please contact code author at his email. *
 ************************************************************************/

/*******************************************************************************************************
 * List Of Revisions                                                                                   *
 *******************************************************************************************************
 * Author : Perić Željko                                                                               *
 * Date   : 10.12.2026                                                                                 *
 * Description :                                                                                       *
 * Refactored codebase using SOLID principles and clean separation of concerns:                        *
 * extracted pixel filters (IPixelFilter), edge detection logic (IContourDetector /                    *
 * DifferenceEdgeDetector), file I/O (ImageFileService), and UI layout (ResponsiveLayoutHelper).       *
 * Replaced multi-dimensional arrays with 1D flat arrays and single-pass pixel processing.             *
 * Added caching for image byte buffers and pixel brightness values to avoid redundant                 *
 * recalculations when adjusting brightness limits or display modes.                                   *
 * Implemented multi-threaded row processing using Parallel.For and zero-overhead generic              *
 * struct filters with AggressiveInlining.                                                             *
 * Reused a single persistent result Bitmap instance and preserved source DPI and EXIF metadata        *
 * (including image orientation), eliminating GDI+ memory leaks.                                       *
 * Added Timer-based debouncing (30 ms) for smooth slider adjustments without UI thread blocking.      *
 * Added proportional dual-panel layout resizing and horizontal centering of child controls.           *
 * Fixed file extension check when saving output images (reading Save_Image_Dialog instead of          *
 * Load_Image_Dialog) and added support for .JPEG extension.                                           *
 * AddedDrag and Drop option for picture box and support for all image formats.                        *
 *******************************************************************************************************/
