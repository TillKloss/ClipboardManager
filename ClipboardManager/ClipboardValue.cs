using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClipboardManager
{
    public partial class ClipboardValue : Form
    {
        public ClipboardValue(ClipboardEntry entry)
        {
            InitializeComponent();
            labelValue.Text = entry.Value;
        }

        public void buttonCopy_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(labelValue.Text);
            this.Close();
        }
    }
}
