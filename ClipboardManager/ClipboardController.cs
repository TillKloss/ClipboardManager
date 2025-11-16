using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ClipboardManager
{
    internal class ClipboardController
    {
        private List<ClipboardEntry> clipboardEntries = new List<ClipboardEntry>();
        private System.Windows.Forms.Timer timer;
        private string lastClipboardText = string.Empty;
        public event Action<List<ClipboardEntry>> OnEntriesChanged;


        public ClipboardController()
        {
            timer = new System.Windows.Forms.Timer();
            timer.Interval = 1000;
            timer.Tick += Timer_Tick;
            timer.Start();
        }

        public void addClipboardEntry(ClipboardEntry newEntry)
        {
            if (ClipboardEntriesCount >= 5)
            {
                ClipboardEntries.RemoveAt(0);
            }
            ClipboardEntries.Add(newEntry);
            OnEntriesChanged?.Invoke(clipboardEntries);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            string newText = CheckClipboardForNewText();

            if (newText != null)
            {
                addClipboardEntry(new ClipboardEntry(newText, newText.Substring(0, Math.Min(10, newText.Length)), DateTime.Now));
            }
        }

        public string CheckClipboardForNewText()
        {
            if (Clipboard.ContainsText())
            {
                string currentText = Clipboard.GetText();

                if (!string.IsNullOrWhiteSpace(currentText) && currentText != lastClipboardText)
                {
                    lastClipboardText = currentText;
                    return currentText;
                }
            }

            return null;
        }

        public List<ClipboardEntry> ClipboardEntries { get => clipboardEntries; set => clipboardEntries = value; }
        public int ClipboardEntriesCount { get => clipboardEntries.Count; }
    }
}
