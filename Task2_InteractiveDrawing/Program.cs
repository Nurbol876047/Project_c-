// ============================================================================
// TASK 2: Interactive Color Selection and Drawing Tool
// Laboratory Work 11 - Drawing Graphics and Handling Images in Windows Forms
// ============================================================================
// This program implements an interactive drawing application with custom 
// color selection, multiple drawing tools (Freehand, Rectangle, Ellipse),
// brush size control, and file save/load functionality.
// ============================================================================

namespace Task2_InteractiveDrawing;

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

