namespace Bai07
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private Dictionary<int, bool> ghe = new Dictionary<int, bool>();
        private int money = 0;
        private void Form1_Load(object sender, EventArgs e)//random so ghe da dc chon
        {
            for (int i = 1; i <= 15; i++)
            {
                Random rd = new Random();
                int chon = rd.Next(1, 3);
                if (chon == 1)
                {
                    ghe.Add(i, true);

                }
                if (chon == 2)
                {
                    ghe.Add(i, false);
                }
            }
            if (ghe[1] == true)
            {
                btn1.BackColor = Color.Yellow;
            }
            if (ghe[2] == true)
            {
                btn2.BackColor = Color.Yellow;
            }
            if (ghe[3] == true)
            {
                btn3.BackColor = Color.Yellow;
            }
            if (ghe[4] == true)
            {
                btn4.BackColor = Color.Yellow;
            }
            if (ghe[5] == true)
            {
                btn5.BackColor = Color.Yellow;
            }
            if (ghe[6] == true)
            {
                btn6.BackColor = Color.Yellow;
            }
            if (ghe[7] == true)
            {
                btn7.BackColor = Color.Yellow;
            }
            if (ghe[8] == true)
            {
                btn8.BackColor = Color.Yellow;
            }
            if (ghe[9] == true)
            {
                btn9.BackColor = Color.Yellow;
            }
            if (ghe[10] == true)
            {
                btn10.BackColor = Color.Yellow;
            }
            if (ghe[11] == true)
            {
                btn11.BackColor = Color.Yellow;
            }
            if (ghe[12] == true)
            {
                btn12.BackColor = Color.Yellow;
            }
            if (ghe[13] == true)
            {
                btn13.BackColor = Color.Yellow;
            }
            if (ghe[14] == true)
            {
                btn14.BackColor = Color.Yellow;
            }
            if (ghe[15] == true)
            {
                btn15.BackColor = Color.Yellow;
            }
        }

        private void btn1_Click(object sender, EventArgs e)
        {
            if (btn1.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn1.BackColor == Color.White)
                {
                    btn1.BackColor = Color.Blue;
                    money += 5000;
                }
                else
                {
                    btn1.BackColor = Color.White;
                }
            }
        }

        private void btn2_Click(object sender, EventArgs e)
        {
            if (btn2.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn2.BackColor == Color.White)
                {
                    btn2.BackColor = Color.Blue;
                    money += 5000;
                }
                else
                {
                    btn2.BackColor = Color.White;
                }
            }
        }

        private void btn3_Click(object sender, EventArgs e)
        {
            if (btn3.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn3.BackColor == Color.White)
                {
                    btn3.BackColor = Color.Blue;
                    money += 5000;
                }
                else
                {
                    btn3.BackColor = Color.White;
                }
            }
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            if (btn4.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn4.BackColor == Color.White)
                {
                    btn4.BackColor = Color.Blue;
                    money += 5000;
                }
                else
                {
                    btn4.BackColor = Color.White;
                }
            }
        }

        private void btn5_Click(object sender, EventArgs e)
        {
            if (btn5.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn5.BackColor == Color.White)
                {
                    btn5.BackColor = Color.Blue;
                    money += 5000;
                }
                else
                {
                    btn5.BackColor = Color.White;
                }
            }
        }

        private void btn6_Click(object sender, EventArgs e)
        {
            if (btn6.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn6.BackColor == Color.White)
                {
                    btn6.BackColor = Color.Blue;
                    money += 6500;
                }
                else
                {
                    btn6.BackColor = Color.White;
                }
            }
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            if (btn7.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn7.BackColor == Color.White)
                {
                    btn7.BackColor = Color.Blue;
                    money += 6500;
                }
                else
                {
                    btn7.BackColor = Color.White;
                }
            }
        }

        private void btn8_Click(object sender, EventArgs e)
        {
            if (btn8.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn8.BackColor == Color.White)
                {
                    btn8.BackColor = Color.Blue;
                    money += 6500;
                }
                else
                {
                    btn8.BackColor = Color.White;
                }
            }
        }

        private void btn9_Click(object sender, EventArgs e)
        {
            if (btn9.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn9.BackColor == Color.White)
                {
                    btn9.BackColor = Color.Blue;
                    money += 6500;
                }
                else
                {
                    btn9.BackColor = Color.White;
                }
            }
        }

        private void btn10_Click(object sender, EventArgs e)
        {
            if (btn10.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn10.BackColor == Color.White)
                {
                    btn10.BackColor = Color.Blue;
                    money += 6500;
                }
                else
                {
                    btn10.BackColor = Color.White;
                }
            }
        }

        private void btn11_Click(object sender, EventArgs e)
        {
            if (btn11.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn11.BackColor == Color.White)
                {
                    btn11.BackColor = Color.Blue;
                    money += 8000;
                }
                else
                {
                    btn11.BackColor = Color.White;
                }
            }
        }

        private void btn12_Click(object sender, EventArgs e)
        {
            if (btn12.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn12.BackColor == Color.White)
                {
                    btn12.BackColor = Color.Blue;
                    money += 8000;
                }
                else
                {
                    btn12.BackColor = Color.White;
                }
            }
        }

        private void btn13_Click(object sender, EventArgs e)
        {
            if (btn13.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn13.BackColor == Color.White)
                {
                    btn13.BackColor = Color.Blue;
                    money += 8000;
                }
                else
                {
                    btn13.BackColor = Color.White;
                }
            }
        }

        private void btn14_Click(object sender, EventArgs e)
        {
            if (btn14.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn14.BackColor == Color.White)
                {
                    btn14.BackColor = Color.Blue;
                    money += 8000;
                }
                else
                {
                    btn14.BackColor = Color.White;
                }
            }
        }

        private void btn15_Click(object sender, EventArgs e)
        {
            if (btn15.BackColor == Color.Yellow)
            {
                MessageBox.Show("Ghế này đã được đặt", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (btn15.BackColor == Color.White)
                {
                    btn15.BackColor = Color.Blue;
                    money += 8000;
                }
                else
                {
                    btn15.BackColor = Color.White;
                }
            }
        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            txtTien.Text = money.ToString();
        }

        private void btnHuy_Click(object sender, EventArgs e)
        {
            money = 0;
            txtTien.Text = money.ToString();
            if (ghe[1] == false)
            {
                btn1.BackColor = Color.White;
            }
            if (ghe[2] == false)
            {
                btn2.BackColor = Color.White;
            }
            if (ghe[3] == false)
            {
                btn3.BackColor = Color.White;
            }
            if (ghe[4] == false)
            {
                btn4.BackColor = Color.White;
            }
            if (ghe[5] == false)
            {
                btn5.BackColor = Color.White;
            }
            if (ghe[6] == false)
            {
                btn6.BackColor = Color.White;
            }
            if (ghe[7] == false)
            {
                btn7.BackColor = Color.White;
            }
            if (ghe[8] == false)
            {
                btn8.BackColor = Color.White;
            }
            if (ghe[9] == false)
            {
                btn9.BackColor = Color.White;
            }
            if (ghe[10] == false)
            {
                btn10.BackColor = Color.White;
            }
            if (ghe[11] == false)
            {
                btn11.BackColor = Color.White;
            }
            if (ghe[12] == false)
            {
                btn12.BackColor = Color.White;
            }
            if (ghe[13] == false)
            {
                btn13.BackColor = Color.White;
            }
            if (ghe[14] == false)
            {
                btn14.BackColor = Color.White;
            }
            if (ghe[15] == false)
            {
                btn15.BackColor = Color.White;
            }
        }

        private void btnEnd_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
