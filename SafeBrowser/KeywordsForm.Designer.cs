namespace SafeBrowser;

partial class KeywordsForm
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
        lstKeywords = new ListBox();
        btnDelete = new Button();
        btnClose = new Button();
        SuspendLayout();
        lstKeywords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lstKeywords.FormattingEnabled = true;
        lstKeywords.ItemHeight = 15;
        lstKeywords.Location = new Point(12, 12);
        lstKeywords.Name = "lstKeywords";
        lstKeywords.Size = new Size(310, 229);
        lstKeywords.TabIndex = 0;
        btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnDelete.Location = new Point(166, 252);
        btnDelete.Name = "btnDelete";
        btnDelete.Size = new Size(75, 25);
        btnDelete.TabIndex = 1;
        btnDelete.Text = "Șterge";
        btnDelete.UseVisualStyleBackColor = true;
        btnDelete.Click += btnDelete_Click;
        btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.Location = new Point(247, 252);
        btnClose.Name = "btnClose";
        btnClose.Size = new Size(75, 25);
        btnClose.TabIndex = 2;
        btnClose.Text = "Închide";
        btnClose.UseVisualStyleBackColor = true;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnClose;
        ClientSize = new Size(334, 289);
        Controls.Add(btnClose);
        Controls.Add(btnDelete);
        Controls.Add(lstKeywords);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "KeywordsForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Cuvinte-cheie";
        ResumeLayout(false);
    }

    #endregion

    private ListBox lstKeywords;
    private Button btnDelete;
    private Button btnClose;
}
