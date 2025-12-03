// ============================================================================
// TASK 3: Geometric Pattern Generator
// Laboratory Work 11 - Drawing Graphics and Handling Images in Windows Forms
// ============================================================================
// This program generates and displays various geometric patterns programmatically.
// Patterns include: Concentric Circles, Checkerboard, Diagonal Lines, Spiral.
// Features customizable colors and pattern density controls.
// ============================================================================

namespace Task3_PatternGenerator;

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

