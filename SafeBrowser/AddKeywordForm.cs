namespace SafeBrowser;

public partial class AddKeywordForm : Form
{
    public string Keyword { get; private set; } = "";

    public AddKeywordForm()
    {
        InitializeComponent();
    }

    private void btnOK_Click(object? sender, EventArgs e)
    {
        Keyword = txtKeyword.Text;
        DialogResult = DialogResult.OK;
    }
}
