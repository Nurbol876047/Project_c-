// ============================================================================
// TASK 3: Geometric Pattern Generator
// MainForm.cs - Pattern generation with multiple pattern types and customization
// ============================================================================

using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

namespace Task3_PatternGenerator;

/// <summary>
/// Enumeration of available pattern types
/// </summary>
public enum PatternType
{
    ConcentricCircles,
    Checkerboard,
    DiagonalLines,
    Spiral
}

/// <summary>
/// Main form for the Geometric Pattern Generator.
/// Features: Multiple pattern types, color customization, density control, random colors.
/// </summary>
public partial class MainForm : Form
{
    // Canvas dimensions
    private const int CanvasSize = 500;

    // Drawing canvas
    private Bitmap? _canvasBitmap;
    private Graphics? _canvasGraphics;

    // Pattern settings
    private Color _primaryColor = Color.Blue;
    private Color _secondaryColor = Color.White;
    private int _complexity = 10;
    private bool _useRandomColors = false;
    private Random _random = new Random();

    // UI Controls
    private PictureBox _pictureBox = null!;
    private ComboBox _comboBoxPattern = null!;
    private NumericUpDown _numericComplexity = null!;
    private Panel _primaryColorPreview = null!;
    private Panel _secondaryColorPreview = null!;
    private CheckBox _checkBoxRandom = null!;
    private Button _btnGenerate = null!;
    private Button _btnPrimaryColor = null!;
    private Button _btnSecondaryColor = null!;
    private Label _lblTime = null!;
    private ColorDialog _colorDialog = null!;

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
        this.Text = "Task 3: Geometric Pattern Generator";
        this.Size = new Size(750, 620);
        this.StartPosition = FormStartPosition.CenterScreen;
        this.FormBorderStyle = FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;

        // Create PictureBox for pattern display
        _pictureBox = new PictureBox
        {
            Location = new Point(10, 10),
            Size = new Size(CanvasSize, CanvasSize),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White
        };
        this.Controls.Add(_pictureBox);

        // Create control panel
        Panel controlPanel = new Panel
        {
            Location = new Point(520, 10),
            Size = new Size(210, 500),
            BorderStyle = BorderStyle.FixedSingle
        };
        this.Controls.Add(controlPanel);

        int yPos = 10;

        // Title
        Label lblTitle = new Label
        {
            Text = "Pattern Controls",
            Location = new Point(10, yPos),
            Size = new Size(190, 25),
            Font = new Font("Segoe UI", 11, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter
        };
        controlPanel.Controls.Add(lblTitle);
        yPos += 35;

        // Separator
        controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Pattern type selection
        Label lblPattern = new Label
        {
            Text = "Pattern Type:",
            Location = new Point(10, yPos),
            Size = new Size(100, 20),
            Font = new Font("Segoe UI", 9)
        };
        controlPanel.Controls.Add(lblPattern);
        yPos += 25;

        _comboBoxPattern = new ComboBox
        {
            Location = new Point(10, yPos),
            Size = new Size(185, 25),
            DropDownStyle = ComboBoxStyle.DropDownList
        };
        _comboBoxPattern.Items.AddRange(new object[] 
        { 
            "Concentric Circles", 
            "Checkerboard", 
            "Diagonal Lines", 
            "Spiral Pattern" 
        });
        _comboBoxPattern.SelectedIndex = 0;
        controlPanel.Controls.Add(_comboBoxPattern);
        yPos += 40;

        // Separator
        controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Complexity/Density control
        Label lblComplexity = new Label
        {
            Text = "Pattern Density/Complexity:",
            Location = new Point(10, yPos),
            Size = new Size(180, 20),
            Font = new Font("Segoe UI", 9)
        };
        controlPanel.Controls.Add(lblComplexity);
        yPos += 25;

        _numericComplexity = new NumericUpDown
        {
            Location = new Point(10, yPos),
            Size = new Size(100, 25),
            Minimum = 3,
            Maximum = 50,
            Value = 10,
            Increment = 1
        };
        _numericComplexity.ValueChanged += (s, e) => _complexity = (int)_numericComplexity.Value;
        controlPanel.Controls.Add(_numericComplexity);
        yPos += 40;

        // Separator
        controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Primary color selection
        Label lblPrimary = new Label
        {
            Text = "Primary Color:",
            Location = new Point(10, yPos),
            Size = new Size(100, 20),
            Font = new Font("Segoe UI", 9)
        };
        controlPanel.Controls.Add(lblPrimary);
        yPos += 25;

        _primaryColorPreview = new Panel
        {
            Location = new Point(10, yPos),
            Size = new Size(40, 25),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = _primaryColor
        };
        controlPanel.Controls.Add(_primaryColorPreview);

        _btnPrimaryColor = new Button
        {
            Text = "Select",
            Location = new Point(60, yPos),
            Size = new Size(70, 25),
            FlatStyle = FlatStyle.Flat
        };
        _btnPrimaryColor.Click += BtnPrimaryColor_Click;
        controlPanel.Controls.Add(_btnPrimaryColor);
        yPos += 35;

        // Secondary color selection
        Label lblSecondary = new Label
        {
            Text = "Secondary Color:",
            Location = new Point(10, yPos),
            Size = new Size(110, 20),
            Font = new Font("Segoe UI", 9)
        };
        controlPanel.Controls.Add(lblSecondary);
        yPos += 25;

        _secondaryColorPreview = new Panel
        {
            Location = new Point(10, yPos),
            Size = new Size(40, 25),
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = _secondaryColor
        };
        controlPanel.Controls.Add(_secondaryColorPreview);

        _btnSecondaryColor = new Button
        {
            Text = "Select",
            Location = new Point(60, yPos),
            Size = new Size(70, 25),
            FlatStyle = FlatStyle.Flat
        };
        _btnSecondaryColor.Click += BtnSecondaryColor_Click;
        controlPanel.Controls.Add(_btnSecondaryColor);
        yPos += 40;

        // Random colors checkbox
        _checkBoxRandom = new CheckBox
        {
            Text = "Use Random Colors",
            Location = new Point(10, yPos),
            Size = new Size(180, 25),
            Font = new Font("Segoe UI", 9)
        };
        _checkBoxRandom.CheckedChanged += (s, e) => _useRandomColors = _checkBoxRandom.Checked;
        controlPanel.Controls.Add(_checkBoxRandom);
        yPos += 35;

        // Separator
        controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Generate button
        _btnGenerate = new Button
        {
            Text = "🎨 Generate Pattern",
            Location = new Point(10, yPos),
            Size = new Size(185, 45),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.LightGreen,
            Font = new Font("Segoe UI", 10, FontStyle.Bold)
        };
        _btnGenerate.Click += BtnGenerate_Click;
        controlPanel.Controls.Add(_btnGenerate);
        yPos += 60;

        // Separator
        controlPanel.Controls.Add(CreateSeparator(yPos));
        yPos += 15;

        // Generation time display
        Label lblTimeTitle = new Label
        {
            Text = "Generation Time:",
            Location = new Point(10, yPos),
            Size = new Size(120, 20),
            Font = new Font("Segoe UI", 9)
        };
        controlPanel.Controls.Add(lblTimeTitle);
        yPos += 22;

        _lblTime = new Label
        {
            Text = "0 ms",
            Location = new Point(10, yPos),
            Size = new Size(180, 25),
            Font = new Font("Segoe UI", 12, FontStyle.Bold),
            ForeColor = Color.DarkGreen
        };
        controlPanel.Controls.Add(_lblTime);

        // Status label
        Label lblStatus = new Label
        {
            Text = "Task 3: Select pattern type, adjust complexity, choose colors and generate!",
            Location = new Point(10, 520),
            Size = new Size(500, 40),
            Font = new Font("Segoe UI", 9),
            ForeColor = Color.DarkSlateGray
        };
        this.Controls.Add(lblStatus);

        // Initialize ColorDialog
        _colorDialog = new ColorDialog
        {
            AllowFullOpen = true,
            ShowHelp = true
        };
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
            Size = new Size(185, 2)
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

    #region Event Handlers

    /// <summary>
    /// Select primary color
    /// </summary>
    private void BtnPrimaryColor_Click(object? sender, EventArgs e)
    {
        _colorDialog.Color = _primaryColor;
        if (_colorDialog.ShowDialog() == DialogResult.OK)
        {
            _primaryColor = _colorDialog.Color;
            _primaryColorPreview.BackColor = _primaryColor;
        }
    }

    /// <summary>
    /// Select secondary color
    /// </summary>
    private void BtnSecondaryColor_Click(object? sender, EventArgs e)
    {
        _colorDialog.Color = _secondaryColor;
        if (_colorDialog.ShowDialog() == DialogResult.OK)
        {
            _secondaryColor = _colorDialog.Color;
            _secondaryColorPreview.BackColor = _secondaryColor;
        }
    }

    /// <summary>
    /// Generate the selected pattern
    /// </summary>
    private void BtnGenerate_Click(object? sender, EventArgs e)
    {
        if (_canvasGraphics == null) return;

        // Start timing
        Stopwatch stopwatch = Stopwatch.StartNew();

        // Clear canvas
        _canvasGraphics.Clear(Color.White);

        // Get pattern type
        PatternType pattern = (PatternType)_comboBoxPattern.SelectedIndex;

        // Generate pattern
        switch (pattern)
        {
            case PatternType.ConcentricCircles:
                DrawConcentricCircles();
                break;
            case PatternType.Checkerboard:
                DrawCheckerboard();
                break;
            case PatternType.DiagonalLines:
                DrawDiagonalLines();
                break;
            case PatternType.Spiral:
                DrawSpiral();
                break;
        }

        // Stop timing and display
        stopwatch.Stop();
        _lblTime.Text = $"{stopwatch.ElapsedMilliseconds} ms";

        _pictureBox.Refresh();
    }

    #endregion

    #region Pattern Drawing Methods

    /// <summary>
    /// Draw concentric circles with alternating colors
    /// 10 circles with increasing radius (or based on complexity setting)
    /// </summary>
    private void DrawConcentricCircles()
    {
        if (_canvasGraphics == null) return;

        int centerX = CanvasSize / 2;
        int centerY = CanvasSize / 2;
        int maxRadius = CanvasSize / 2 - 10;
        int circleCount = _complexity;

        for (int i = circleCount; i > 0; i--)
        {
            // Calculate radius for this circle
            int radius = (maxRadius * i) / circleCount;
            
            // Get color (alternating or random)
            Color color;
            if (_useRandomColors)
            {
                color = Color.FromArgb(_random.Next(256), _random.Next(256), _random.Next(256));
            }
            else
            {
                color = (i % 2 == 0) ? _primaryColor : _secondaryColor;
            }

            // Draw filled circle
            using (SolidBrush brush = new SolidBrush(color))
            {
                _canvasGraphics.FillEllipse(brush, 
                    centerX - radius, centerY - radius, 
                    radius * 2, radius * 2);
            }

            // Draw outline
            using (Pen pen = new Pen(Color.Black, 1))
            {
                _canvasGraphics.DrawEllipse(pen, 
                    centerX - radius, centerY - radius, 
                    radius * 2, radius * 2);
            }
        }
    }

    /// <summary>
    /// Draw checkerboard pattern with 8x8 grid (or based on complexity)
    /// Alternating black and white squares (or custom colors)
    /// </summary>
    private void DrawCheckerboard()
    {
        if (_canvasGraphics == null) return;

        int gridSize = _complexity;
        int cellWidth = CanvasSize / gridSize;
        int cellHeight = CanvasSize / gridSize;

        for (int row = 0; row < gridSize; row++)
        {
            for (int col = 0; col < gridSize; col++)
            {
                // Determine color for this cell
                Color color;
                if (_useRandomColors)
                {
                    color = Color.FromArgb(_random.Next(256), _random.Next(256), _random.Next(256));
                }
                else
                {
                    color = ((row + col) % 2 == 0) ? _primaryColor : _secondaryColor;
                }

                // Draw cell
                using (SolidBrush brush = new SolidBrush(color))
                {
                    _canvasGraphics.FillRectangle(brush, 
                        col * cellWidth, row * cellHeight, 
                        cellWidth, cellHeight);
                }
            }
        }

        // Draw grid lines
        using (Pen pen = new Pen(Color.Gray, 1))
        {
            for (int i = 0; i <= gridSize; i++)
            {
                _canvasGraphics.DrawLine(pen, i * cellWidth, 0, i * cellWidth, CanvasSize);
                _canvasGraphics.DrawLine(pen, 0, i * cellHeight, CanvasSize, i * cellHeight);
            }
        }
    }

    /// <summary>
    /// Draw diagonal lines pattern at 45-degree angles
    /// Lines cover the entire canvas
    /// </summary>
    private void DrawDiagonalLines()
    {
        if (_canvasGraphics == null) return;

        int lineSpacing = CanvasSize / _complexity;
        int totalLines = _complexity * 3; // Enough to cover diagonal

        // Draw diagonal lines from top-left to bottom-right
        for (int i = -totalLines; i <= totalLines; i++)
        {
            Color color;
            if (_useRandomColors)
            {
                color = Color.FromArgb(_random.Next(256), _random.Next(256), _random.Next(256));
            }
            else
            {
                color = (i % 2 == 0) ? _primaryColor : _secondaryColor;
            }

            using (Pen pen = new Pen(color, 2))
            {
                int offset = i * lineSpacing;
                // Line at 45 degrees
                _canvasGraphics.DrawLine(pen, offset, 0, offset + CanvasSize, CanvasSize);
            }
        }

        // Draw opposite diagonal lines
        for (int i = -totalLines; i <= totalLines; i++)
        {
            Color color;
            if (_useRandomColors)
            {
                color = Color.FromArgb(_random.Next(256), _random.Next(256), _random.Next(256));
            }
            else
            {
                color = (i % 2 == 0) ? _secondaryColor : _primaryColor;
            }

            using (Pen pen = new Pen(color, 2))
            {
                int offset = i * lineSpacing;
                // Line at -45 degrees
                _canvasGraphics.DrawLine(pen, offset, CanvasSize, offset + CanvasSize, 0);
            }
        }
    }

    /// <summary>
    /// Draw spiral pattern using mathematical formula
    /// Creates an Archimedean spiral using line segments
    /// </summary>
    private void DrawSpiral()
    {
        if (_canvasGraphics == null) return;

        int centerX = CanvasSize / 2;
        int centerY = CanvasSize / 2;
        
        // Spiral parameters
        double a = 0;  // Starting radius
        double b = 3;  // Growth rate
        int rotations = _complexity;
        int pointsPerRotation = 100;
        int totalPoints = rotations * pointsPerRotation;

        Point[] points = new Point[totalPoints];

        // Generate spiral points using parametric equations
        // r = a + b * theta (Archimedean spiral)
        for (int i = 0; i < totalPoints; i++)
        {
            double theta = (2 * Math.PI * i) / pointsPerRotation;
            double r = a + b * theta;
            
            int x = centerX + (int)(r * Math.Cos(theta));
            int y = centerY + (int)(r * Math.Sin(theta));
            
            points[i] = new Point(x, y);
        }

        // Draw spiral segments with colors
        for (int i = 1; i < totalPoints; i++)
        {
            Color color;
            if (_useRandomColors)
            {
                color = Color.FromArgb(_random.Next(256), _random.Next(256), _random.Next(256));
            }
            else
            {
                // Gradient effect between primary and secondary colors
                float ratio = (float)i / totalPoints;
                int r = (int)(_primaryColor.R + (_secondaryColor.R - _primaryColor.R) * ratio);
                int g = (int)(_primaryColor.G + (_secondaryColor.G - _primaryColor.G) * ratio);
                int bl = (int)(_primaryColor.B + (_secondaryColor.B - _primaryColor.B) * ratio);
                color = Color.FromArgb(r, g, bl);
            }

            using (Pen pen = new Pen(color, 2))
            {
                _canvasGraphics.DrawLine(pen, points[i - 1], points[i]);
            }
        }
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
        _colorDialog?.Dispose();
    }
}

