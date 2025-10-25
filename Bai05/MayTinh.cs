namespace Bai05
{
    public partial class frmTinh : Form
    {
        public frmTinh()
        {
            InitializeComponent();
        }

        private void btnCong_Click(object sender, EventArgs e)
        {
            int x = int.Parse(txtNumber1.Text);
            int y = int.Parse(txtNumber2.Text);
            int tong = x + y;
            txtAnswer.Text = tong.ToString();
        }

        private void btnTru_Click(object sender, EventArgs e)
        {
            int x = int.Parse(txtNumber1.Text);
            int y = int.Parse(txtNumber2.Text);
            int hieu = x - y;
            txtAnswer.Text = hieu.ToString();
        }
        private void btnNhan_Click(object sender, EventArgs e)
        {
            int x = int.Parse(txtNumber1.Text);
            int y = int.Parse(txtNumber2.Text);
            int tich = x * y;
            txtAnswer.Text = tich.ToString();
        }
        private void btnChia_Click(object sender, EventArgs e)
        {
            int x = int.Parse(txtNumber1.Text);
            int y = int.Parse(txtNumber2.Text);
            if (y != 0)
            {
                double thuong = (double)x / y;
                txtAnswer.Text = thuong.ToString();
            }
            else
            {
                MessageBox.Show("Không thể chia cho 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
