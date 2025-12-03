// ============================================================================
// TASK 1: Basic Shape Drawing Application
// Laboratory Work 11 - Drawing Graphics and Handling Images in Windows Forms
// ============================================================================
// This program demonstrates fundamental shape drawing capabilities using 
// the Graphics class in GDI+. It creates a simple drawing program with 
// buttons to draw various shapes at fixed positions.
// ============================================================================

namespace Task1_BasicShapes;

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

