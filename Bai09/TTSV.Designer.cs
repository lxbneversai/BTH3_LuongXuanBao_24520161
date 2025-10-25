namespace Bai09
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
            grpTTSV = new GroupBox();
            btnXoa = new Button();
            btnSave = new Button();
            btnRemove = new Button();
            btnAdd = new Button();
            lstMonDaChon = new ListBox();
            lstMonChuaChon = new ListBox();
            cbNganh = new ComboBox();
            chkNu = new CheckBox();
            chkNam = new CheckBox();
            txtTen = new TextBox();
            txtMSV = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvThongTin = new DataGridView();
            clMSSV = new DataGridViewTextBoxColumn();
            clTen = new DataGridViewTextBoxColumn();
            clNganh = new DataGridViewTextBoxColumn();
            clSex = new DataGridViewTextBoxColumn();
            clSoMon = new DataGridViewTextBoxColumn();
            grpTTSV.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongTin).BeginInit();
            SuspendLayout();
            // 
            // grpTTSV
            // 
            grpTTSV.Controls.Add(btnXoa);
            grpTTSV.Controls.Add(btnSave);
            grpTTSV.Controls.Add(btnRemove);
            grpTTSV.Controls.Add(btnAdd);
            grpTTSV.Controls.Add(lstMonDaChon);
            grpTTSV.Controls.Add(lstMonChuaChon);
            grpTTSV.Controls.Add(cbNganh);
            grpTTSV.Controls.Add(chkNu);
            grpTTSV.Controls.Add(chkNam);
            grpTTSV.Controls.Add(txtTen);
            grpTTSV.Controls.Add(txtMSV);
            grpTTSV.Controls.Add(label5);
            grpTTSV.Controls.Add(label4);
            grpTTSV.Controls.Add(label3);
            grpTTSV.Controls.Add(label2);
            grpTTSV.Controls.Add(label1);
            grpTTSV.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            grpTTSV.Location = new Point(42, 29);
            grpTTSV.Name = "grpTTSV";
            grpTTSV.Size = new Size(975, 444);
            grpTTSV.TabIndex = 0;
            grpTTSV.TabStop = false;
            grpTTSV.Text = "Thông tin sinh viên";
            // 
            // btnXoa
            // 
            btnXoa.BackColor = Color.Silver;
            btnXoa.FlatAppearance.BorderSize = 0;
            btnXoa.FlatStyle = FlatStyle.Flat;
            btnXoa.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnXoa.Location = new Point(529, 379);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(116, 37);
            btnXoa.TabIndex = 5;
            btnXoa.Text = "Xóa chọn";
            btnXoa.UseVisualStyleBackColor = false;
            btnXoa.Click += btnXoa_Click;
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Silver;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnSave.Location = new Point(359, 379);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(151, 37);
            btnSave.TabIndex = 5;
            btnSave.Text = "Lưu thông tin";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.Silver;
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.Location = new Point(545, 303);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(55, 44);
            btnRemove.TabIndex = 5;
            btnRemove.Text = "<";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Silver;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Location = new Point(545, 253);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(55, 44);
            btnAdd.TabIndex = 5;
            btnAdd.Text = ">";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // lstMonDaChon
            // 
            lstMonDaChon.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lstMonDaChon.FormattingEnabled = true;
            lstMonDaChon.ItemHeight = 23;
            lstMonDaChon.Location = new Point(615, 240);
            lstMonDaChon.Name = "lstMonDaChon";
            lstMonDaChon.Size = new Size(309, 119);
            lstMonDaChon.TabIndex = 4;
            // 
            // lstMonChuaChon
            // 
            lstMonChuaChon.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lstMonChuaChon.FormattingEnabled = true;
            lstMonChuaChon.ItemHeight = 23;
            lstMonChuaChon.Items.AddRange(new object[] { "Lập Trình Hướng Đối Tượng", "Cấu Trúc Dữ Liệu Và Giải Thuật", "Lập Trình Trực Quang", "Cơ Sở Dữ Liệu", "Hệ Điều Hành", "Nhập Môn Mạng Máy Tính" });
            lstMonChuaChon.Location = new Point(212, 240);
            lstMonChuaChon.Name = "lstMonChuaChon";
            lstMonChuaChon.Size = new Size(309, 119);
            lstMonChuaChon.TabIndex = 4;
            // 
            // cbNganh
            // 
            cbNganh.DropDownStyle = ComboBoxStyle.DropDownList;
            cbNganh.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            cbNganh.FormattingEnabled = true;
            cbNganh.Items.AddRange(new object[] { "Kỹ Thuật Phần Mềm", "Hệ Thống Thông Tin", "Khoa Học Máy Tính", "Khoa Học Dữ Liệu", "An Toàn Thông Tin", "Công Nghệ Thông Tin", "Thiết Kế Vi Mạch", "Truyền Thông Đa Phương Tiện", "Thương Mại Điện Tử" });
            cbNganh.Location = new Point(407, 100);
            cbNganh.Name = "cbNganh";
            cbNganh.Size = new Size(368, 31);
            cbNganh.TabIndex = 3;
            // 
            // chkNu
            // 
            chkNu.AutoSize = true;
            chkNu.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            chkNu.Location = new Point(509, 144);
            chkNu.Name = "chkNu";
            chkNu.Size = new Size(55, 27);
            chkNu.TabIndex = 2;
            chkNu.Text = "Nữ";
            chkNu.UseVisualStyleBackColor = true;
            chkNu.Click += chkNu_Click;
            // 
            // chkNam
            // 
            chkNam.AutoSize = true;
            chkNam.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            chkNam.Location = new Point(407, 144);
            chkNam.Name = "chkNam";
            chkNam.Size = new Size(69, 27);
            chkNam.TabIndex = 2;
            chkNam.Text = "Nam";
            chkNam.UseVisualStyleBackColor = true;
            chkNam.Click += chkNam_Click;
            // 
            // txtTen
            // 
            txtTen.BorderStyle = BorderStyle.FixedSingle;
            txtTen.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtTen.Location = new Point(407, 62);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(368, 30);
            txtTen.TabIndex = 1;
            // 
            // txtMSV
            // 
            txtMSV.BorderStyle = BorderStyle.FixedSingle;
            txtMSV.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtMSV.Location = new Point(407, 23);
            txtMSV.Name = "txtMSV";
            txtMSV.Size = new Size(193, 30);
            txtMSV.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label5.Location = new Point(212, 192);
            label5.Name = "label5";
            label5.Size = new Size(227, 23);
            label5.TabIndex = 0;
            label5.Text = "Chọn các môn học tham gia";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label4.Location = new Point(212, 148);
            label4.Name = "label4";
            label4.Size = new Size(75, 23);
            label4.TabIndex = 0;
            label4.Text = "Giới tính";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label3.Location = new Point(212, 108);
            label3.Name = "label3";
            label3.Size = new Size(122, 23);
            label3.TabIndex = 0;
            label3.Text = "Chuyên ngành";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(212, 69);
            label2.Name = "label2";
            label2.Size = new Size(62, 23);
            label2.TabIndex = 0;
            label2.Text = "Họ tên";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(212, 30);
            label1.Name = "label1";
            label1.Size = new Size(106, 23);
            label1.TabIndex = 0;
            label1.Text = "Mã sinh viên";
            // 
            // dgvThongTin
            // 
            dgvThongTin.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvThongTin.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvThongTin.Columns.AddRange(new DataGridViewColumn[] { clMSSV, clTen, clNganh, clSex, clSoMon });
            dgvThongTin.Location = new Point(42, 479);
            dgvThongTin.Name = "dgvThongTin";
            dgvThongTin.RowHeadersWidth = 51;
            dgvThongTin.Size = new Size(975, 306);
            dgvThongTin.TabIndex = 1;
            // 
            // clMSSV
            // 
            clMSSV.FillWeight = 60F;
            clMSSV.HeaderText = "MSSV";
            clMSSV.MinimumWidth = 6;
            clMSSV.Name = "clMSSV";
            // 
            // clTen
            // 
            clTen.FillWeight = 130F;
            clTen.HeaderText = "Họ Tên";
            clTen.MinimumWidth = 6;
            clTen.Name = "clTen";
            // 
            // clNganh
            // 
            clNganh.FillWeight = 120F;
            clNganh.HeaderText = "Chuyên Ngành";
            clNganh.MinimumWidth = 6;
            clNganh.Name = "clNganh";
            // 
            // clSex
            // 
            clSex.FillWeight = 80F;
            clSex.HeaderText = "Giới Tính";
            clSex.MinimumWidth = 6;
            clSex.Name = "clSex";
            // 
            // clSoMon
            // 
            clSoMon.FillWeight = 50F;
            clSoMon.HeaderText = "Số Môn";
            clSoMon.MinimumWidth = 6;
            clSoMon.Name = "clSoMon";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1055, 797);
            Controls.Add(dgvThongTin);
            Controls.Add(grpTTSV);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Nhập Liệu Sinh Viên";
            grpTTSV.ResumeLayout(false);
            grpTTSV.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvThongTin).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpTTSV;
        private Label label3;
        private Label label2;
        private Label label1;
        private Label label5;
        private Label label4;
        private CheckBox chkNu;
        private CheckBox chkNam;
        private TextBox txtTen;
        private TextBox txtMSV;
        private ComboBox cbNganh;
        private ListBox lstMonChuaChon;
        private Button btnXoa;
        private Button btnSave;
        private Button btnRemove;
        private Button btnAdd;
        private ListBox lstMonDaChon;
        private DataGridView dgvThongTin;
        private DataGridViewTextBoxColumn clMSSV;
        private DataGridViewTextBoxColumn clTen;
        private DataGridViewTextBoxColumn clNganh;
        private DataGridViewTextBoxColumn clSex;
        private DataGridViewTextBoxColumn clSoMon;
    }
}
