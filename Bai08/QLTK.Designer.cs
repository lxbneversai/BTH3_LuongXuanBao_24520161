namespace Bai08
{
    partial class Form1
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
            lblTieuDe = new Label();
            lblSTK = new Label();
            lblTen = new Label();
            lblAddress = new Label();
            lblSoTien = new Label();
            txtSTK = new TextBox();
            txtTen = new TextBox();
            txtAddress = new TextBox();
            txtSoTien = new TextBox();
            btnExit = new Button();
            btnXoa = new Button();
            btnThem = new Button();
            lstView = new ListView();
            clmSTT = new ColumnHeader();
            clmMTK = new ColumnHeader();
            clmTen = new ColumnHeader();
            clmAddress = new ColumnHeader();
            clmMoney = new ColumnHeader();
            lblTongTien = new Label();
            txtTongTien = new TextBox();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 36F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lblTieuDe.ForeColor = Color.Blue;
            lblTieuDe.Location = new Point(38, 9);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(928, 81);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "QUẢN LÝ THÔNG TIN TÀI KHOẢN";
            // 
            // lblSTK
            // 
            lblSTK.AutoSize = true;
            lblSTK.Font = new Font("Segoe UI", 12F);
            lblSTK.Location = new Point(180, 96);
            lblSTK.Name = "lblSTK";
            lblSTK.Size = new Size(121, 28);
            lblSTK.TabIndex = 1;
            lblSTK.Text = "Số tài khoản";
            // 
            // lblTen
            // 
            lblTen.AutoSize = true;
            lblTen.Font = new Font("Segoe UI", 12F);
            lblTen.Location = new Point(155, 132);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(146, 28);
            lblTen.TabIndex = 2;
            lblTen.Text = "Tên khách hàng";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Font = new Font("Segoe UI", 12F);
            lblAddress.Location = new Point(125, 168);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(176, 28);
            lblAddress.TabIndex = 3;
            lblAddress.Text = "Địa chỉ khách hàng";
            // 
            // lblSoTien
            // 
            lblSoTien.AutoSize = true;
            lblSoTien.Font = new Font("Segoe UI", 12F);
            lblSoTien.Location = new Point(88, 206);
            lblSoTien.Name = "lblSoTien";
            lblSoTien.Size = new Size(213, 28);
            lblSoTien.TabIndex = 3;
            lblSoTien.Text = "Số tiền trong tài khoản";
            // 
            // txtSTK
            // 
            txtSTK.BorderStyle = BorderStyle.FixedSingle;
            txtSTK.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtSTK.Location = new Point(307, 98);
            txtSTK.Name = "txtSTK";
            txtSTK.Size = new Size(539, 30);
            txtSTK.TabIndex = 4;
            // 
            // txtTen
            // 
            txtTen.BorderStyle = BorderStyle.FixedSingle;
            txtTen.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtTen.Location = new Point(307, 134);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(539, 30);
            txtTen.TabIndex = 4;
            // 
            // txtAddress
            // 
            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtAddress.Location = new Point(307, 170);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(539, 30);
            txtAddress.TabIndex = 4;
            // 
            // txtSoTien
            // 
            txtSoTien.BorderStyle = BorderStyle.FixedSingle;
            txtSoTien.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtSoTien.Location = new Point(307, 206);
            txtSoTien.Name = "txtSoTien";
            txtSoTien.Size = new Size(539, 30);
            txtSoTien.TabIndex = 4;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.Silver;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnExit.Location = new Point(734, 251);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(112, 29);
            btnExit.TabIndex = 5;
            btnExit.Text = "Thoát";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Silver;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnXoa.Location = new Point(599, 251);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(112, 29);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnThem
            // 
            btnThem.BackColor = Color.Silver;
            btnThem.FlatAppearance.BorderSize = 0;
            btnThem.FlatStyle = FlatStyle.Flat;
            btnThem.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnThem.Location = new Point(426, 251);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(147, 29);
            btnThem.TabIndex = 5;
            btnThem.Text = "Thêm/Cập Nhật";
            btnThem.UseVisualStyleBackColor = false;
            btnThem.Click += btnThem_Click;
            // 
            // lstView
            // 
            lstView.Columns.AddRange(new ColumnHeader[] { clmSTT, clmMTK, clmTen, clmAddress, clmMoney });
            lstView.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lstView.FullRowSelect = true;
            lstView.Location = new Point(12, 286);
            lstView.Name = "lstView";
            lstView.Size = new Size(972, 310);
            lstView.TabIndex = 6;
            lstView.UseCompatibleStateImageBehavior = false;
            lstView.View = View.Details;
            lstView.SelectedIndexChanged += lstView_SelectedIndexChanged;
            // 
            // clmSTT
            // 
            clmSTT.Text = "STT";
            clmSTT.Width = 50;
            // 
            // clmMTK
            // 
            clmMTK.Text = "Mã tài khoản";
            clmMTK.Width = 180;
            // 
            // clmTen
            // 
            clmTen.Text = "Tên khác hàng";
            clmTen.Width = 250;
            // 
            // clmAddress
            // 
            clmAddress.Text = "Địa chỉ";
            clmAddress.Width = 280;
            // 
            // clmMoney
            // 
            clmMoney.Text = "Số tiền";
            clmMoney.Width = 208;
            // 
            // lblTongTien
            // 
            lblTongTien.AutoSize = true;
            lblTongTien.Font = new Font("Segoe UI", 12F);
            lblTongTien.Location = new Point(599, 614);
            lblTongTien.Name = "lblTongTien";
            lblTongTien.Size = new Size(99, 28);
            lblTongTien.TabIndex = 1;
            lblTongTien.Text = "Tổng tiền:";
            // 
            // txtTongTien
            // 
            txtTongTien.BackColor = Color.FromArgb(224, 224, 224);
            txtTongTien.BorderStyle = BorderStyle.FixedSingle;
            txtTongTien.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtTongTien.Location = new Point(703, 614);
            txtTongTien.Name = "txtTongTien";
            txtTongTien.Size = new Size(263, 30);
            txtTongTien.TabIndex = 4;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(224, 224, 224);
            ClientSize = new Size(996, 663);
            Controls.Add(lstView);
            Controls.Add(btnThem);
            Controls.Add(btnXoa);
            Controls.Add(btnExit);
            Controls.Add(txtTongTien);
            Controls.Add(txtSoTien);
            Controls.Add(txtAddress);
            Controls.Add(txtTen);
            Controls.Add(txtSTK);
            Controls.Add(lblSoTien);
            Controls.Add(lblAddress);
            Controls.Add(lblTen);
            Controls.Add(lblTongTien);
            Controls.Add(lblSTK);
            Controls.Add(lblTieuDe);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản Lý Tài Khoản";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblSTK;
        private Label lblTen;
        private Label lblAddress;
        private Label lblSoTien;
        private TextBox txtSTK;
        private TextBox txtTen;
        private TextBox txtAddress;
        private TextBox txtSoTien;
        private Button btnExit;
        private Button btnXoa;
        private Button btnThem;
        private ListView lstView;
        private ColumnHeader clmSTT;
        private ColumnHeader clmMTK;
        private ColumnHeader clmTen;
        private ColumnHeader clmAddress;
        private ColumnHeader clmMoney;
        private Label lblTongTien;
        private TextBox txtTongTien;
    }
}
