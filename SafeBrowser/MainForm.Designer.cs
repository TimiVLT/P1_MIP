namespace SafeBrowser;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        toolStrip = new ToolStrip();
        btnBack = new ToolStripButton();
        btnForward = new ToolStripButton();
        btnHome = new ToolStripButton();
        txtAddress = new ToolStripTextBox();
        btnGo = new ToolStripButton();
        webView = new Microsoft.Web.WebView2.WinForms.WebView2();
        toolStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
        SuspendLayout();
        toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        toolStrip.ImageScalingSize = new Size(20, 20);
        toolStrip.Items.AddRange(new ToolStripItem[] { btnBack, btnForward, btnHome, txtAddress, btnGo });
        toolStrip.Location = new Point(0, 0);
        toolStrip.Name = "toolStrip";
        toolStrip.Size = new Size(1000, 27);
        toolStrip.TabIndex = 0;
        toolStrip.Text = "toolStrip1";
        btnBack.DisplayStyle = ToolStripItemDisplayStyle.Image;
        btnBack.Enabled = false;
        btnBack.Image = (Image)resources.GetObject("btnBack.Image");
        btnBack.ImageTransparentColor = Color.Magenta;
        btnBack.Name = "btnBack";
        btnBack.Size = new Size(24, 24);
        btnBack.Text = "Back";
        btnBack.Click += btnBack_Click;
        btnForward.DisplayStyle = ToolStripItemDisplayStyle.Image;
        btnForward.Enabled = false;
        btnForward.Image = (Image)resources.GetObject("btnForward.Image");
        btnForward.ImageTransparentColor = Color.Magenta;
        btnForward.Name = "btnForward";
        btnForward.Size = new Size(24, 24);
        btnForward.Text = "Forward";
        btnForward.Click += btnForward_Click;
        btnHome.DisplayStyle = ToolStripItemDisplayStyle.Image;
        btnHome.Image = (Image)resources.GetObject("btnHome.Image");
        btnHome.ImageTransparentColor = Color.Magenta;
        btnHome.Name = "btnHome";
        btnHome.Size = new Size(24, 24);
        btnHome.Text = "Home";
        btnHome.Click += btnHome_Click;
        txtAddress.Font = new Font("Segoe UI", 9F);
        txtAddress.Name = "txtAddress";
        txtAddress.Size = new Size(850, 23);
        txtAddress.KeyDown += txtAddress_KeyDown;
        btnGo.DisplayStyle = ToolStripItemDisplayStyle.Image;
        btnGo.Image = (Image)resources.GetObject("btnGo.Image");
        btnGo.ImageTransparentColor = Color.Magenta;
        btnGo.Name = "btnGo";
        btnGo.Size = new Size(24, 24);
        btnGo.Text = "Go";
        btnGo.Click += btnGo_Click;
        webView.AllowExternalDrop = true;
        webView.CreationProperties = null;
        webView.DefaultBackgroundColor = Color.White;
        webView.Dock = DockStyle.Fill;
        webView.Location = new Point(0, 27);
        webView.Name = "webView";
        webView.Size = new Size(1000, 623);
        webView.TabIndex = 1;
        webView.ZoomFactor = 1D;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 650);
        Controls.Add(webView);
        Controls.Add(toolStrip);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "SafeBrowser";
        Load += MainForm_Load;
        Resize += MainForm_Resize;
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)webView).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private ToolStrip toolStrip;
    private ToolStripButton btnBack;
    private ToolStripButton btnForward;
    private ToolStripButton btnHome;
    private ToolStripTextBox txtAddress;
    private ToolStripButton btnGo;
    private Microsoft.Web.WebView2.WinForms.WebView2 webView;
}
