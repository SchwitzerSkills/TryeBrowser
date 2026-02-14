using CefSharp.WinForms;
using CefSharp;
using System.Runtime.ConstrainedExecution;

namespace TryeBrowser
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            Cef.Initialize(new CefSettings());

            var browser = new ChromiumWebBrowser("https://google.com");
            browser.Dock = DockStyle.Fill;
            this.Controls.Add(browser);

        }
    }
}
