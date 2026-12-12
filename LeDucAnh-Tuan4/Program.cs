namespace MyWinFormsApp;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Use a font with Vietnamese glyphs when available on the Wine host.
        const string fallbackFamily = "Liberation Sans";
        using var fallbackFont = new Font(fallbackFamily, 9F);
        if (fallbackFont.Name == fallbackFamily)
        {
            Application.SetDefaultFont(fallbackFont);
        }

        Application.Run(new Form1());
    }
}
