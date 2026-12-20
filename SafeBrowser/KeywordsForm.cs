namespace SafeBrowser;

public partial class KeywordsForm : Form
{
    private List<string> keywords;

    public KeywordsForm(List<string> keywords)
    {
        InitializeComponent();
        this.keywords = keywords;
        RefreshList();
    }

    private void RefreshList()
    {
        lstKeywords.Items.Clear();

        foreach (string keyword in keywords)
        {
            lstKeywords.Items.Add(keyword);
        }
    }

    private void btnDelete_Click(object? sender, EventArgs e)
    {
        if (lstKeywords.SelectedItem == null)
        {
            MessageBox.Show("Selectați un cuvânt-cheie din listă.", "Ștergere", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string keyword = (string)lstKeywords.SelectedItem;
        DialogResult answer = MessageBox.Show("Sigur doriți să ștergeți cuvântul-cheie \"" + keyword + "\"?", "Confirmare ștergere", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (answer == DialogResult.Yes)
        {
            keywords.Remove(keyword);
            RefreshList();
        }
    }
}
