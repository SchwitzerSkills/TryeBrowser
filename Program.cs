using CefSharp;
using CefSharp.WinForms;

namespace TryeBrowser
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.

            var settings = new CefSettings();

            // 🔒 Privacy Settings
            settings.CachePath = ""; // Kein Cache
            settings.PersistSessionCookies = false;
            settings.CefCommandLineArgs.Add("disable-webrtc", "1");
            settings.CefCommandLineArgs.Add("disable-plugins", "1");
            settings.CefCommandLineArgs.Add("disable-password-generation", "1");
            settings.CefCommandLineArgs.Add("disable-sync", "1");
            settings.CefCommandLineArgs.Add("disable-extensions", "1");
            settings.CefCommandLineArgs.Add("incognito", "1");

            Cef.Initialize(settings);

            ApplicationConfiguration.Initialize();
            Application.Run(new Form1());
        }
    }
}