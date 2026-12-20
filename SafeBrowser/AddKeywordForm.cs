namespace SafeBrowser;

public partial class AddKeywordForm : Form
{
    private List<string> existingKeywords;

    public string Keyword { get; private set; } = "";

    public AddKeywordForm(List<string> existingKeywords)
    {
        InitializeComponent();
        this.existingKeywords = existingKeywords;
    }

    private void btnOK_Click(object? sender, EventArgs e)
    {
        string keyword = txtKeyword.Text.Trim();

        if (keyword == "")
        {
            errorProvider.SetError(txtKeyword, "Cuvântul-cheie nu poate fi gol.");
            return;
        }

        if (keyword.Length > 64)
        {
            errorProvider.SetError(txtKeyword, "Cuvântul-cheie poate avea cel mult 64 de caractere.");
            return;
        }

        foreach (string existing in existingKeywords)
        {
            if (existing.Equals(keyword, StringComparison.OrdinalIgnoreCase))
            {
                errorProvider.SetError(txtKeyword, "Cuvântul-cheie \"" + keyword + "\" există deja.");
                return;
            }
        }

        errorProvider.SetError(txtKeyword, "");
        Keyword = keyword;
        DialogResult = DialogResult.OK;
    }

    private void txtKeyword_TextChanged(object? sender, EventArgs e)
    {
        errorProvider.SetError(txtKeyword, "");
    }
}
