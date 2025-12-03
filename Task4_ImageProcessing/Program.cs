// ============================================================================
// TASK 4: Image Processing and Effects Application
// Laboratory Work 11 - Drawing Graphics and Handling Images in Windows Forms
// ============================================================================
// This program implements image processing with various effects:
// - Grayscale conversion
// - Color inversion (negative)
// - Brightness adjustment
// - Edge detection using convolution matrix
// Features side-by-side comparison of original and processed images.
// ============================================================================

namespace Task4_ImageProcessing;

static class Program
{
    /// <summary>
    /// The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}

