namespace Bai09
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void chkNam_Click(object sender, EventArgs e)
        {
            chkNu.Checked = false;
        }

        private void chkNu_Click(object sender, EventArgs e)
        {
            chkNam.Checked = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (lstMonChuaChon.SelectedItem != null)
            {
                lstMonDaChon.Items.Add(lstMonChuaChon.SelectedItem);
                lstMonChuaChon.Items.Remove(lstMonChuaChon.SelectedItem);
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (lstMonDaChon.SelectedItem != null)
            {
                lstMonChuaChon.Items.Add(lstMonDaChon.SelectedItem);
                lstMonDaChon.Items.Remove(lstMonDaChon.SelectedItem);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string gt = "";
            if(chkNam.Checked)
            {
                gt = "Nam";
            }
            if (chkNu.Checked)
            {
                gt = "Nữ";
            }
            dgvThongTin.Rows.Add(txtMSV.Text,txtTen.Text,cbNganh.Text,gt,lstMonDaChon.Items.Count);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            txtMSV.Clear();
            txtTen.Clear();
            cbNganh.SelectedIndex = -1;
            chkNam.Checked = false;
            chkNu.Checked = false;
            foreach(string lb in lstMonDaChon.Items)
            {
                lstMonChuaChon.Items.Add(lb);
            }
            lstMonDaChon.Items.Clear();
        }
    }
}
