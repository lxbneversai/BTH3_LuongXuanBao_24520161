namespace Bai06
{
    partial class frmCalculator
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
            txtResult = new TextBox();
            menuStrip1 = new MenuStrip();
            editToolStripMenuItem = new ToolStripMenuItem();
            viewToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            flowLayoutPanel1 = new FlowLayoutPanel();
            btnC = new Button();
            btnCE = new Button();
            btnBackspace = new Button();
            btnSqrt = new Button();
            btnChia = new Button();
            btn9 = new Button();
            btn8 = new Button();
            btn7 = new Button();
            btnPhanTram = new Button();
            btnNhan = new Button();
            btn6 = new Button();
            btn5 = new Button();
            btn4 = new Button();
            btnNghichDao = new Button();
            btnTru = new Button();
            btn3 = new Button();
            btn2 = new Button();
            btn1 = new Button();
            btnBang = new Button();
            btnCong = new Button();
            btnCham = new Button();
            btnChuyen = new Button();
            btn0 = new Button();
            btnMC = new Button();
            btnMR = new Button();
            btnMS = new Button();
            btnMCong = new Button();
            panel1 = new Panel();
            menuStrip1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // txtResult
            // 
            txtResult.Font = new Font("Segoe UI", 13.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtResult.Location = new Point(12, 44);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.ReadOnly = true;
            txtResult.RightToLeft = RightToLeft.No;
            txtResult.Size = new Size(396, 34);
            txtResult.TabIndex = 0;
            txtResult.Text = "0.";
            txtResult.TextAlign = HorizontalAlignment.Right;
            txtResult.TextChanged += txtResult_TextChanged;
            // 
            // menuStrip1
            // 
            menuStrip1.BackColor = Color.PaleGoldenrod;
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { editToolStripMenuItem, viewToolStripMenuItem, helpToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(423, 28);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // editToolStripMenuItem
            // 
            editToolStripMenuItem.Name = "editToolStripMenuItem";
            editToolStripMenuItem.Size = new Size(49, 24);
            editToolStripMenuItem.Text = "Edit";
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(55, 24);
            viewToolStripMenuItem.Text = "View";
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            helpToolStripMenuItem.Size = new Size(55, 24);
            helpToolStripMenuItem.Text = "Help";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(btnC);
            flowLayoutPanel1.Controls.Add(btnCE);
            flowLayoutPanel1.Controls.Add(btnBackspace);
            flowLayoutPanel1.Controls.Add(btnSqrt);
            flowLayoutPanel1.Controls.Add(btnChia);
            flowLayoutPanel1.Controls.Add(btn9);
            flowLayoutPanel1.Controls.Add(btn8);
            flowLayoutPanel1.Controls.Add(btn7);
            flowLayoutPanel1.Controls.Add(btnPhanTram);
            flowLayoutPanel1.Controls.Add(btnNhan);
            flowLayoutPanel1.Controls.Add(btn6);
            flowLayoutPanel1.Controls.Add(btn5);
            flowLayoutPanel1.Controls.Add(btn4);
            flowLayoutPanel1.Controls.Add(btnNghichDao);
            flowLayoutPanel1.Controls.Add(btnTru);
            flowLayoutPanel1.Controls.Add(btn3);
            flowLayoutPanel1.Controls.Add(btn2);
            flowLayoutPanel1.Controls.Add(btn1);
            flowLayoutPanel1.Controls.Add(btnBang);
            flowLayoutPanel1.Controls.Add(btnCong);
            flowLayoutPanel1.Controls.Add(btnCham);
            flowLayoutPanel1.Controls.Add(btnChuyen);
            flowLayoutPanel1.Controls.Add(btn0);
            flowLayoutPanel1.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutPanel1.Location = new Point(87, 99);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(324, 273);
            flowLayoutPanel1.TabIndex = 2;
            // 
            // btnC
            // 
            btnC.Font = new Font("Segoe UI", 10.2F);
            btnC.ForeColor = Color.Red;
            btnC.Location = new Point(217, 3);
            btnC.Name = "btnC";
            btnC.Size = new Size(104, 51);
            btnC.TabIndex = 0;
            btnC.Text = "C";
            btnC.UseVisualStyleBackColor = true;
            btnC.Click += btnC_Click;
            // 
            // btnCE
            // 
            btnCE.Font = new Font("Segoe UI", 10.2F);
            btnCE.ForeColor = Color.Red;
            btnCE.Location = new Point(111, 3);
            btnCE.Name = "btnCE";
            btnCE.Size = new Size(100, 51);
            btnCE.TabIndex = 1;
            btnCE.Text = "CE";
            btnCE.UseVisualStyleBackColor = true;
            btnCE.Click += btnCE_Click;
            // 
            // btnBackspace
            // 
            btnBackspace.Font = new Font("Segoe UI", 10.2F);
            btnBackspace.ForeColor = Color.Red;
            btnBackspace.Location = new Point(7, 3);
            btnBackspace.Name = "btnBackspace";
            btnBackspace.Size = new Size(98, 51);
            btnBackspace.TabIndex = 2;
            btnBackspace.Text = "Backspace";
            btnBackspace.UseVisualStyleBackColor = true;
            btnBackspace.Click += btnBackspace_Click;
            // 
            // btnSqrt
            // 
            btnSqrt.Font = new Font("Segoe UI", 10.2F);
            btnSqrt.ForeColor = Color.FromArgb(0, 0, 192);
            btnSqrt.Location = new Point(263, 60);
            btnSqrt.Name = "btnSqrt";
            btnSqrt.Size = new Size(58, 46);
            btnSqrt.TabIndex = 4;
            btnSqrt.Text = "sqrt";
            btnSqrt.UseVisualStyleBackColor = true;
            btnSqrt.Click += btnSqrt_Click;
            // 
            // btnChia
            // 
            btnChia.Font = new Font("Segoe UI", 10.2F);
            btnChia.ForeColor = Color.Red;
            btnChia.Location = new Point(199, 60);
            btnChia.Name = "btnChia";
            btnChia.Size = new Size(58, 46);
            btnChia.TabIndex = 4;
            btnChia.Text = "/";
            btnChia.UseVisualStyleBackColor = true;
            btnChia.Click += btnChia_Click;
            // 
            // btn9
            // 
            btn9.Font = new Font("Segoe UI", 10.2F);
            btn9.ForeColor = Color.FromArgb(0, 0, 192);
            btn9.Location = new Point(135, 60);
            btn9.Name = "btn9";
            btn9.Size = new Size(58, 46);
            btn9.TabIndex = 4;
            btn9.Text = "9";
            btn9.UseVisualStyleBackColor = true;
            btn9.Click += btn9_Click;
            // 
            // btn8
            // 
            btn8.Font = new Font("Segoe UI", 10.2F);
            btn8.ForeColor = Color.FromArgb(0, 0, 192);
            btn8.Location = new Point(71, 60);
            btn8.Name = "btn8";
            btn8.Size = new Size(58, 46);
            btn8.TabIndex = 4;
            btn8.Text = "8";
            btn8.UseVisualStyleBackColor = true;
            btn8.Click += btn8_Click;
            // 
            // btn7
            // 
            btn7.Font = new Font("Segoe UI", 10.2F);
            btn7.ForeColor = Color.FromArgb(0, 0, 192);
            btn7.Location = new Point(7, 60);
            btn7.Name = "btn7";
            btn7.Size = new Size(58, 46);
            btn7.TabIndex = 4;
            btn7.Text = "7";
            btn7.UseVisualStyleBackColor = true;
            btn7.Click += btn7_Click;
            // 
            // btnPhanTram
            // 
            btnPhanTram.Font = new Font("Segoe UI", 10.2F);
            btnPhanTram.ForeColor = Color.FromArgb(0, 0, 192);
            btnPhanTram.Location = new Point(263, 112);
            btnPhanTram.Name = "btnPhanTram";
            btnPhanTram.Size = new Size(58, 46);
            btnPhanTram.TabIndex = 4;
            btnPhanTram.Text = "%";
            btnPhanTram.UseVisualStyleBackColor = true;
            btnPhanTram.Click += btnPhanTram_Click;
            // 
            // btnNhan
            // 
            btnNhan.Font = new Font("Segoe UI", 10.2F);
            btnNhan.ForeColor = Color.Red;
            btnNhan.Location = new Point(199, 112);
            btnNhan.Name = "btnNhan";
            btnNhan.Size = new Size(58, 46);
            btnNhan.TabIndex = 4;
            btnNhan.Text = "*";
            btnNhan.UseVisualStyleBackColor = true;
            btnNhan.Click += btnNhan_Click;
            // 
            // btn6
            // 
            btn6.Font = new Font("Segoe UI", 10.2F);
            btn6.ForeColor = Color.FromArgb(0, 0, 192);
            btn6.Location = new Point(135, 112);
            btn6.Name = "btn6";
            btn6.Size = new Size(58, 46);
            btn6.TabIndex = 4;
            btn6.Text = "6";
            btn6.UseVisualStyleBackColor = true;
            btn6.Click += btn6_Click;
            // 
            // btn5
            // 
            btn5.Font = new Font("Segoe UI", 10.2F);
            btn5.ForeColor = Color.FromArgb(0, 0, 192);
            btn5.Location = new Point(71, 112);
            btn5.Name = "btn5";
            btn5.Size = new Size(58, 46);
            btn5.TabIndex = 4;
            btn5.Text = "5";
            btn5.UseVisualStyleBackColor = true;
            btn5.Click += btn5_Click;
            // 
            // btn4
            // 
            btn4.Font = new Font("Segoe UI", 10.2F);
            btn4.ForeColor = Color.FromArgb(0, 0, 192);
            btn4.Location = new Point(7, 112);
            btn4.Name = "btn4";
            btn4.Size = new Size(58, 46);
            btn4.TabIndex = 4;
            btn4.Text = "4";
            btn4.UseVisualStyleBackColor = true;
            btn4.Click += btn4_Click;
            // 
            // btnNghichDao
            // 
            btnNghichDao.Font = new Font("Segoe UI", 10.2F);
            btnNghichDao.ForeColor = Color.FromArgb(0, 0, 192);
            btnNghichDao.Location = new Point(263, 164);
            btnNghichDao.Name = "btnNghichDao";
            btnNghichDao.Size = new Size(58, 46);
            btnNghichDao.TabIndex = 4;
            btnNghichDao.Text = "1/x";
            btnNghichDao.UseVisualStyleBackColor = true;
            btnNghichDao.Click += btnNghichDao_Click;
            // 
            // btnTru
            // 
            btnTru.Font = new Font("Segoe UI", 10.2F);
            btnTru.ForeColor = Color.Red;
            btnTru.Location = new Point(199, 164);
            btnTru.Name = "btnTru";
            btnTru.Size = new Size(58, 46);
            btnTru.TabIndex = 4;
            btnTru.Text = "-";
            btnTru.UseVisualStyleBackColor = true;
            btnTru.Click += btnTru_Click;
            // 
            // btn3
            // 
            btn3.Font = new Font("Segoe UI", 10.2F);
            btn3.ForeColor = Color.FromArgb(0, 0, 192);
            btn3.Location = new Point(135, 164);
            btn3.Name = "btn3";
            btn3.Size = new Size(58, 46);
            btn3.TabIndex = 4;
            btn3.Text = "3";
            btn3.UseVisualStyleBackColor = true;
            btn3.Click += btn3_Click;
            // 
            // btn2
            // 
            btn2.Font = new Font("Segoe UI", 10.2F);
            btn2.ForeColor = Color.FromArgb(0, 0, 192);
            btn2.Location = new Point(71, 164);
            btn2.Name = "btn2";
            btn2.Size = new Size(58, 46);
            btn2.TabIndex = 4;
            btn2.Text = "2";
            btn2.UseVisualStyleBackColor = true;
            btn2.Click += btn2_Click;
            // 
            // btn1
            // 
            btn1.Font = new Font("Segoe UI", 10.2F);
            btn1.ForeColor = Color.FromArgb(0, 0, 192);
            btn1.Location = new Point(7, 164);
            btn1.Name = "btn1";
            btn1.Size = new Size(58, 46);
            btn1.TabIndex = 4;
            btn1.Text = "1";
            btn1.UseVisualStyleBackColor = true;
            btn1.Click += btn1_Click;
            // 
            // btnBang
            // 
            btnBang.Font = new Font("Segoe UI", 10.2F);
            btnBang.ForeColor = Color.Red;
            btnBang.Location = new Point(263, 216);
            btnBang.Name = "btnBang";
            btnBang.Size = new Size(58, 46);
            btnBang.TabIndex = 4;
            btnBang.Text = "=";
            btnBang.UseVisualStyleBackColor = true;
            btnBang.Click += btnBang_Click;
            // 
            // btnCong
            // 
            btnCong.Font = new Font("Segoe UI", 10.2F);
            btnCong.ForeColor = Color.Red;
            btnCong.Location = new Point(199, 216);
            btnCong.Name = "btnCong";
            btnCong.Size = new Size(58, 46);
            btnCong.TabIndex = 4;
            btnCong.Text = "+";
            btnCong.UseVisualStyleBackColor = true;
            btnCong.Click += btnCong_Click;
            // 
            // btnCham
            // 
            btnCham.Font = new Font("Segoe UI", 10.2F);
            btnCham.ForeColor = Color.FromArgb(0, 0, 192);
            btnCham.Location = new Point(135, 216);
            btnCham.Name = "btnCham";
            btnCham.Size = new Size(58, 46);
            btnCham.TabIndex = 4;
            btnCham.Text = ".";
            btnCham.UseVisualStyleBackColor = true;
            btnCham.Click += btnCham_Click;
            // 
            // btnChuyen
            // 
            btnChuyen.Font = new Font("Segoe UI", 10.2F);
            btnChuyen.ForeColor = Color.FromArgb(0, 0, 192);
            btnChuyen.Location = new Point(71, 216);
            btnChuyen.Name = "btnChuyen";
            btnChuyen.Size = new Size(58, 46);
            btnChuyen.TabIndex = 4;
            btnChuyen.Text = "+/-";
            btnChuyen.UseVisualStyleBackColor = true;
            btnChuyen.Click += btnChuyen_Click;
            // 
            // btn0
            // 
            btn0.Font = new Font("Segoe UI", 10.2F);
            btn0.ForeColor = Color.FromArgb(0, 0, 192);
            btn0.Location = new Point(7, 216);
            btn0.Name = "btn0";
            btn0.Size = new Size(58, 46);
            btn0.TabIndex = 4;
            btn0.Text = "0";
            btn0.UseVisualStyleBackColor = true;
            btn0.Click += btn0_Click;
            // 
            // btnMC
            // 
            btnMC.Font = new Font("Segoe UI", 10.2F);
            btnMC.ForeColor = Color.Red;
            btnMC.Location = new Point(12, 156);
            btnMC.Name = "btnMC";
            btnMC.Size = new Size(58, 46);
            btnMC.TabIndex = 4;
            btnMC.Text = "MC";
            btnMC.UseVisualStyleBackColor = true;
            btnMC.Click += btnMC_Click;
            // 
            // btnMR
            // 
            btnMR.Font = new Font("Segoe UI", 10.2F);
            btnMR.ForeColor = Color.Red;
            btnMR.Location = new Point(12, 208);
            btnMR.Name = "btnMR";
            btnMR.Size = new Size(58, 46);
            btnMR.TabIndex = 4;
            btnMR.Text = "MR";
            btnMR.UseVisualStyleBackColor = true;
            btnMR.Click += btnMR_Click;
            // 
            // btnMS
            // 
            btnMS.Font = new Font("Segoe UI", 10.2F);
            btnMS.ForeColor = Color.Red;
            btnMS.Location = new Point(12, 260);
            btnMS.Name = "btnMS";
            btnMS.Size = new Size(58, 46);
            btnMS.TabIndex = 4;
            btnMS.Text = "MS";
            btnMS.UseVisualStyleBackColor = true;
            btnMS.Click += btnMS_Click;
            // 
            // btnMCong
            // 
            btnMCong.Font = new Font("Segoe UI", 10.2F);
            btnMCong.ForeColor = Color.Red;
            btnMCong.Location = new Point(12, 312);
            btnMCong.Name = "btnMCong";
            btnMCong.Size = new Size(58, 46);
            btnMCong.TabIndex = 4;
            btnMCong.Text = "M+";
            btnMCong.UseVisualStyleBackColor = true;
            btnMCong.Click += btnMCong_Click;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Location = new Point(16, 102);
            panel1.Name = "panel1";
            panel1.Size = new Size(49, 45);
            panel1.TabIndex = 5;
            // 
            // frmCalculator
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.PaleGoldenrod;
            ClientSize = new Size(423, 370);
            Controls.Add(panel1);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(txtResult);
            Controls.Add(menuStrip1);
            Controls.Add(btnMCong);
            Controls.Add(btnMS);
            Controls.Add(btnMR);
            Controls.Add(btnMC);
            MainMenuStrip = menuStrip1;
            Name = "frmCalculator";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculator";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtResult;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem editToolStripMenuItem;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem helpToolStripMenuItem;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button btnC;
        private Button btnCE;
        private Button btnBackspace;
        private Button btnSqrt;
        private Button btnChia;
        private Button btn9;
        private Button btn8;
        private Button btn7;
        private Button btnPhanTram;
        private Button btnNhan;
        private Button btn6;
        private Button btn5;
        private Button btn4;
        private Button btnNghichDao;
        private Button btnTru;
        private Button btn3;
        private Button btn2;
        private Button btn1;
        private Button btnBang;
        private Button btnCong;
        private Button btnCham;
        private Button btnChuyen;
        private Button btn0;
        private Button btnMC;
        private Button btnMR;
        private Button btnMS;
        private Button btnMCong;
        private Panel panel1;
    }
}
