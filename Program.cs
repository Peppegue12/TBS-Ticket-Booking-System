using System;
using System.Windows.Forms;

internal static class Program
{
    [STAThread] // Main entry point of the Windows Forms application
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new LoginForm());
    }
}
