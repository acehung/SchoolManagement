using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using School.BLL;
using School.DAL;
using School.DAL.Models;

namespace School.UI
{
    public partial class frmlogin : Form
    {
        private readonly Userservice _userService;

        public frmlogin()
        {
            InitializeComponent();


            var context = new SchoolContext();
            var userRepository = new Userrepository(context);
            _userService = new Userservice(userRepository);
        }

        private async void btndangnhap_Click(object sender, EventArgs e)
        {
            btndangnhap.Enabled = false;
            btndangnhap.Text = "Đang xử lý...";
            try
            {
                string username = txttaikhoan.Text?.Trim() ?? "";
                string password = txtmatkhau.Text?.Trim() ?? "";


                if (string.IsNullOrWhiteSpace(username))
                {
                    MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txttaikhoan.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtmatkhau.Focus();
                    return;
                }

                await PerformLogin(username, password);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi đăng nhập:\n{ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {

                btndangnhap.Enabled = true;
                btndangnhap.Text = "Đăng nhập";
            }
        }

        private async Task PerformLogin(string username, string password)
        {
            try
            {

                var user = await _userService.Login(username, password);

                if (user != null)
                {
                    MessageBox.Show($"Đăng nhập thành công! Chào {user.FullName ?? user.Username}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);


                    Usersession.CurrentUser = user;


                    this.Hide();
                    Form1 mainForm = new Form1();
                    mainForm.ShowDialog();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtmatkhau.Clear();
                    txttaikhoan.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi kết nối cơ sở dữ liệu:\n{ex.InnerException?.Message ?? ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnthoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txttaikhoan_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
