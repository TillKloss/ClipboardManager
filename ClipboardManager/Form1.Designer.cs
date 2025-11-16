namespace ClipboardManager
{
    partial class ClipboardManager
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBoxClips = new ListBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // listBoxClips
            // 
            listBoxClips.FormattingEnabled = true;
            listBoxClips.Location = new Point(24, 54);
            listBoxClips.Name = "listBoxClips";
            listBoxClips.Size = new Size(240, 260);
            listBoxClips.TabIndex = 0;
            listBoxClips.SelectedIndexChanged += listBoxClips_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(24, 9);
            label1.Name = "label1";
            label1.Size = new Size(196, 32);
            label1.TabIndex = 2;
            label1.Text = "Zwischenablage";
            // 
            // ClipboardManager
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(288, 340);
            Controls.Add(label1);
            Controls.Add(listBoxClips);
            Name = "ClipboardManager";
            Text = "ClipboardManager";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBoxClips;
        private Label label1;
    }
}
