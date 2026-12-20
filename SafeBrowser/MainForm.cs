using Microsoft.Web.WebView2.Core;

namespace SafeBrowser;

public partial class MainForm : Form
{
    private const string HomeUrl = "https://www.google.com";

    public MainForm()
    {
        InitializeComponent();
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        AdjustAddressWidth();

        await webView.EnsureCoreWebView2Async();
        webView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
        webView.CoreWebView2.Navigate(HomeUrl);
    }

    private void CoreWebView2_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
    {
        btnBack.Enabled = webView.CanGoBack;
        btnForward.Enabled = webView.CanGoForward;
        txtAddress.Text = webView.CoreWebView2.Source;
    }

    private void NavigateToAddress()
    {
        string address = txtAddress.Text.Trim();

        if (!address.Contains("://"))
        {
            address = "https://" + address;
        }

        webView.CoreWebView2?.Navigate(address);
    }

    private void btnGo_Click(object? sender, EventArgs e)
    {
        NavigateToAddress();
    }

    private void txtAddress_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            NavigateToAddress();
        }
    }

    private void btnBack_Click(object? sender, EventArgs e)
    {
        if (webView.CanGoBack)
        {
            webView.GoBack();
        }
    }

    private void btnForward_Click(object? sender, EventArgs e)
    {
        if (webView.CanGoForward)
        {
            webView.GoForward();
        }
    }

    private void btnHome_Click(object? sender, EventArgs e)
    {
        webView.CoreWebView2?.Navigate(HomeUrl);
    }

    private void MainForm_Resize(object? sender, EventArgs e)
    {
        AdjustAddressWidth();
    }

    private void AdjustAddressWidth()
    {
        int width = toolStrip.Width - btnBack.Width - btnForward.Width - btnHome.Width - btnGo.Width - 20;

        if (width > 100)
        {
            txtAddress.Width = width;
        }
    }
}
