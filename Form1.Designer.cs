
namespace QLXeMay
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtMaXe;
        private System.Windows.Forms.TextBox txtTenXe;
        private System.Windows.Forms.TextBox txtHangXe;
        private System.Windows.Forms.TextBox txtMauSac;
        private System.Windows.Forms.TextBox txtNam;
        private System.Windows.Forms.TextBox txtGia;
        private System.Windows.Forms.TextBox txtSoLuong;

        private System.Windows.Forms.DataGridView dgvXe;

        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnSua;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLuu;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.Button btnLamMoi;

        private void InitializeComponent()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ XE MÁY";
            this.Width = 1000;
            this.Height = 550;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Load += new System.EventHandler(this.Form1_Load);

            int y = 50;

            txtMaXe = new System.Windows.Forms.TextBox(){Left=120,Top=y,Width=200};
            txtTenXe = new System.Windows.Forms.TextBox(){Left=120,Top=y+35,Width=200};
            txtHangXe = new System.Windows.Forms.TextBox(){Left=120,Top=y+70,Width=200};
            txtMauSac = new System.Windows.Forms.TextBox(){Left=120,Top=y+105,Width=200};
            txtNam = new System.Windows.Forms.TextBox(){Left=120,Top=y+140,Width=200};
            txtGia = new System.Windows.Forms.TextBox(){Left=120,Top=y+175,Width=200};
            txtSoLuong = new System.Windows.Forms.TextBox(){Left=120,Top=y+210,Width=200};

            dgvXe = new System.Windows.Forms.DataGridView(){Left=350,Top=50,Width=600,Height=350};
            dgvXe.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvXe_CellClick);

            btnThem = new System.Windows.Forms.Button(){Text="Thêm",Left=30,Top=320,Width=80,BackColor=System.Drawing.Color.LightGreen};
            btnSua = new System.Windows.Forms.Button(){Text="Sửa",Left=120,Top=320,Width=80,BackColor=System.Drawing.Color.Khaki};
            btnXoa = new System.Windows.Forms.Button(){Text="Xóa",Left=210,Top=320,Width=80,BackColor=System.Drawing.Color.Salmon};
            btnLuu = new System.Windows.Forms.Button(){Text="Lưu",Left=30,Top=360,Width=80,BackColor=System.Drawing.Color.LightBlue};
            btnTim = new System.Windows.Forms.Button(){Text="Tìm",Left=120,Top=360,Width=80};
            btnLamMoi = new System.Windows.Forms.Button(){Text="Làm mới",Left=210,Top=360,Width=80};

            btnThem.Click += new System.EventHandler(this.btnThem_Click);
            btnSua.Click += new System.EventHandler(this.btnSua_Click);
            btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            btnLuu.Click += new System.EventHandler(this.btnLuu_Click);
            btnTim.Click += new System.EventHandler(this.btnTim_Click);
            btnLamMoi.Click += new System.EventHandler(this.btnLamMoi_Click);

            this.Controls.Add(txtMaXe);
            this.Controls.Add(txtTenXe);
            this.Controls.Add(txtHangXe);
            this.Controls.Add(txtMauSac);
            this.Controls.Add(txtNam);
            this.Controls.Add(txtGia);
            this.Controls.Add(txtSoLuong);

            this.Controls.Add(dgvXe);

            this.Controls.Add(btnThem);
            this.Controls.Add(btnSua);
            this.Controls.Add(btnXoa);
            this.Controls.Add(btnLuu);
            this.Controls.Add(btnTim);
            this.Controls.Add(btnLamMoi);
        }
    }
}
