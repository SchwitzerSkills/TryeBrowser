using CefSharp;
using CefSharp.Handler;
using CefSharp.WinForms;
using System.Runtime.ConstrainedExecution;

namespace TryeBrowser
{
    public partial class Form1 : Form
    {
        private ChromiumWebBrowser browser;
        private TextBox addressBar;
        private Button backBtn;
        private Button forwardBtn;
        private Button goBtn;

        public Form1()
        {
            Width = 1200;
            Height = 800;
            Text = "Trye";

            InitializeUI();
            InitializeBrowser();
        }

        private void InitializeUI()
        {
            backBtn = new Button { Text = "<", Left = 5, Top = 5, Width = 40 };
            forwardBtn = new Button { Text = ">", Left = 50, Top = 5, Width = 40 };
            addressBar = new TextBox { Left = 95, Top = 7, Width = 900 };
            goBtn = new Button { Text = "Go", Left = 1000, Top = 5, Width = 50 };

            Controls.Add(backBtn);
            Controls.Add(forwardBtn);
            Controls.Add(addressBar);
            Controls.Add(goBtn);

            backBtn.Click += (s, e) => { if (browser.CanGoBack) browser.Back(); };
            forwardBtn.Click += (s, e) => { if (browser.CanGoForward) browser.Forward(); };
            goBtn.Click += (s, e) => Navigate();
            addressBar.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                    Navigate();
            };
        }

        private void InitializeBrowser()
        {
            browser = new ChromiumWebBrowser("https://duckduckgo.com");
            browser.Top = 40;
            browser.Left = 0;
            browser.Width = ClientSize.Width;
            browser.Height = ClientSize.Height - 40;
            browser.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            browser.MenuHandler = new NoContextMenuHandler();
            browser.RequestHandler = new PrivacyRequestHandler();

            browser.AddressChanged += (s, e) =>
            {
                Invoke(new Action(() =>
                {
                    addressBar.Text = e.Address;
                }));
            };

            Controls.Add(browser);
        }

        private void Navigate()
        {
            string url = addressBar.Text;

            if (!url.StartsWith("http"))
                url = "https://" + url;

            browser.Load(url);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Cef.GetGlobalCookieManager().DeleteCookies("", "");
            browser.Dispose();
            Cef.Shutdown();
            base.OnFormClosing(e);
        }
    }

    public class NoContextMenuHandler : IContextMenuHandler
    {
        public void OnBeforeContextMenu(IWebBrowser browserControl, IBrowser browser, IFrame frame, IContextMenuParams parameters, IMenuModel model)
        {
            model.Clear();
        }

        public bool OnContextMenuCommand(IWebBrowser browserControl, IBrowser browser, IFrame frame, IContextMenuParams parameters, CefMenuCommand commandId, CefEventFlags eventFlags) => false;
        public void OnContextMenuDismissed(IWebBrowser browserControl, IBrowser browser, IFrame frame) { }
        public bool RunContextMenu(IWebBrowser browserControl, IBrowser browser, IFrame frame, IContextMenuParams parameters, IMenuModel model, IRunContextMenuCallback callback) => false;
    }

    public class PrivacyRequestHandler : RequestHandler
    {
        protected override IResourceRequestHandler GetResourceRequestHandler(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request, bool isNavigation, bool isDownload, string requestInitiator, ref bool disableDefaultHandling)
        {
            if (request.Url.Contains("doubleclick") ||
                request.Url.Contains("google-analytics") ||
                request.Url.Contains("facebook.com/tr"))
            {
                return new BlockResourceHandler();
            }

            return base.GetResourceRequestHandler(chromiumWebBrowser, browser, frame, request, isNavigation, isDownload, requestInitiator, ref disableDefaultHandling);
        }
    }

    public class BlockResourceHandler : ResourceRequestHandler
    {
        protected override CefReturnValue OnBeforeResourceLoad(IWebBrowser chromiumWebBrowser, IBrowser browser, IFrame frame, IRequest request, IRequestCallback callback)
        {
            return CefReturnValue.Cancel;
        }
    }
}
