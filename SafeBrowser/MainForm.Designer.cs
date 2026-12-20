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
        menuStrip = new MenuStrip();
        menuKeywords = new ToolStripMenuItem();
        menuViewDelete = new ToolStripMenuItem();
        menuAdd = new ToolStripMenuItem();
        toolStrip.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)webView).BeginInit();
        menuStrip.SuspendLayout();
        SuspendLayout();
        toolStrip.GripStyle = ToolStripGripStyle.Hidden;
        toolStrip.ImageScalingSize = new Size(20, 20);
        toolStrip.Items.AddRange(new ToolStripItem[] { btnBack, btnForward, btnHome, txtAddress, btnGo });
        toolStrip.Location = new Point(0, 24);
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
        webView.Location = new Point(0, 51);
        webView.Name = "webView";
        webView.Size = new Size(1000, 599);
        webView.TabIndex = 1;
        webView.ZoomFactor = 1D;
        menuStrip.Items.AddRange(new ToolStripItem[] { menuKeywords });
        menuStrip.Location = new Point(0, 0);
        menuStrip.Name = "menuStrip";
        menuStrip.Size = new Size(1000, 24);
        menuStrip.TabIndex = 2;
        menuStrip.Text = "menuStrip1";
        menuKeywords.DropDownItems.AddRange(new ToolStripItem[] { menuViewDelete, menuAdd });
        menuKeywords.Name = "menuKeywords";
        menuKeywords.Size = new Size(91, 20);
        menuKeywords.Text = "Cuvinte-cheie";
        menuViewDelete.Name = "menuViewDelete";
        menuViewDelete.Size = new Size(190, 22);
        menuViewDelete.Text = "Vizualizare / Ștergere";
        menuViewDelete.Click += menuViewDelete_Click;
        menuAdd.Name = "menuAdd";
        menuAdd.Size = new Size(190, 22);
        menuAdd.Text = "Adăugare";
        menuAdd.Click += menuAdd_Click;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 650);
        Controls.Add(webView);
        Controls.Add(toolStrip);
        Controls.Add(menuStrip);
        MainMenuStrip = menuStrip;
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "SafeBrowser";
        Load += MainForm_Load;
        Resize += MainForm_Resize;
        toolStrip.ResumeLayout(false);
        toolStrip.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)webView).EndInit();
        menuStrip.ResumeLayout(false);
        menuStrip.PerformLayout();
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
    private MenuStrip menuStrip;
    private ToolStripMenuItem menuKeywords;
    private ToolStripMenuItem menuViewDelete;
    private ToolStripMenuItem menuAdd;
}
