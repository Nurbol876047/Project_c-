// ============================================================================
// TASK 2: Interactive Color Selection and Drawing Tool
// MainForm.cs - Interactive drawing with color selection and multiple tools
// ============================================================================

using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;

namespace Task2_InteractiveDrawing;

/// <summary>
/// Enumeration of available drawing tools
/// </summary>
public enum DrawingTool
{
    Freehand,
    Line,
    Rectangle,
    Ellipse
}

/// <summary>
/// Main form for the Interactive Drawing Application.
/// Features: Color selection, multiple drawing tools, brush size, save/load images.
/// </summary>
public partial class MainForm : Form
{
    // Canvas dimensions as specified (500x500)
    private const int CanvasSize = 500;

    // Drawing canvas
    private Bitmap? _canvasBitmap;
    private Graphics? _canvasGraphics;

    // Current drawing settings
    private Color _currentColor = Color.Black;
    private int _brushSize = 3;
    private DrawingTool _currentTool = DrawingTool.Freehand;

    // Mouse tracking for drawing
    private bool _isDrawing = false;
    private Point _startPoint;
    private Point _lastPoint;

    // Temporary bitmap for shape preview (rubber banding)
    private Bitmap? _tempBitmap;

    // UI Controls
    private PictureBox _pictureBox = null!;
    private Panel _colorPreview = null!;
    private ComboBox _comboBoxTools = null!;
    private TrackBar _trackBarSize = null!;
    private Label _lblSizeValue = null!;
    private Button _btnColor = null!;
    private Button _btnSave = null!;
    private Button _btnLoad = null!;
    private Button _btnClear = null!;
    private ColorDialog _colorDialog = null!;
    private SaveFileDialog _saveFileDialog = null!;
    private OpenFileDialog _openFileDialog = null!;

    /// <summary>
    /// Constructor - initializes the form and its components
    /// </summary>
    public MainForm()
    {
        InitializeComponents();
        InitializeCanvas();
        InitializeDialogs();
    }

    /// <summary>
    /// Initialize all UI components programmatically
    /// </summary>
    private void InitializeComponents()
    {
        // Form settings
        this.Text = "Task 2: Interactive Drawing Application";
        this.Size = new Size(720, 620);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        // Create PictureBox for drawing canvas
        _pictureBox = new PictureBox
        {
            Location = new Point(10, 10),
            Size = new Size(CanvasSize, CanvasSize),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            Cursor = Cursors.Cross
        };
        _pictureBox.MouseDown += PictureBox_MouseDown;
        _pictureBox.MouseMove += PictureBox_MouseMove;
        _pictureBox.MouseUp += PictureBox_MouseUp;
        this.Controls.Add(_pictureBox);

        // Create control panel on the right
        Panel controlPanel = new Panel
        {
            Location = new Point(520, 10),
            Size = new Size(180, 500),
            BorderStyle = BorderStyle.FixedSingle
        };
        this.Controls.Add(controlPanel);

        int yPos = 10;

        // Title label
        Label lblTitle = new Label
        {
            Text = "Drawing Controls",
            Location = new Point(10, yPos),
            Size = new Size(160, 25),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
        controlPanel.Controls.Add(lblTitle);
        yPos += 35;

        // Separator
        controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Color selection section
        Label lblColor = new Label
        {
            Text = "Selected Color:",
            Location = new Point(10, yPos),
            Size = new Size(100, 20),
            Font = new Font("Segoe UI", 9)
        };
        controlPanel.Controls.Add(lblColor);
        yPos += 25;

        // Color preview panel
        _colorPreview = new Panel
        {
            Location = new Point(10, yPos),
            Size = new Size(60, 30),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = _currentColor
        };
        controlPanel.Controls.Add(_colorPreview);

        // Choose Color button
        _btnColor = new Button
        {
            Text = "Choose",
            Location = new Point(80, yPos),
            Size = new Size(80, 30),
            FlatStyle = FlatStyle.Flat
        };
        _btnColor.Click += BtnColor_Click;
        controlPanel.Controls.Add(_btnColor);
        yPos += 45;

        // Separator
        controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Drawing tool selection
        Label lblTool = new Label
        {
            Text = "Drawing Tool:",
            Location = new Point(10, yPos),
            Size = new Size(100, 20),
            Font = new Font("Segoe UI", 9)
        };
        controlPanel.Controls.Add(lblTool);
        yPos += 25;

        // ComboBox for tools
        _comboBoxTools = new ComboBox
        {
            Location = new Point(10, yPos),
            Size = new Size(155, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _comboBoxTools.Items.AddRange(new object[] { "Freehand", "Line", "Rectangle", "Ellipse" });
        _comboBoxTools.SelectedIndex = 0;
        _comboBoxTools.SelectedIndexChanged += ComboBoxTools_SelectedIndexChanged;
        controlPanel.Controls.Add(_comboBoxTools);
        yPos += 40;

        // Separator
        controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Brush size section
        Label lblSize = new Label
        {
            Text = "Brush Size:",
            Location = new Point(10, yPos),
            Size = new Size(80, 20),
            Font = new Font("Segoe UI", 9)
        };
        controlPanel.Controls.Add(lblSize);

        _lblSizeValue = new Label
        {
            Text = _brushSize.ToString(),
            Location = new Point(130, yPos),
            Size = new Size(30, 20),
            Font = new Font("Segoe UI", 9, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleRight
        };
        controlPanel.Controls.Add(_lblSizeValue);
        yPos += 25;

        // TrackBar for brush size (1-10 as specified)
        _trackBarSize = new TrackBar
        {
            Location = new Point(10, yPos),
            Size = new Size(155, 45),
            Minimum = 1,
            Maximum = 10,
            Value = _brushSize,
            TickFrequency = 1
        };
        _trackBarSize.ValueChanged += TrackBarSize_ValueChanged;
        controlPanel.Controls.Add(_trackBarSize);
        yPos += 55;

        // Separator
        controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // File operations section
        Label lblFile = new Label
        {
            Text = "File Operations:",
            Location = new Point(10, yPos),
            Size = new Size(100, 20),
            Font = new Font("Segoe UI", 9)
        };
        controlPanel.Controls.Add(lblFile);
        yPos += 30;

        // Save button
        _btnSave = new Button
        {
            Text = "💾 Save Drawing",
            Location = new Point(10, yPos),
            Size = new Size(155, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightGreen
        };
        _btnSave.Click += BtnSave_Click;
        controlPanel.Controls.Add(_btnSave);
        yPos += 45;

        // Load button
        _btnLoad = new Button
        {
            Text = "📂 Load Image",
            Location = new Point(10, yPos),
            Size = new Size(155, 35),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightBlue
        };
        _btnLoad.Click += BtnLoad_Click;
        controlPanel.Controls.Add(_btnLoad);
        yPos += 55;

        // Separator
        controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Clear button
        _btnClear = new Button
        {
            Text = "🗑️ Clear Canvas",
            Location = new Point(10, yPos),
            Size = new Size(155, 40),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightCoral,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };
        _btnClear.Click += BtnClear_Click;
        controlPanel.Controls.Add(_btnClear);

        // Status label at bottom
        Label lblStatus = new Label
        {
            Text = "Task 2: Draw freely or select shapes. Use ColorDialog for colors, TrackBar for size.",
            Location = new Point(10, 520),
            Size = new Size(500, 40),
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.DarkSlateGray
        };
        this.Controls.Add(lblStatus);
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
            Size = new Size(155, 2)
        };
    }

    /// <summary>
    /// Initialize the drawing canvas
    /// </summary>
    private void InitializeCanvas()
    {
        _canvasBitmap = new Bitmap(CanvasSize, CanvasSize);
        _canvasGraphics = Graphics.FromImage(_canvasBitmap);
        _canvasGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        _canvasGraphics.Clear(Color.White);
        _pictureBox.Image = _canvasBitmap;
    }

    /// <summary>
    /// Initialize file dialogs
    /// </summary>
    private void InitializeDialogs()
    {
        // ColorDialog for color selection
        _colorDialog = new ColorDialog
        {
            AllowFullOpen = true,
            ShowHelp = true,
            Color = _currentColor
        };

        // SaveFileDialog for saving images
        _saveFileDialog = new SaveFileDialog
        {
            Filter = "PNG Image|*.png|JPEG Image|*.jpg|Bitmap Image|*.bmp|All Files|*.*",
            Title = "Save Drawing",
            DefaultExt = "png"
        };

        // OpenFileDialog for loading images
        _openFileDialog = new OpenFileDialog
        {
            Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All Files|*.*",
            Title = "Load Image"
        };
    }

    #region Event Handlers

    /// <summary>
    /// Handle color selection via ColorDialog
    /// </summary>
    private void BtnColor_Click(object? sender, EventArgs e)
    {
        if (_colorDialog.ShowDialog() == DialogResult.OK)
        {
            _currentColor = _colorDialog.Color;
            _colorPreview.BackColor = _currentColor;
        }
    }

    /// <summary>
    /// Handle tool selection change
    /// </summary>
    private void ComboBoxTools_SelectedIndexChanged(object? sender, EventArgs e)
    {
        _currentTool = (DrawingTool)_comboBoxTools.SelectedIndex;
    }

    /// <summary>
    /// Handle brush size change
    /// </summary>
    private void TrackBarSize_ValueChanged(object? sender, EventArgs e)
    {
        _brushSize = _trackBarSize.Value;
        _lblSizeValue.Text = _brushSize.ToString();
    }

    /// <summary>
    /// Handle mouse down - start drawing
    /// </summary>
    private void PictureBox_MouseDown(object? sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            _isDrawing = true;
            _startPoint = e.Location;
            _lastPoint = e.Location;

            // For shapes, create a temporary bitmap for rubber banding preview
            if (_currentTool != DrawingTool.Freehand && _canvasBitmap != null)
            {
                _tempBitmap = (Bitmap)_canvasBitmap.Clone();
            }
        }
    }

    /// <summary>
    /// Handle mouse move - continue drawing
    /// </summary>
    private void PictureBox_MouseMove(object? sender, MouseEventArgs e)
    {
        if (!_isDrawing || _canvasGraphics == null) return;

        using (Pen pen = new Pen(_currentColor, _brushSize))
        {
            pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
            pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;

            if (_currentTool == DrawingTool.Freehand)
            {
                // Freehand drawing - draw continuous lines
                _canvasGraphics.DrawLine(pen, _lastPoint, e.Location);
                _lastPoint = e.Location;
                _pictureBox.Refresh();
            }
            else
            {
                // Shape drawing - show preview (rubber banding effect)
                if (_tempBitmap != null)
                {
                    // Restore the original bitmap
                    using (Graphics g = Graphics.FromImage(_canvasBitmap!))
                    {
                        g.DrawImage(_tempBitmap, 0, 0);
                    }

                    // Draw the preview shape
                    DrawShape(_canvasGraphics, pen, _startPoint, e.Location);
                    _pictureBox.Refresh();
                }
            }
        }
    }

    /// <summary>
    /// Handle mouse up - finish drawing
    /// </summary>
    private void PictureBox_MouseUp(object? sender, MouseEventArgs e)
    {
        if (!_isDrawing || _canvasGraphics == null) return;

        _isDrawing = false;

        if (_currentTool != DrawingTool.Freehand)
        {
            // For shapes, finalize the drawing
            if (_tempBitmap != null)
            {
                // Restore the original bitmap first
                using (Graphics g = Graphics.FromImage(_canvasBitmap!))
                {
                    g.DrawImage(_tempBitmap, 0, 0);
                }

                // Then draw the final shape
                using (Pen pen = new Pen(_currentColor, _brushSize))
                {
                    pen.StartCap = System.Drawing.Drawing2D.LineCap.Round;
                    pen.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    DrawShape(_canvasGraphics, pen, _startPoint, e.Location);
                }

                _tempBitmap.Dispose();
                _tempBitmap = null;
            }
        }

        _pictureBox.Refresh();
    }

    /// <summary>
    /// Draw shape based on current tool
    /// </summary>
    private void DrawShape(Graphics g, Pen pen, Point start, Point end)
    {
        // Calculate rectangle bounds from two points
        int x = Math.Min(start.X, end.X);
        int y = Math.Min(start.Y, end.Y);
        int width = Math.Abs(end.X - start.X);
        int height = Math.Abs(end.Y - start.Y);

        switch (_currentTool)
        {
            case DrawingTool.Line:
                g.DrawLine(pen, start, end);
                break;

            case DrawingTool.Rectangle:
                g.DrawRectangle(pen, x, y, width, height);
                break;

            case DrawingTool.Ellipse:
                g.DrawEllipse(pen, x, y, width, height);
                break;
        }
    }

    /// <summary>
    /// Save drawing to file
    /// </summary>
    private void BtnSave_Click(object? sender, EventArgs e)
    {
        if (_saveFileDialog.ShowDialog() == DialogResult.OK && _canvasBitmap != null)
        {
            try
            {
                // Determine format from extension
                ImageFormat format = ImageFormat.Png;
                string ext = Path.GetExtension(_saveFileDialog.FileName).ToLower();
                
                format = ext switch
                {
                    ".jpg" or ".jpeg" => ImageFormat.Jpeg,
                    ".bmp" => ImageFormat.Bmp,
                    ".gif" => ImageFormat.Gif,
                    _ => ImageFormat.Png
                };

                _canvasBitmap.Save(_saveFileDialog.FileName, format);
                MessageBox.Show("Drawing saved successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Load image from file
    /// </summary>
    private void BtnLoad_Click(object? sender, EventArgs e)
    {
        if (_openFileDialog.ShowDialog() == DialogResult.OK)
        {
            try
            {
                using (Image loadedImage = Image.FromFile(_openFileDialog.FileName))
                {
                    // Clear canvas and draw loaded image
                    _canvasGraphics?.Clear(Color.White);
                    
                    // Scale image to fit canvas if needed
                    float scale = Math.Min(
                        (float)CanvasSize / loadedImage.Width,
                        (float)CanvasSize / loadedImage.Height);
                    
                    int newWidth = (int)(loadedImage.Width * scale);
                    int newHeight = (int)(loadedImage.Height * scale);
                    int x = (CanvasSize - newWidth) / 2;
                    int y = (CanvasSize - newHeight) / 2;

                    _canvasGraphics?.DrawImage(loadedImage, x, y, newWidth, newHeight);
                }
                
                _pictureBox.Refresh();
                MessageBox.Show("Image loaded successfully!", "Success", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading file: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    /// <summary>
    /// Clear the canvas
    /// </summary>
    private void BtnClear_Click(object? sender, EventArgs e)
    {
        _canvasGraphics?.Clear(Color.White);
        _pictureBox.Refresh();
    }

    #endregion

    /// <summary>
    /// Clean up resources
    /// </summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        _canvasGraphics?.Dispose();
        _canvasBitmap?.Dispose();
        _tempBitmap?.Dispose();
        _colorDialog?.Dispose();
        _saveFileDialog?.Dispose();
        _openFileDialog?.Dispose();
    }
}

