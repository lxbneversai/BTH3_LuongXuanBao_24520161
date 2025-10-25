namespace Bai02
{
    public partial class frmPaintEvent : Form
    {
        public frmPaintEvent()
        {
            InitializeComponent();
        }
        private int dem = 0;

        private void btnVeLai_Click(object sender, EventArgs e)
        {
            dem++;
            this.Invalidate();
        }
        private void frmPaintEvent_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Random rd = new Random();
            int x = rd.Next(0, this.ClientSize.Width);
            int y = rd.Next(0, this.ClientSize.Height);
            if (dem == 0)
            {
                g.DrawString("Paint Event", new Font("Arial", 16), Brushes.Blue, 330,150);
            }
            else
            {
                g.DrawString("Paint Event", new Font("Arial", 16), Brushes.Blue, x, y);
            }
                
        }
    }
}
