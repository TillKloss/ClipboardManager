namespace ClipboardManager
{
    partial class ClipboardValue
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            buttonCopy = new Button();
            labelValue = new Label();
            SuspendLayout();
            // 
            // buttonCopy
            // 
            buttonCopy.Location = new Point(12, 25);
            buttonCopy.Name = "buttonCopy";
            buttonCopy.Size = new Size(150, 46);
            buttonCopy.TabIndex = 1;
            buttonCopy.Text = "Kopieren";
            buttonCopy.UseVisualStyleBackColor = true;
            buttonCopy.Click += buttonCopy_Click;
            // 
            // labelValue
            // 
            labelValue.AutoSize = true;
            labelValue.Location = new Point(12, 94);
            labelValue.Name = "labelValue";
            labelValue.Size = new Size(0, 32);
            labelValue.TabIndex = 2;
            // 
            // ClipboardValue
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1319, 1100);
            Controls.Add(labelValue);
            Controls.Add(buttonCopy);
            Name = "ClipboardValue";
            Text = "ClipboardEntry";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button buttonCopy;
        private Label labelValue;
    }
}