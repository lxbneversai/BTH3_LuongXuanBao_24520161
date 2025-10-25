namespace Bai08
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private int tongTien = 0;

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (txtSTK.Text == "" || txtTen.Text == "" || txtAddress.Text == "" || txtSoTien.Text == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                bool ktra = false;//bien kiem tra xem stk da ton tai hay chua
                foreach (ListViewItem i in lstView.Items)//duyet qua tung dong
                {
                    if (i.SubItems[1].Text == txtSTK.Text)//ô trong dòng
                    {
                        ktra = true;
                        break;
                    }
                }
                if (!ktra)
                {
                    int stt = lstView.Items.Count;
                    string[] s = { $"{++stt}", txtSTK.Text, txtTen.Text, txtAddress.Text, txtSoTien.Text };
                    ListViewItem item = new ListViewItem(s);
                    lstView.Items.Add(item);//them vao list
                    tongTien += int.Parse(txtSoTien.Text);
                    txtTongTien.Text = tongTien.ToString();
                    MessageBox.Show("Thêm mới dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    foreach (ListViewItem i in lstView.Items)
                    {
                        if (i.SubItems[1].Text == txtSTK.Text)
                        {
                            //cap nhat lai du lieu
                            tongTien -= int.Parse(i.SubItems[4].Text);
                            i.SubItems[2].Text = txtTen.Text;
                            i.SubItems[3].Text = txtAddress.Text;
                            i.SubItems[4].Text = txtSoTien.Text;
                            tongTien += int.Parse(txtSoTien.Text);
                            txtTongTien.Text = tongTien.ToString();
                            break;
                        }
                    }
                    MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }
        private void UpdateSTT()
        {
            for (int i = 0; i < lstView.Items.Count; i++)
            {
                lstView.Items[i].SubItems[0].Text = (i + 1).ToString();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            bool ktra = false;
            foreach (ListViewItem i in lstView.Items)
            {
                if (i.SubItems[1].Text == txtSTK.Text)
                {
                    ktra = true;
                    break;
                }
            }
            if (!ktra)
            {
                MessageBox.Show("Không tìm thấy số tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                foreach (ListViewItem i in lstView.Items)
                {
                    if (i.SubItems[1].Text == txtSTK.Text)
                    {
                        tongTien -= int.Parse(i.SubItems[4].Text);
                        txtTongTien.Text = tongTien.ToString();
                        lstView.Items.Remove(i);
                        break;
                    }
                }
                UpdateSTT();
                MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(lstView.SelectedItems.Count > 0)//neu so dong duoc chon lon hon 0
            {
                ListViewItem i = lstView.SelectedItems[0];//dong dang dc chon
                txtSTK.Text = i.SubItems[1].Text;
                txtTen.Text = i.SubItems[2].Text;
                txtAddress.Text = i.SubItems[3].Text;
                txtSoTien.Text = i.SubItems[4].Text;
            }
            
        }
    }
}
