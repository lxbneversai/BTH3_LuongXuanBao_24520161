namespace Bai03
{
    public partial class frmChangeColor : Form
    {
        public frmChangeColor()
        {
            InitializeComponent();
        }

        private void btnChangeColor_Click(object sender, EventArgs e)
        {
            Random rd = new Random();
            this.BackColor = Color.FromArgb(rd.Next(256), rd.Next(256), rd.Next(256));
        }
    }
}
