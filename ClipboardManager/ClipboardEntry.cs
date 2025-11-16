using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ClipboardManager
{
    public class ClipboardEntry
    {
        private string value;
        private string placeholder;
        private DateTime timestamp;

        public ClipboardEntry(string value, string placeholder, DateTime timestamp)
        {
            this.value = value;
            this.placeholder = placeholder;
            this.timestamp = timestamp;
        }

        public string Value { get => value; set => this.value = value; }
        public string Placeholder { get => placeholder; set => placeholder = value; }
        public DateTime Timestamp { get => timestamp; set => timestamp = value; }

        public override string ToString()
        {
            return $"{placeholder}";
        }
    }
}
