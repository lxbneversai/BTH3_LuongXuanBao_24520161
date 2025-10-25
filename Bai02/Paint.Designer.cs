namespace Bai02
{
    partial class frmPaintEvent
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
            btnVeLai = new Button();
            SuspendLayout();
            // 
            // btnVeLai
            // 
            btnVeLai.Location = new Point(350, 369);
            btnVeLai.Name = "btnVeLai";
            btnVeLai.Size = new Size(105, 52);
            btnVeLai.TabIndex = 0;
            btnVeLai.Text = "Vẽ lại";
            btnVeLai.UseVisualStyleBackColor = true;
            btnVeLai.Click += btnVeLai_Click;
            // 
            // frmPaintEvent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnVeLai);
            Name = "frmPaintEvent";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Paint Event";
            Paint += frmPaintEvent_Paint;
            ResumeLayout(false);
        }

        #endregion

        private Button btnVeLai;
    }
}
