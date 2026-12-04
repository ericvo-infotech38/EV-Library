namespace EV.Demo.WinForms
{
    partial class Form1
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
            printPreviewControl1 = new PrintPreviewControl();
            SuspendLayout();
            // 
            // printPreviewControl1
            // 
            printPreviewControl1.Location = new Point(261, 139);
            printPreviewControl1.Name = "printPreviewControl1";
            printPreviewControl1.Size = new Size(8, 8);
            printPreviewControl1.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BorderRadius = 16;
            ClientSize = new Size(800, 510);
            Controls.Add(printPreviewControl1);
            FormBorderStyle = FormBorderStyle.None;
            HeaderHeight = 36;
            Name = "Form1";
            Text = "Phan mem Test";
            TitleAlignment = EV.Controls.Enums.EVTitleAlignment.Center;
            ResumeLayout(false);
        }

        #endregion

        private PrintPreviewControl printPreviewControl1;
    }
}