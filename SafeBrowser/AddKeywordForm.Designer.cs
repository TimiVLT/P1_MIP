namespace SafeBrowser;

partial class AddKeywordForm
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
        components = new System.ComponentModel.Container();
        lblKeyword = new Label();
        txtKeyword = new TextBox();
        btnOK = new Button();
        btnCancel = new Button();
        errorProvider = new ErrorProvider(components);
        ((System.ComponentModel.ISupportInitialize)errorProvider).BeginInit();
        SuspendLayout();
        lblKeyword.AutoSize = true;
        lblKeyword.Location = new Point(12, 15);
        lblKeyword.Name = "lblKeyword";
        lblKeyword.Size = new Size(78, 15);
        lblKeyword.TabIndex = 0;
        lblKeyword.Text = "Cuvânt-cheie:";
        txtKeyword.Location = new Point(12, 36);
        txtKeyword.Name = "txtKeyword";
        txtKeyword.Size = new Size(280, 23);
        txtKeyword.TabIndex = 1;
        txtKeyword.TextChanged += txtKeyword_TextChanged;
        btnOK.Location = new Point(136, 76);
        btnOK.Name = "btnOK";
        btnOK.Size = new Size(75, 25);
        btnOK.TabIndex = 2;
        btnOK.Text = "OK";
        btnOK.UseVisualStyleBackColor = true;
        btnOK.Click += btnOK_Click;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.Location = new Point(217, 76);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(75, 25);
        btnCancel.TabIndex = 3;
        btnCancel.Text = "Cancel";
        btnCancel.UseVisualStyleBackColor = true;
        errorProvider.ContainerControl = this;
        AcceptButton = btnOK;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = btnCancel;
        ClientSize = new Size(324, 113);
        Controls.Add(btnCancel);
        Controls.Add(btnOK);
        Controls.Add(txtKeyword);
        Controls.Add(lblKeyword);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "AddKeywordForm";
        ShowInTaskbar = false;
        StartPosition = FormStartPosition.CenterParent;
        Text = "Adăugare cuvânt-cheie";
        ((System.ComponentModel.ISupportInitialize)errorProvider).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblKeyword;
    private TextBox txtKeyword;
    private Button btnOK;
    private Button btnCancel;
    private ErrorProvider errorProvider;
}
