using System.Text;

namespace Bai01
{
    public partial class frmVongDoiCuaForm : Form
    {
        public frmVongDoiCuaForm()
        {
            InitializeComponent();
            Log("Contructor: Form được khởi tạo");
        }
        private void Log(string message)
        {
            lstThaoTac.Items.Add($"{DateTime.Now} - {message}");
            lstThaoTac.TopIndex = lstThaoTac.Items.Count - 1;
        }

        private void frmVongDoiCuaForm_Load(object sender, EventArgs e)
        {
            Log("Load: Form đang tải dữ liệu và chuẩn bị hiển thị");
        }
        private void frmVongDoiCuaForm_Activated(object sender, EventArgs e)
        {
            Log("Activated: Form được kích hoạt");
        }
        private void frmVongDoiCuaForm_Shown(object sender, EventArgs e)
        {
            Log("Shown: Form đã hiện thị xong");
        }
        private void frmVongDoiCuaForm_Deactivate(object sender, EventArgs e)
        {
            Log("Deactivate: Form đang mở cửa sổ con");
        }
        private void frmVongDoiCuaForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Log("FormClosing: Form đang chuẩn bị đóng");
        }
        private void frmVongDoiCuaForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Log("FormClosed: Form đã đóng");
        }
        private void btnOpenForm_Click(object sender, EventArgs e)
        {
            frmCon con = new frmCon();
            con.ShowDialog();
        }

        private void btnCloseForm_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
