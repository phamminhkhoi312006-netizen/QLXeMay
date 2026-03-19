
using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace QLXeMay
{
    public partial class Form1 : Form
    {
        string connectionString = @"Data Source=localhost;Initial Catalog=QLXeMay;Integrated Security=True";
        SqlConnection conn;
        SqlDataAdapter adapter;
        DataTable table;

        public Form1()
        {
            InitializeComponent();
        }

        void LoadData()
        {
            conn = new SqlConnection(connectionString);
            adapter = new SqlDataAdapter("SELECT * FROM XeMay", conn);
            table = new DataTable();
            adapter.Fill(table);
            dgvXe.DataSource = table;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dgvXe_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            txtMaXe.Text = dgvXe.Rows[e.RowIndex].Cells[0].Value.ToString();
            txtTenXe.Text = dgvXe.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtHangXe.Text = dgvXe.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtMauSac.Text = dgvXe.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtNam.Text = dgvXe.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtGia.Text = dgvXe.Rows[e.RowIndex].Cells[5].Value.ToString();
            txtSoLuong.Text = dgvXe.Rows[e.RowIndex].Cells[6].Value.ToString();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            txtMaXe.Clear();
            txtTenXe.Clear();
            txtHangXe.Clear();
            txtMauSac.Clear();
            txtNam.Clear();
            txtGia.Clear();
            txtSoLuong.Clear();
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            conn.Open();
            string sql = "INSERT INTO XeMay VALUES(@MaXe,@TenXe,@HangXe,@MauSac,@Nam,@Gia,@SoLuong)";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@MaXe", txtMaXe.Text);
            cmd.Parameters.AddWithValue("@TenXe", txtTenXe.Text);
            cmd.Parameters.AddWithValue("@HangXe", txtHangXe.Text);
            cmd.Parameters.AddWithValue("@MauSac", txtMauSac.Text);
            cmd.Parameters.AddWithValue("@Nam", txtNam.Text);
            cmd.Parameters.AddWithValue("@Gia", txtGia.Text);
            cmd.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text);

            cmd.ExecuteNonQuery();
            conn.Close();
            LoadData();
            MessageBox.Show("Thêm xe thành công");
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            conn.Open();
            string sql = "UPDATE XeMay SET TenXe=@TenXe,HangXe=@HangXe,MauSac=@MauSac,NamSanXuat=@Nam,GiaBan=@Gia,SoLuong=@SoLuong WHERE MaXe=@MaXe";
            SqlCommand cmd = new SqlCommand(sql, conn);

            cmd.Parameters.AddWithValue("@MaXe", txtMaXe.Text);
            cmd.Parameters.AddWithValue("@TenXe", txtTenXe.Text);
            cmd.Parameters.AddWithValue("@HangXe", txtHangXe.Text);
            cmd.Parameters.AddWithValue("@MauSac", txtMauSac.Text);
            cmd.Parameters.AddWithValue("@Nam", txtNam.Text);
            cmd.Parameters.AddWithValue("@Gia", txtGia.Text);
            cmd.Parameters.AddWithValue("@SoLuong", txtSoLuong.Text);

            cmd.ExecuteNonQuery();
            conn.Close();
            LoadData();
            MessageBox.Show("Sửa thành công");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            conn.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM XeMay WHERE MaXe=@MaXe", conn);
            cmd.Parameters.AddWithValue("@MaXe", txtMaXe.Text);
            cmd.ExecuteNonQuery();
            conn.Close();
            LoadData();
            MessageBox.Show("Xóa thành công");
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            conn = new SqlConnection(connectionString);
            string sql = "SELECT * FROM XeMay WHERE TenXe LIKE '%" + txtTenXe.Text + "%'";
            adapter = new SqlDataAdapter(sql, conn);
            table = new DataTable();
            adapter.Fill(table);
            dgvXe.DataSource = table;
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
