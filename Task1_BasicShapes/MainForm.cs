// ============================================================================
// TASK 1: Basic Shape Drawing Application
// MainForm.cs - Main form with drawing canvas and shape controls
// ============================================================================

using System.Drawing;
using System.Windows.Forms;

namespace Task1_BasicShapes;

/// <summary>
/// Main form for the Basic Shape Drawing Application.
/// Demonstrates drawing lines, rectangles, and ellipses using GDI+ Graphics class.
/// </summary>
public partial class MainForm : Form
{
    // Drawing canvas bitmap for persistent drawing
    private Bitmap? _canvasBitmap;
    private Graphics? _canvasGraphics;

    // Canvas dimensions as specified in requirements
    private const int CanvasWidth = 600;
    private const int CanvasHeight = 400;

    // UI Controls
    private PictureBox _pictureBox = null!;
    private Button _btnDrawLine = null!;
    private Button _btnDrawRectangle = null!;
    private Button _btnDrawEllipse = null!;
    private Button _btnDrawFilledRect = null!;
    private Button _btnDrawFilledEllipse = null!;
    private Button _btnDrawAll = null!;
    private Button _btnClear = null!;

    /// <summary>
    /// Constructor - initializes the form and its components
    /// </summary>
    public MainForm()
    {
        InitializeComponents();
        InitializeCanvas();
    }

    /// <summary>
    /// Initialize all UI components programmatically
    /// </summary>
    private void InitializeComponents()
    {
        // Form settings
        this.Text = "Task 1: Basic Shape Drawing Application";
        this.Size = new Size(800, 550);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        // Create PictureBox for drawing canvas
        _pictureBox = new PictureBox
        {
            Location = new Point(10, 10),
            Size = new Size(CanvasWidth, CanvasHeight),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White
        };
        this.Controls.Add(_pictureBox);

        // Create control panel
        Panel controlPanel = new Panel
        {
            Location = new Point(620, 10),
            Size = new Size(160, 400),
            BorderStyle = BorderStyle.FixedSingle
        };
        this.Controls.Add(controlPanel);

        // Panel title label
        Label lblTitle = new Label
        {
            Text = "Shape Controls",
            Location = new Point(10, 10),
            Size = new Size(140, 20),
            Font = new Font("Segoe UI", 10, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
        controlPanel.Controls.Add(lblTitle);

        // Button: Draw Red Line
        _btnDrawLine = new Button
        {
            Text = "Draw Red Line",
            Location = new Point(10, 45),
            Size = new Size(140, 35),
            BackColor = Color.LightCoral,
            FlatStyle = FlatStyle.Flat
        };
        _btnDrawLine.Click += BtnDrawLine_Click;
        controlPanel.Controls.Add(_btnDrawLine);

        // Button: Draw Blue Rectangle
        _btnDrawRectangle = new Button
        {
            Text = "Draw Blue Rectangle",
            Location = new Point(10, 90),
            Size = new Size(140, 35),
            BackColor = Color.LightBlue,
            FlatStyle = FlatStyle.Flat
        };
        _btnDrawRectangle.Click += BtnDrawRectangle_Click;
        controlPanel.Controls.Add(_btnDrawRectangle);

        // Button: Draw Green Ellipse
        _btnDrawEllipse = new Button
        {
            Text = "Draw Green Ellipse",
            Location = new Point(10, 135),
            Size = new Size(140, 35),
            BackColor = Color.LightGreen,
            FlatStyle = FlatStyle.Flat
        };
        _btnDrawEllipse.Click += BtnDrawEllipse_Click;
        controlPanel.Controls.Add(_btnDrawEllipse);

        // Button: Draw Yellow Filled Rectangle
        _btnDrawFilledRect = new Button
        {
            Text = "Filled Yellow Rect",
            Location = new Point(10, 180),
            Size = new Size(140, 35),
            BackColor = Color.LightYellow,
            FlatStyle = FlatStyle.Flat
        };
        _btnDrawFilledRect.Click += BtnDrawFilledRect_Click;
        controlPanel.Controls.Add(_btnDrawFilledRect);

        // Button: Draw Purple Filled Ellipse
        _btnDrawFilledEllipse = new Button
        {
            Text = "Filled Purple Ellipse",
            Location = new Point(10, 225),
            Size = new Size(140, 35),
            BackColor = Color.Plum,
            FlatStyle = FlatStyle.Flat
        };
        _btnDrawFilledEllipse.Click += BtnDrawFilledEllipse_Click;
        controlPanel.Controls.Add(_btnDrawFilledEllipse);

        // Separator
        Label separator = new Label
        {
            BorderStyle = BorderStyle.Fixed3D,
            Location = new Point(10, 275),
            Size = new Size(140, 2)
        };
        controlPanel.Controls.Add(separator);

        // Button: Draw All Shapes
        _btnDrawAll = new Button
        {
            Text = "Draw All Shapes",
            Location = new Point(10, 290),
            Size = new Size(140, 40),
            BackColor = Color.LightSteelBlue,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };
        _btnDrawAll.Click += BtnDrawAll_Click;
        controlPanel.Controls.Add(_btnDrawAll);

        // Button: Clear Canvas
        _btnClear = new Button
        {
            Text = "Clear Canvas",
            Location = new Point(10, 340),
            Size = new Size(140, 40),
            BackColor = Color.LightGray,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        };
        _btnClear.Click += BtnClear_Click;
        controlPanel.Controls.Add(_btnClear);

        // Information label at the bottom
        Label lblInfo = new Label
        {
            Text = "Laboratory Work 11: GDI+ Graphics Drawing\nClick buttons to draw shapes on the canvas.",
            Location = new Point(10, 420),
            Size = new Size(600, 40),
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.DarkSlateGray
        };
        this.Controls.Add(lblInfo);
    }

    /// <summary>
    /// Initialize the drawing canvas with a white bitmap
    /// </summary>
    private void InitializeCanvas()
    {
        // Create a bitmap for the canvas
        _canvasBitmap = new Bitmap(CanvasWidth, CanvasHeight);
        _canvasGraphics = Graphics.FromImage(_canvasBitmap);
        
        // Set high quality rendering
        _canvasGraphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        _canvasGraphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        
        // Clear to white
        _canvasGraphics.Clear(Color.White);
        
        // Assign bitmap to PictureBox
        _pictureBox.Image = _canvasBitmap;
    }

    /// <summary>
    /// Draw a red line from (50,50) to (200,150)
    /// </summary>
    private void BtnDrawLine_Click(object? sender, EventArgs e)
    {
        if (_canvasGraphics == null) return;

        // Create red pen with thickness of 3 pixels
        using (Pen redPen = new Pen(Color.Red, 3f))
        {
            // DrawLine(Pen, x1, y1, x2, y2) - draws a line from point (x1,y1) to (x2,y2)
            _canvasGraphics.DrawLine(redPen, 50, 50, 200, 150);
        }

        // Draw label for the shape
        using (Font font = new Font("Segoe UI", 9))
        using (SolidBrush brush = new SolidBrush(Color.Red))
        {
            _canvasGraphics.DrawString("Red Line", font, brush, 205, 140);
        }

        // Refresh the PictureBox to show changes
        _pictureBox.Refresh();
    }

    /// <summary>
    /// Draw a blue rectangle outline at (250,50) with width 100 and height 80
    /// </summary>
    private void BtnDrawRectangle_Click(object? sender, EventArgs e)
    {
        if (_canvasGraphics == null) return;

        // Create blue pen with thickness of 2 pixels
        using (Pen bluePen = new Pen(Color.Blue, 2f))
        {
            // DrawRectangle(Pen, x, y, width, height) - draws rectangle outline
            // x, y define the top-left corner position
            _canvasGraphics.DrawRectangle(bluePen, 250, 50, 100, 80);
        }

        // Draw label for the shape
        using (Font font = new Font("Segoe UI", 9))
        using (SolidBrush brush = new SolidBrush(Color.Blue))
        {
            _canvasGraphics.DrawString("Blue Rectangle", font, brush, 250, 135);
        }

        _pictureBox.Refresh();
    }

    /// <summary>
    /// Draw a green ellipse outline at (400,50) with width 120 and height 70
    /// </summary>
    private void BtnDrawEllipse_Click(object? sender, EventArgs e)
    {
        if (_canvasGraphics == null) return;

        // Create green pen with thickness of 2 pixels
        using (Pen greenPen = new Pen(Color.Green, 2f))
        {
            // DrawEllipse(Pen, x, y, width, height) - draws ellipse outline
            // The ellipse is drawn within the bounding rectangle defined by x, y, width, height
            _canvasGraphics.DrawEllipse(greenPen, 400, 50, 120, 70);
        }

        // Draw label for the shape
        using (Font font = new Font("Segoe UI", 9))
        using (SolidBrush brush = new SolidBrush(Color.Green))
        {
            _canvasGraphics.DrawString("Green Ellipse", font, brush, 420, 125);
        }

        _pictureBox.Refresh();
    }

    /// <summary>
    /// Draw a yellow filled rectangle at (50,200) with width 90 and height 60
    /// </summary>
    private void BtnDrawFilledRect_Click(object? sender, EventArgs e)
    {
        if (_canvasGraphics == null) return;

        // Create yellow brush for filling
        using (SolidBrush yellowBrush = new SolidBrush(Color.Yellow))
        {
            // FillRectangle(Brush, x, y, width, height) - draws a filled rectangle
            _canvasGraphics.FillRectangle(yellowBrush, 50, 200, 90, 60);
        }

        // Draw black outline for better visibility
        using (Pen blackPen = new Pen(Color.Black, 1f))
        {
            _canvasGraphics.DrawRectangle(blackPen, 50, 200, 90, 60);
        }

        // Draw label for the shape
        using (Font font = new Font("Segoe UI", 9))
        using (SolidBrush brush = new SolidBrush(Color.DarkGoldenrod))
        {
            _canvasGraphics.DrawString("Yellow Filled Rect", font, brush, 50, 265);
        }

        _pictureBox.Refresh();
    }

    /// <summary>
    /// Draw a purple filled ellipse at (200,200) with width 100 and height 90
    /// </summary>
    private void BtnDrawFilledEllipse_Click(object? sender, EventArgs e)
    {
        if (_canvasGraphics == null) return;

        // Create purple brush for filling
        using (SolidBrush purpleBrush = new SolidBrush(Color.Purple))
        {
            // FillEllipse(Brush, x, y, width, height) - draws a filled ellipse
            _canvasGraphics.FillEllipse(purpleBrush, 200, 200, 100, 90);
        }

        // Draw label for the shape
        using (Font font = new Font("Segoe UI", 9))
        using (SolidBrush brush = new SolidBrush(Color.Purple))
        {
            _canvasGraphics.DrawString("Purple Filled Ellipse", font, brush, 200, 295);
        }

        _pictureBox.Refresh();
    }

    /// <summary>
    /// Draw all shapes at once
    /// </summary>
    private void BtnDrawAll_Click(object? sender, EventArgs e)
    {
        // First clear the canvas
        BtnClear_Click(sender, e);

        // Draw all shapes
        BtnDrawLine_Click(sender, e);
        BtnDrawRectangle_Click(sender, e);
        BtnDrawEllipse_Click(sender, e);
        BtnDrawFilledRect_Click(sender, e);
        BtnDrawFilledEllipse_Click(sender, e);

        // Add title
        if (_canvasGraphics != null)
        {
            using (Font titleFont = new Font("Segoe UI", 12, FontStyle.Bold))
            using (SolidBrush brush = new SolidBrush(Color.DarkSlateGray))
            {
                _canvasGraphics.DrawString("All Shapes Demonstration", titleFont, brush, 200, 350);
            }
            _pictureBox.Refresh();
        }
    }

    /// <summary>
    /// Clear the canvas to white
    /// </summary>
    private void BtnClear_Click(object? sender, EventArgs e)
    {
        if (_canvasGraphics == null) return;

        // Clear the canvas to white background
        _canvasGraphics.Clear(Color.White);
        _pictureBox.Refresh();
    }

    /// <summary>
    /// Clean up resources when form is closing
    /// </summary>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        base.OnFormClosing(e);
        
        // Dispose of graphics resources
        _canvasGraphics?.Dispose();
        _canvasBitmap?.Dispose();
    }
}

