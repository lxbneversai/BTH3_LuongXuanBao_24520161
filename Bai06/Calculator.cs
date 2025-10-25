namespace Bai06
{
    public partial class frmCalculator : Form
    {
        public frmCalculator()
        {
            InitializeComponent();
        }
        private string placeHoder = "0.";
        private string phepTinh = "";//cong, tru, nhan, chia
        private bool isTinh = false;//kiem tra phep tinh +,-,*/,=,...
        private double so1 = 0;
        private double so2 = 0;
        private double m = 0;//bien bo nho

        private void btn0_Click(object sender, EventArgs e)
        {
            if (isTinh)
            {
                txtResult.Text = "";
                isTinh = false;
            }
            if (txtResult.Text == "0" || txtResult.Text == placeHoder)
            {
                txtResult.Text = "0";
            }
            else
            {
                txtResult.Text += "0";
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (isTinh)
            {
                txtResult.Text = "";
                isTinh = false;
            }
            if (txtResult.Text == "0" || txtResult.Text == placeHoder)
            {
                txtResult.Text = "1";
            }
            else
            {
                txtResult.Text += "1";
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (isTinh)
            {
                txtResult.Text = "";
                isTinh = false;
            }
            if (txtResult.Text == "0" || txtResult.Text == placeHoder)
            {
                txtResult.Text = "2";
            }
            else
            {
                txtResult.Text += "2";
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (isTinh)
            {
                txtResult.Text = "";
                isTinh = false;
            }
            if (txtResult.Text == "0" || txtResult.Text == placeHoder)
            {
                txtResult.Text = "3";
            }
            else
            {
                txtResult.Text += "3";
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (isTinh)
            {
                txtResult.Text = "";
                isTinh = false;
            }
            if (txtResult.Text == "0" || txtResult.Text == placeHoder)
            {
                txtResult.Text = "4";
            }
            else
            {
                txtResult.Text += "4";
            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (isTinh)
            {
                txtResult.Text = "";
                isTinh = false;
            }
            if (txtResult.Text == "0" || txtResult.Text == placeHoder)
            {
                txtResult.Text = "5";
            }
            else
            {
                txtResult.Text += "5";
            }
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (isTinh)
            {
                txtResult.Text = "";
                isTinh = false;
            }
            if (txtResult.Text == "0" || txtResult.Text == placeHoder)
            {
                txtResult.Text = "6";
            }
            else
            {
                txtResult.Text += "6";
            }
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (isTinh)
            {
                txtResult.Text = "";
                isTinh = false;
            }
            if (txtResult.Text == "0" || txtResult.Text == placeHoder)
            {
                txtResult.Text = "7";
            }
            else
            {
                txtResult.Text += "7";
            }
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (isTinh)
            {
                txtResult.Text = "";
                isTinh = false;
            }
            if (txtResult.Text == "0" || txtResult.Text == placeHoder)
            {
                txtResult.Text = "8";
            }
            else
            {
                txtResult.Text += "8";
            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (isTinh)
            {
                txtResult.Text = "";
                isTinh = false;
            }
            if (txtResult.Text == "0" || txtResult.Text == placeHoder)
            {
                txtResult.Text = "9";
            }
            else
            {
                txtResult.Text += "9";
            }
        }

        private void btnBackspace_Click(object sender, EventArgs e)//xoa ki tu cuoi
        {
            if (txtResult.Text.Length > 1)
            {
                txtResult.Text = txtResult.Text.Remove(txtResult.Text.Length - 1, 1);
            }
            else
            {
                txtResult.Text = "0";
            }
        }

        private void txtResult_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCong_Click(object sender, EventArgs e)
        {
            if (txtResult.Text == "ERROR")
            {
                return;
            }
            isTinh = true;
            if (txtResult.Text == ".0")
            {
                txtResult.Text = "0";
            }
            phepTinh = "cong";
            so1 = double.Parse(txtResult.Text);

        }

        private void btnTru_Click(object sender, EventArgs e)
        {
            if (txtResult.Text == "ERROR") return;
            isTinh = true;
            if (txtResult.Text == ".0")
            {
                txtResult.Text = "0";
            }
            phepTinh = "tru";
            so1 = double.Parse(txtResult.Text);
        }

        private void btnNhan_Click(object sender, EventArgs e)
        {
            if (txtResult.Text == "ERROR")
            {
                return;
            }
            isTinh = true;
            if (txtResult.Text == ".0")
            {
                txtResult.Text = "0";
            }
            phepTinh = "nhan";
            so1 = double.Parse(txtResult.Text);
        }

        private void btnChia_Click(object sender, EventArgs e)
        {
            if (txtResult.Text == "ERROR") return;
            isTinh = true;
            if (txtResult.Text == ".0")
            {
                txtResult.Text = "0";
            }
            phepTinh = "chia";
            so1 = double.Parse(txtResult.Text);
        }

        private void btnBang_Click(object sender, EventArgs e)
        {
            if (phepTinh == "")
            {
                return;
            }
            so2 = double.Parse(txtResult.Text);
            if (phepTinh == "cong")
            {
                double tong = so1 + so2;
                txtResult.Text = tong.ToString();
            }
            else if (phepTinh == "tru")
            {
                double hieu = so1 - so2;
                txtResult.Text = hieu.ToString();
            }
            else if (phepTinh == "nhan")
            {
                double tich = so1 * so2;
                txtResult.Text = tich.ToString();
            }
            else if (phepTinh == "chia")
            {
                if (so2 == 0)
                {
                    txtResult.Text = "ERROR";
                }
                else
                {
                    double thuong = so1 / so2;
                    txtResult.Text = thuong.ToString();
                }
            }
            isTinh = true;
            phepTinh = "";
        }

        private void btnCE_Click(object sender, EventArgs e)//chi xoa so khong xoa phep tinh
        {
            txtResult.Text = "0";
        }

        private void btnC_Click(object sender, EventArgs e)//xoa toan bo phep tinh
        {
            placeHoder = ".0";
            phepTinh = "";//cong, tru, nhan, chia
            isTinh = false;//kiem tra phep tinh +,-,*/,=,...
            so1 = 0;
            so2 = 0;
            txtResult.Text = "0";
        }

        private void btnCham_Click(object sender, EventArgs e)
        {
            if (txtResult.Text.Contains('.'))
            {
                return;
            }
            txtResult.Text += ".";
        }

        private void btnChuyen_Click(object sender, EventArgs e)//doi dau
        {
            if (txtResult.Text.Contains('-'))
            {
                txtResult.Text = txtResult.Text.Remove(0, 1);
            }
            else
            {
                txtResult.Text = "-" + txtResult.Text;
            }
            isTinh = true;
        }

        private void btnNghichDao_Click(object sender, EventArgs e)
        {
            double tmp = double.Parse(txtResult.Text);
            tmp = 1 / tmp;
            txtResult.Text = tmp.ToString();
            isTinh = true;
        }

        private void btnPhanTram_Click(object sender, EventArgs e)
        {
            double tmp = double.Parse(txtResult.Text);
            tmp = tmp / 100;
            txtResult.Text = tmp.ToString();
            isTinh = true;
        }

        private void btnSqrt_Click(object sender, EventArgs e)
        {
            double tmp = double.Parse(txtResult.Text);
            tmp = Math.Sqrt(tmp);
            txtResult.Text = tmp.ToString();
            isTinh = true;
        }

        private void btnMC_Click(object sender, EventArgs e)//xoa bo nho
        {
            m = 0;
        }

        private void btnMR_Click(object sender, EventArgs e)//goi so da luu trong bo nho
        {
            txtResult.Text = m.ToString();
            isTinh = true;
        }

        private void btnMS_Click(object sender, EventArgs e)//luu so vao bo nho
        {
            m = double.Parse(txtResult.Text);
        }

        private void btnMCong_Click(object sender, EventArgs e)//cong vao bo nho
        {
            m += double.Parse(txtResult.Text);
        }
    }
}
