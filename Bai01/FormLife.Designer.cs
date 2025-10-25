namespace Bai01
{
    partial class frmVongDoiCuaForm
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
            pnlThaoTac = new Panel();
            lblThaoTac = new Label();
            btnCloseForm = new Button();
            btnOpenForm = new Button();
            lstThaoTac = new ListBox();
            pnlThaoTac.SuspendLayout();
            SuspendLayout();
            // 
            // pnlThaoTac
            // 
            pnlThaoTac.BackColor = Color.FromArgb(224, 224, 224);
            pnlThaoTac.Controls.Add(lblThaoTac);
            pnlThaoTac.Controls.Add(btnCloseForm);
            pnlThaoTac.Controls.Add(btnOpenForm);
            pnlThaoTac.Location = new Point(522, -1);
            pnlThaoTac.Name = "pnlThaoTac";
            pnlThaoTac.Size = new Size(281, 454);
            pnlThaoTac.TabIndex = 0;
            // 
            // lblThaoTac
            // 
            lblThaoTac.AutoSize = true;
            lblThaoTac.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblThaoTac.Location = new Point(26, 28);
            lblThaoTac.Name = "lblThaoTac";
            lblThaoTac.Size = new Size(101, 31);
            lblThaoTac.TabIndex = 2;
            lblThaoTac.Text = "Thao tác";
            // 
            // btnCloseForm
            // 
            btnCloseForm.Location = new Point(73, 124);
            btnCloseForm.Name = "btnCloseForm";
            btnCloseForm.Size = new Size(130, 29);
            btnCloseForm.TabIndex = 1;
            btnCloseForm.Text = "Close Form";
            btnCloseForm.UseVisualStyleBackColor = true;
            btnCloseForm.Click += btnCloseForm_Click;
            // 
            // btnOpenForm
            // 
            btnOpenForm.Location = new Point(73, 80);
            btnOpenForm.Name = "btnOpenForm";
            btnOpenForm.Size = new Size(130, 29);
            btnOpenForm.TabIndex = 0;
            btnOpenForm.Text = "Mở cửa sổ con";
            btnOpenForm.UseVisualStyleBackColor = true;
            btnOpenForm.Click += btnOpenForm_Click;
            // 
            // lstThaoTac
            // 
            lstThaoTac.FormattingEnabled = true;
            lstThaoTac.Location = new Point(0, -1);
            lstThaoTac.Name = "lstThaoTac";
            lstThaoTac.Size = new Size(525, 464);
            lstThaoTac.TabIndex = 1;
            // 
            // frmVongDoiCuaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lstThaoTac);
            Controls.Add(pnlThaoTac);
            Name = "frmVongDoiCuaForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Vòng đời của Form";
            Activated += frmVongDoiCuaForm_Activated;
            Deactivate += frmVongDoiCuaForm_Deactivate;
            FormClosing += frmVongDoiCuaForm_FormClosing;
            FormClosed += frmVongDoiCuaForm_FormClosed;
            Load += frmVongDoiCuaForm_Load;
            Shown += frmVongDoiCuaForm_Shown;
            pnlThaoTac.ResumeLayout(false);
            pnlThaoTac.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlThaoTac;
        private Label lblThaoTac;
        private Button btnCloseForm;
        private Button btnOpenForm;
        private ListBox lstThaoTac;
    }
}
