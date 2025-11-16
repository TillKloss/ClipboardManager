using System.Windows.Forms;

namespace ClipboardManager
{
    public partial class ClipboardManager : Form
    {
        ClipboardController clipboardController = new ClipboardController();
        private bool _isUpdatingList = false;

        public ClipboardManager()
        {
            InitializeComponent();
            clipboardController.OnEntriesChanged += UpdateList;
        }

        private void UpdateList(List<ClipboardEntry> entries)
        {
            _isUpdatingList = true;

            listBoxClips.DataSource = null;
            listBoxClips.DataSource = entries;

            _isUpdatingList = false;
        }
        
        private void listBoxClips_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isUpdatingList)
                return;

            if (listBoxClips.SelectedItem is ClipboardEntry entry)
            {
                listBoxClips.ClearSelected();
                ClipboardValue newForm = new ClipboardValue(entry);
                newForm.Show();
            }
        }
    }
}
