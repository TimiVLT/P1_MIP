using Microsoft.Web.WebView2.Core;

namespace SafeBrowser;

public partial class MainForm : Form
{
    private const string HomeUrl = "https://www.google.com";

    private List<string> keywords = new List<string> { "facebook", "tiktok", "casino", "pariuri" };

    public MainForm()
    {
        InitializeComponent();
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        AdjustAddressWidth();

        await webView.EnsureCoreWebView2Async();
        webView.CoreWebView2.NavigationStarting += CoreWebView2_NavigationStarting;
        webView.CoreWebView2.NavigationCompleted += CoreWebView2_NavigationCompleted;
        webView.CoreWebView2.NewWindowRequested += CoreWebView2_NewWindowRequested;
        webView.CoreWebView2.Navigate(HomeUrl);
    }

    private void CoreWebView2_NavigationStarting(object? sender, CoreWebView2NavigationStartingEventArgs e)
    {
        foreach (string keyword in keywords)
        {
            if (e.Uri.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            {
                e.Cancel = true;

                string message = "Pagina a fost blocată deoarece adresa conține cuvântul-cheie \"" + keyword + "\".";
                BeginInvoke(() => MessageBox.Show(message, "Pagină blocată", MessageBoxButtons.OK, MessageBoxIcon.Warning));
                return;
            }
        }
    }

    private void CoreWebView2_NavigationCompleted(object? sender, CoreWebView2NavigationCompletedEventArgs e)
    {
        btnBack.Enabled = webView.CanGoBack;
        btnForward.Enabled = webView.CanGoForward;
        txtAddress.Text = webView.CoreWebView2.Source;
    }

    private void CoreWebView2_NewWindowRequested(object? sender, CoreWebView2NewWindowRequestedEventArgs e)
    {
        e.Handled = true;
        webView.CoreWebView2.Navigate(e.Uri);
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

    private void menuViewDelete_Click(object? sender, EventArgs e)
    {
        using (KeywordsForm form = new KeywordsForm(keywords))
        {
            form.ShowDialog(this);
        }
    }

    private void menuAdd_Click(object? sender, EventArgs e)
    {
        using (AddKeywordForm form = new AddKeywordForm())
        {
            if (form.ShowDialog(this) == DialogResult.OK)
            {
                keywords.Add(form.Keyword);
            }
        }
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
