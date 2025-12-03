// ============================================================================
// TASK 4: Image Processing and Effects Application
// MainForm.cs - Image processing with various effects
// ============================================================================

using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;

namespace Task4_ImageProcessing;

/// <summary>
/// Main form for the Image Processing Application.
/// Features: Grayscale, Inversion, Brightness, Edge Detection, Save/Load.
/// </summary>
public partial class MainForm : Form
{
    // Image storage
    private Bitmap? _originalImage;
    private Bitmap? _processedImage;
    private string _imageFilePath = string.Empty;
    private long _imageFileSize = 0;

    // Brightness adjustment
    private int _brightnessValue = 0;

    // UI Controls
    private PictureBox _pictureBoxOriginal = null!;
    private PictureBox _pictureBoxProcessed = null!;
    private Panel _controlPanel = null!;
    private Button _btnLoad = null!;
    private Button _btnSave = null!;
    private Button _btnReset = null!;
    private Button _btnGrayscale = null!;
    private Button _btnInvert = null!;
    private Button _btnBrightnessUp = null!;
    private Button _btnBrightnessDown = null!;
    private Button _btnEdgeDetect = null!;
    private CheckBox _chkFitToScreen = null!;
    private TrackBar _trackBarBrightness = null!;
    private Label _lblBrightnessValue = null!;
    private Label _lblImageInfo = null!;
    private Label _lblOriginalTitle = null!;
    private Label _lblProcessedTitle = null!;
    private OpenFileDialog _openFileDialog = null!;
    private SaveFileDialog _saveFileDialog = null!;

    /// <summary>
    /// Constructor - initializes the form and its components
    /// </summary>
    public MainForm()
    {
        InitializeComponents();
        InitializeDialogs();
    }

    /// <summary>
    /// Initialize all UI components programmatically
    /// </summary>
    private void InitializeComponents()
    {
        // Form settings
        this.Text = "Task 4: Image Processing and Effects Application";
        this.Size = new Size(1100, 700);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        // Title for Original Image
        _lblOriginalTitle = new Label
        {
            Text = "Original Image",
            Location = new Point(10, 5),
            Size = new Size(350, 25),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(_lblOriginalTitle);

        // PictureBox for Original Image
        _pictureBoxOriginal = new PictureBox
        {
            Location = new Point(10, 30),
            Size = new Size(350, 350),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.LightGray,
            SizeMode = PictureBoxSizeMode.Zoom
        };
        this.Controls.Add(_pictureBoxOriginal);

        // Title for Processed Image
        _lblProcessedTitle = new Label
        {
            Text = "Processed Image",
            Location = new Point(370, 5),
            Size = new Size(350, 25),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
        this.Controls.Add(_lblProcessedTitle);

        // PictureBox for Processed Image
        _pictureBoxProcessed = new PictureBox
        {
            Location = new Point(370, 30),
            Size = new Size(350, 350),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.LightGray,
            SizeMode = PictureBoxSizeMode.Zoom
        };
        this.Controls.Add(_pictureBoxProcessed);

        // Control Panel on the right
        _controlPanel = new Panel
        {
            Location = new Point(730, 10),
            Size = new Size(350, 640),
            BorderStyle = BorderStyle.FixedSingle
        };
        this.Controls.Add(_controlPanel);

        int yPos = 10;

        // Title
        Label lblTitle = new Label
        {
            Text = "Image Processing Controls",
            Location = new Point(10, yPos),
            Size = new Size(330, 30),
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
        _controlPanel.Controls.Add(lblTitle);
        yPos += 40;

        // Separator
        _controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // File Operations Section
        Label lblFileOps = new Label
        {
            Text = "File Operations:",
            Location = new Point(10, yPos),
            Size = new Size(150, 20),
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };
        _controlPanel.Controls.Add(lblFileOps);
        yPos += 25;

        // Load Button
        _btnLoad = new Button
        {
            Text = "📂 Load Image",
            Location = new Point(10, yPos),
            Size = new Size(155, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightBlue
        };
        _btnLoad.Click += BtnLoad_Click;
        _controlPanel.Controls.Add(_btnLoad);

        // Save Button
        _btnSave = new Button
        {
            Text = "💾 Save Processed",
            Location = new Point(175, yPos),
            Size = new Size(155, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightGreen,
            Enabled = false
        };
        _btnSave.Click += BtnSave_Click;
        _controlPanel.Controls.Add(_btnSave);
        yPos += 45;

        // Fit to Screen checkbox
        _chkFitToScreen = new CheckBox
        {
            Text = "Fit image to display area",
            Location = new Point(10, yPos),
            Size = new Size(200, 25),
            Checked = true
        };
        _chkFitToScreen.CheckedChanged += ChkFitToScreen_CheckedChanged;
        _controlPanel.Controls.Add(_chkFitToScreen);
        yPos += 35;

        // Separator
        _controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Image Effects Section
        Label lblEffects = new Label
        {
            Text = "Image Effects:",
            Location = new Point(10, yPos),
            Size = new Size(150, 20),
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };
        _controlPanel.Controls.Add(lblEffects);
        yPos += 25;

        // Grayscale Button
        _btnGrayscale = new Button
        {
            Text = "⬜ Grayscale",
            Location = new Point(10, yPos),
            Size = new Size(155, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.Silver,
            Enabled = false
        };
        _btnGrayscale.Click += BtnGrayscale_Click;
        _controlPanel.Controls.Add(_btnGrayscale);

        // Invert Button
        _btnInvert = new Button
        {
            Text = "🔄 Invert Colors",
            Location = new Point(175, yPos),
            Size = new Size(155, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.DarkGray,
            ForeColor = Color.White,
            Enabled = false
        };
        _btnInvert.Click += BtnInvert_Click;
        _controlPanel.Controls.Add(_btnInvert);
        yPos += 45;

        // Edge Detection Button
        _btnEdgeDetect = new Button
        {
            Text = "📐 Edge Detection",
            Location = new Point(10, yPos),
            Size = new Size(155, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightCoral,
            Enabled = false
        };
        _btnEdgeDetect.Click += BtnEdgeDetect_Click;
        _controlPanel.Controls.Add(_btnEdgeDetect);

        // Reset Button
        _btnReset = new Button
        {
            Text = "↩️ Reset to Original",
            Location = new Point(175, yPos),
            Size = new Size(155, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightYellow,
            Enabled = false
        };
        _btnReset.Click += BtnReset_Click;
        _controlPanel.Controls.Add(_btnReset);
        yPos += 50;

        // Separator
        _controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Brightness Section
        Label lblBrightness = new Label
        {
            Text = "Brightness Adjustment:",
            Location = new Point(10, yPos),
            Size = new Size(180, 20),
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };
        _controlPanel.Controls.Add(lblBrightness);
        yPos += 25;

        // Brightness Buttons
        _btnBrightnessDown = new Button
        {
            Text = "➖ Brightness -50%",
            Location = new Point(10, yPos),
            Size = new Size(155, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.DimGray,
            ForeColor = Color.White,
            Enabled = false
        };
        _btnBrightnessDown.Click += BtnBrightnessDown_Click;
        _controlPanel.Controls.Add(_btnBrightnessDown);

        _btnBrightnessUp = new Button
        {
            Text = "➕ Brightness +50%",
            Location = new Point(175, yPos),
            Size = new Size(155, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightGoldenrodYellow,
            Enabled = false
        };
        _btnBrightnessUp.Click += BtnBrightnessUp_Click;
        _controlPanel.Controls.Add(_btnBrightnessUp);
        yPos += 45;

        // Brightness TrackBar Label
        Label lblTrackBar = new Label
        {
            Text = "Real-time Brightness:",
            Location = new Point(10, yPos),
            Size = new Size(150, 20),
            Font = new Font("Segoe UI", 9)
        };
        _controlPanel.Controls.Add(lblTrackBar);

        _lblBrightnessValue = new Label
        {
            Text = "0",
            Location = new Point(280, yPos),
            Size = new Size(50, 20),
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight
        };
        _controlPanel.Controls.Add(_lblBrightnessValue);
        yPos += 25;

        // Brightness TrackBar (-128 to +128)
        _trackBarBrightness = new TrackBar
        {
            Location = new Point(10, yPos),
            Size = new Size(320, 45),
            Minimum = -128,
            Maximum = 128,
            Value = 0,
            TickFrequency = 32,
            Enabled = false
        };
        _trackBarBrightness.Scroll += TrackBarBrightness_Scroll;
        _controlPanel.Controls.Add(_trackBarBrightness);
        yPos += 55;

        // Separator
        _controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Image Information Section
        Label lblInfoTitle = new Label
        {
            Text = "Image Information:",
            Location = new Point(10, yPos),
            Size = new Size(150, 20),
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };
        _controlPanel.Controls.Add(lblInfoTitle);
        yPos += 25;

        _lblImageInfo = new Label
        {
            Text = "No image loaded",
            Location = new Point(10, yPos),
            Size = new Size(320, 100),
            Font = new Font("Consolas", 9),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.WhiteSmoke
        };
        _controlPanel.Controls.Add(_lblImageInfo);

        // Status label at bottom
        Label lblStatus = new Label
        {
            Text = "Task 4: Load an image and apply various effects. Compare original and processed side by side.",
            Location = new Point(10, 390),
            Size = new Size(710, 25),
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.DarkSlateGray
        };
        this.Controls.Add(lblStatus);

        // Instructions Panel
        Panel instructionsPanel = new Panel
        {
            Location = new Point(10, 420),
            Size = new Size(710, 230),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.WhiteSmoke
        };
        this.Controls.Add(instructionsPanel);

        Label lblInstructions = new Label
        {
            Text = @"📋 Instructions for Image Processing Application:

1️⃣ Load Image: Click 'Load Image' to select an image file (PNG, JPG, BMP, GIF)

2️⃣ Apply Effects:
   • Grayscale - Converts image to black and white
   • Invert Colors - Creates negative image (inverts all colors)
   • Edge Detection - Applies Sobel edge detection filter
   • Brightness ±50% - Quick brightness adjustment buttons
   
3️⃣ Real-time Brightness: Use the slider for fine brightness control (-128 to +128)

4️⃣ Reset: Click 'Reset to Original' to restore the original image

5️⃣ Save: Save the processed image as PNG, JPG, or BMP

💡 Tip: Effects are cumulative - apply multiple effects for interesting results!",
            Location = new Point(10, 10),
            Size = new Size(690, 210),
            Font = new Font("Segoe UI", 9)
        };
        instructionsPanel.Controls.Add(lblInstructions);
    }

    /// <summary>
    /// Helper method to create separator lines
    /// </summary>
    private Label CreateSeparator(int yPos)
    {
        return new Label
        {
            BorderStyle = BorderStyle.Fixed3D,
            Location = new Point(10, yPos),
            Size = new Size(320, 2)
        };
    }

    /// <summary>
    /// Initialize file dialogs
    /// </summary>
    private void InitializeDialogs()
    {
        _openFileDialog = new OpenFileDialog
        {
            Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All Files|*.*",
            Title = "Load Image"
        };

        _saveFileDialog = new SaveFileDialog
        {
            Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp|All Files|*.*",
            Title = "Save Processed Image",
            DefaultExt = "png"
        };
    }

    /// <summary>
    /// Update button states based on whether an image is loaded
    /// </summary>
    private void UpdateButtonStates(bool imageLoaded)
    {
        _btnSave.Enabled = imageLoaded;
        _btnReset.Enabled = imageLoaded;
        _btnGrayscale.Enabled = imageLoaded;
        _btnInvert.Enabled = imageLoaded;
        _btnEdgeDetect.Enabled = imageLoaded;
        _btnBrightnessUp.Enabled = imageLoaded;
        _btnBrightnessDown.Enabled = imageLoaded;
        _trackBarBrightness.Enabled = imageLoaded;
    }

    /// <summary>
    /// Update image information display
    /// </summary>
    private void UpdateImageInfo()
    {
        if (_originalImage == null)
        {
            _lblImageInfo.Text = "No image loaded";
            return;
        }

        string format = _imageFilePath.Length > 0 
            ? Path.GetExtension(_imageFilePath).ToUpper().TrimStart('.') 
            : "Unknown";

        _lblImageInfo.Text = $"Dimensions: {_originalImage.Width} x {_originalImage.Height} px\n" +
                            $"File Size: {FormatFileSize(_imageFileSize)}\n" +
                            $"Format: {format}\n" +
                            $"Pixel Format: {_originalImage.PixelFormat}\n" +
                            $"File: {Path.GetFileName(_imageFilePath)}";
    }

    /// <summary>
    /// Format file size in human-readable format
    /// </summary>
    private string FormatFileSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F2} KB";
        return $"{bytes / (1024.0 * 1024.0):F2} MB";
    }

    #region Event Handlers

    /// <summary>
    /// Load image from file
    /// </summary>
    private void BtnLoad_Click(object? sender, EventArgs e)
    {
        if (_openFileDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                // Store file info
                _imageFilePath = _openFileDialog.FileName;
                FileInfo fileInfo = new FileInfo(_imageFilePath);
                _imageFileSize = fileInfo.Length;

                // Dispose old images
                _originalImage?.Dispose();
                _processedImage?.Dispose();

                // Load new image
                _originalImage = new Bitmap(_imageFilePath);
                _processedImage = (Bitmap)_originalImage.Clone();

                // Display images
                _pictureBoxOriginal.Image = _originalImage;
                _pictureBoxProcessed.Image = _processedImage;

                // Reset brightness
                _brightnessValue = 0;
                _trackBarBrightness.Value = 0;
                _lblBrightnessValue.Text = "0";

                // Update UI
                UpdateButtonStates(true);
                UpdateImageInfo();

                MessageBox.Show("Image loaded successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading image: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Save processed image
    /// </summary>
    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_processedImage == null) return;

        if (_saveFileDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                ImageFormat format = ImageFormat.Png;
                string ext = Path.GetExtension(_saveFileDialog.FileName).ToLower();

                format = ext switch
                {
                    ".jpg" or ".jpeg" => ImageFormat.Jpeg,
                    ".bmp" => ImageFormat.Bmp,
                    ".gif" => ImageFormat.Gif,
                    _ => ImageFormat.Png
                };

                _processedImage.Save(_saveFileDialog.FileName, format);
                MessageBox.Show("Image saved successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving image: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Reset to original image
    /// </summary>
    private void BtnReset_Click(object? sender, EventArgs e)
    {
        if (_originalImage == null) return;

        _processedImage?.Dispose();
        _processedImage = (Bitmap)_originalImage.Clone();
        _pictureBoxProcessed.Image = _processedImage;

        _brightnessValue = 0;
        _trackBarBrightness.Value = 0;
        _lblBrightnessValue.Text = "0";
    }

    /// <summary>
    /// Apply grayscale effect
    /// </summary>
    private void BtnGrayscale_Click(object? sender, EventArgs e)
    {
        if (_processedImage == null) return;
        ApplyGrayscale();
        _pictureBoxProcessed.Refresh();
    }

    /// <summary>
    /// Apply color inversion (negative) effect
    /// </summary>
    private void BtnInvert_Click(object? sender, EventArgs e)
    {
        if (_processedImage == null) return;
        ApplyInvert();
        _pictureBoxProcessed.Refresh();
    }

    /// <summary>
    /// Apply edge detection
    /// </summary>
    private void BtnEdgeDetect_Click(object? sender, EventArgs e)
    {
        if (_processedImage == null) return;
        ApplyEdgeDetection();
        _pictureBoxProcessed.Refresh();
    }

    /// <summary>
    /// Increase brightness by 50%
    /// </summary>
    private void BtnBrightnessUp_Click(object? sender, EventArgs e)
    {
        if (_processedImage == null) return;
        ApplyBrightness(64); // ~50% of 128
        _pictureBoxProcessed.Refresh();
    }

    /// <summary>
    /// Decrease brightness by 50%
    /// </summary>
    private void BtnBrightnessDown_Click(object? sender, EventArgs e)
    {
        if (_processedImage == null) return;
        ApplyBrightness(-64); // ~50% of 128
        _pictureBoxProcessed.Refresh();
    }

    /// <summary>
    /// Handle real-time brightness adjustment
    /// </summary>
    private void TrackBarBrightness_Scroll(object? sender, EventArgs e)
    {
        if (_originalImage == null) return;

        _brightnessValue = _trackBarBrightness.Value;
        _lblBrightnessValue.Text = _brightnessValue.ToString();

        // Apply brightness from original
        _processedImage?.Dispose();
        _processedImage = (Bitmap)_originalImage.Clone();
        ApplyBrightness(_brightnessValue);
        _pictureBoxProcessed.Image = _processedImage;
    }

    /// <summary>
    /// Handle fit to screen checkbox
    /// </summary>
    private void ChkFitToScreen_CheckedChanged(object? sender, EventArgs e)
    {
        PictureBoxSizeMode mode = _chkFitToScreen.Checked
            ? PictureBoxSizeMode.Zoom
            : PictureBoxSizeMode.CenterImage;

        _pictureBoxOriginal.SizeMode = mode;
        _pictureBoxProcessed.SizeMode = mode;
    }

    #endregion

    #region Image Processing Methods

    /// <summary>
    /// Apply grayscale conversion using luminance formula
    /// Grayscale = 0.299*R + 0.587*G + 0.114*B
    /// </summary>
    private void ApplyGrayscale()
    {
        if (_processedImage == null) return;

        // Lock bits for fast pixel access
        BitmapData bmpData = _processedImage.LockBits(
            new Rectangle(0, 0, _processedImage.Width, _processedImage.Height),
            ImageLockMode.ReadWrite,
            PixelFormat.Format24bppRgb);

        int bytes = Math.Abs(bmpData.Stride) * _processedImage.Height;
        byte[] rgbValues = new byte[bytes];
        Marshal.Copy(bmpData.Scan0, rgbValues, 0, bytes);

        // Process each pixel
        for (int i = 0; i < rgbValues.Length; i += 3)
        {
            // BGR format
            byte b = rgbValues[i];
            byte g = rgbValues[i + 1];
            byte r = rgbValues[i + 2];

            // Calculate grayscale using luminance formula
            byte gray = (byte)(0.299 * r + 0.587 * g + 0.114 * b);

            rgbValues[i] = gray;     // B
            rgbValues[i + 1] = gray; // G
            rgbValues[i + 2] = gray; // R
        }

        Marshal.Copy(rgbValues, 0, bmpData.Scan0, bytes);
        _processedImage.UnlockBits(bmpData);
    }

    /// <summary>
    /// Apply color inversion (negative)
    /// Inverted = 255 - Original
    /// </summary>
    private void ApplyInvert()
    {
        if (_processedImage == null) return;

        BitmapData bmpData = _processedImage.LockBits(
            new Rectangle(0, 0, _processedImage.Width, _processedImage.Height),
            ImageLockMode.ReadWrite,
            PixelFormat.Format24bppRgb);

        int bytes = Math.Abs(bmpData.Stride) * _processedImage.Height;
        byte[] rgbValues = new byte[bytes];
        Marshal.Copy(bmpData.Scan0, rgbValues, 0, bytes);

        // Invert each color component
        for (int i = 0; i < rgbValues.Length; i++)
        {
            rgbValues[i] = (byte)(255 - rgbValues[i]);
        }

        Marshal.Copy(rgbValues, 0, bmpData.Scan0, bytes);
        _processedImage.UnlockBits(bmpData);
    }

    /// <summary>
    /// Apply brightness adjustment
    /// </summary>
    private void ApplyBrightness(int brightness)
    {
        if (_processedImage == null) return;

        BitmapData bmpData = _processedImage.LockBits(
            new Rectangle(0, 0, _processedImage.Width, _processedImage.Height),
            ImageLockMode.ReadWrite,
            PixelFormat.Format24bppRgb);

        int bytes = Math.Abs(bmpData.Stride) * _processedImage.Height;
        byte[] rgbValues = new byte[bytes];
        Marshal.Copy(bmpData.Scan0, rgbValues, 0, bytes);

        // Adjust brightness for each component
        for (int i = 0; i < rgbValues.Length; i++)
        {
            int value = rgbValues[i] + brightness;
            rgbValues[i] = (byte)Math.Clamp(value, 0, 255);
        }

        Marshal.Copy(rgbValues, 0, bmpData.Scan0, bytes);
        _processedImage.UnlockBits(bmpData);
    }

    /// <summary>
    /// Apply edge detection using Sobel operator (3x3 convolution)
    /// Sobel Gx kernel:       Sobel Gy kernel:
    /// [-1  0  1]             [-1 -2 -1]
    /// [-2  0  2]             [ 0  0  0]
    /// [-1  0  1]             [ 1  2  1]
    /// </summary>
    private void ApplyEdgeDetection()
    {
        if (_processedImage == null) return;

        int width = _processedImage.Width;
        int height = _processedImage.Height;

        // First convert to grayscale
        ApplyGrayscale();

        // Create output bitmap
        Bitmap output = new Bitmap(width, height);

        // Sobel kernels
        int[,] gx = { { -1, 0, 1 }, { -2, 0, 2 }, { -1, 0, 1 } };
        int[,] gy = { { -1, -2, -1 }, { 0, 0, 0 }, { 1, 2, 1 } };

        BitmapData srcData = _processedImage.LockBits(
            new Rectangle(0, 0, width, height),
            ImageLockMode.ReadOnly,
            PixelFormat.Format24bppRgb);

        BitmapData dstData = output.LockBits(
            new Rectangle(0, 0, width, height),
            ImageLockMode.WriteOnly,
            PixelFormat.Format24bppRgb);

        int stride = srcData.Stride;
        int srcBytes = Math.Abs(stride) * height;
        int dstBytes = Math.Abs(dstData.Stride) * height;

        byte[] srcRgb = new byte[srcBytes];
        byte[] dstRgb = new byte[dstBytes];

        Marshal.Copy(srcData.Scan0, srcRgb, 0, srcBytes);

        // Apply Sobel operator
        for (int y = 1; y < height - 1; y++)
        {
            for (int x = 1; x < width - 1; x++)
            {
                int sumGx = 0;
                int sumGy = 0;

                // Apply 3x3 kernel
                for (int ky = -1; ky <= 1; ky++)
                {
                    for (int kx = -1; kx <= 1; kx++)
                    {
                        int idx = ((y + ky) * stride) + ((x + kx) * 3);
                        int pixel = srcRgb[idx]; // Use blue channel (grayscale)

                        sumGx += pixel * gx[ky + 1, kx + 1];
                        sumGy += pixel * gy[ky + 1, kx + 1];
                    }
                }

                // Calculate gradient magnitude
                int magnitude = (int)Math.Sqrt(sumGx * sumGx + sumGy * sumGy);
                magnitude = Math.Clamp(magnitude, 0, 255);

                int dstIdx = (y * dstData.Stride) + (x * 3);
                dstRgb[dstIdx] = (byte)magnitude;
                dstRgb[dstIdx + 1] = (byte)magnitude;
                dstRgb[dstIdx + 2] = (byte)magnitude;
            }
        }

        Marshal.Copy(dstRgb, 0, dstData.Scan0, dstBytes);

        _processedImage.UnlockBits(srcData);
        output.UnlockBits(dstData);

        // Replace processed image with edge detected version
        _processedImage.Dispose();
        _processedImage = output;
        _pictureBoxProcessed.Image = _processedImage;
    }

    #endregion

    /// <summary>
    /// Clean up resources
    /// </summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        _originalImage?.Dispose();
        _processedImage?.Dispose();
        _openFileDialog?.Dispose();
        _saveFileDialog?.Dispose();
    }
}



