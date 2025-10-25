namespace Bai05
{
    partial class frmTinh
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
            lblNumber1 = new Label();
            lblNumber2 = new Label();
            txtNumber1 = new TextBox();
            txtNumber2 = new TextBox();
            btnCong = new Button();
            btnTru = new Button();
            btnNhan = new Button();
            btnChia = new Button();
            lblAnswer = new Label();
            txtAnswer = new TextBox();
            SuspendLayout();
            // 
            // lblNumber1
            // 
            lblNumber1.AutoSize = true;
            lblNumber1.Font = new Font("Segoe UI", 13.8F);
            lblNumber1.Location = new Point(54, 81);
            lblNumber1.Name = "lblNumber1";
            lblNumber1.Size = new Size(116, 31);
            lblNumber1.TabIndex = 0;
            lblNumber1.Text = "Number 1";
            // 
            // lblNumber2
            // 
            lblNumber2.AutoSize = true;
            lblNumber2.Font = new Font("Segoe UI", 13.8F);
            lblNumber2.Location = new Point(54, 128);
            lblNumber2.Name = "lblNumber2";
            lblNumber2.Size = new Size(116, 31);
            lblNumber2.TabIndex = 1;
            lblNumber2.Text = "Number 2";
            // 
            // txtNumber1
            // 
            txtNumber1.Font = new Font("Segoe UI", 12F);
            txtNumber1.Location = new Point(191, 81);
            txtNumber1.Multiline = true;
            txtNumber1.Name = "txtNumber1";
            txtNumber1.Size = new Size(233, 34);
            txtNumber1.TabIndex = 2;
            // 
            // txtNumber2
            // 
            txtNumber2.Font = new Font("Segoe UI", 12F);
            txtNumber2.Location = new Point(191, 128);
            txtNumber2.Multiline = true;
            txtNumber2.Name = "txtNumber2";
            txtNumber2.Size = new Size(233, 34);
            txtNumber2.TabIndex = 2;
            // 
            // btnCong
            // 
            btnCong.BackColor = Color.Silver;
            btnCong.Font = new Font("Segoe UI", 18F);
            btnCong.Location = new Point(33, 203);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(89, 82);
            btnCong.TabIndex = 3;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = false;
            btnCong.Click += btnCong_Click;
            // 
            // btnTru
            // 
            btnTru.BackColor = Color.Silver;
            btnTru.Font = new Font("Segoe UI", 18F);
            btnTru.Location = new Point(159, 203);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(89, 82);
            btnTru.TabIndex = 3;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = false;
            btnTru.Click += btnTru_Click;
            // 
            // btnNhan
            // 
            btnNhan.BackColor = Color.Silver;
            btnNhan.Font = new Font("Segoe UI", 18F);
            btnNhan.Location = new Point(280, 203);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(89, 82);
            btnNhan.TabIndex = 3;
            btnNhan.Text = "X";
            btnNhan.UseVisualStyleBackColor = false;
            btnNhan.Click += btnNhan_Click;
            // 
            // btnChia
            // 
            btnChia.BackColor = Color.Silver;
            btnChia.Font = new Font("Segoe UI", 18F);
            btnChia.Location = new Point(393, 203);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(89, 82);
            btnChia.TabIndex = 3;
            btnChia.Text = "/";
            btnChia.UseVisualStyleBackColor = false;
            btnChia.Click += btnChia_Click;
            // 
            // lblAnswer
            // 
            lblAnswer.AutoSize = true;
            lblAnswer.Font = new Font("Segoe UI", 13.8F);
            lblAnswer.Location = new Point(54, 355);
            lblAnswer.Name = "lblAnswer";
            lblAnswer.Size = new Size(89, 31);
            lblAnswer.TabIndex = 1;
            lblAnswer.Text = "Answer";
            // 
            // txtAnswer
            // 
            txtAnswer.Font = new Font("Segoe UI", 12F);
            txtAnswer.Location = new Point(191, 355);
            txtAnswer.Multiline = true;
            txtAnswer.Name = "txtAnswer";
            txtAnswer.Size = new Size(233, 34);
            txtAnswer.TabIndex = 2;
            // 
            // frmTinh
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(504, 450);
            Controls.Add(btnChia);
            Controls.Add(btnNhan);
            Controls.Add(btnTru);
            Controls.Add(btnCong);
            Controls.Add(txtAnswer);
            Controls.Add(txtNumber2);
            Controls.Add(txtNumber1);
            Controls.Add(lblAnswer);
            Controls.Add(lblNumber2);
            Controls.Add(lblNumber1);
            Name = "frmTinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cộng, trừ, nhân, chia";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblNumber1;
        private Label lblNumber2;
        private TextBox txtNumber1;
        private TextBox txtNumber2;
        private Button btnCong;
        private Button btnTru;
        private Button btnNhan;
        private Button btnChia;
        private Label lblAnswer;
        private TextBox txtAnswer;
    }
}
