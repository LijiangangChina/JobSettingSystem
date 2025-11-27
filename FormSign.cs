using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using JobSettingSystem.Models.Roles;
using JobSettingSystem.Utils;
using System.Configuration;
using System.Linq;

namespace JobSettingSystem
{
    public partial class FormSign : Form
    {
        public FormSign()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        [DllImport("user32.dll")]//拖动无窗体的控件
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll")]
        public static extern bool SendMessage(IntPtr hwnd, int wMsg, int wParam, int lParam);
        public const int WM_SYSCOMMAND = 0x0112;
        public const int SC_MOVE = 0xF010;
        public const int HTCAPTION = 0x0002;
        private void panelTitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            //拖动窗体
            ReleaseCapture();
            SendMessage(this.Handle, WM_SYSCOMMAND, SC_MOVE + HTCAPTION, 0);
        }


        private void btn_close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btn_minsize_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }

        private void btn_close_MouseMove(object sender, MouseEventArgs e)
        {
            this.btn_close.ForeColor = Color.Red;
        }

        private void btn_close_MouseLeave(object sender, EventArgs e)
        {
            this.btn_close.ForeColor = Color.FromArgb(47, 101, 189);
        }


        private void btn_login_Click(object sender, EventArgs e)
        {
            try
            {
                string userName = textBoxUserName.Text;
                string userNumber = textBoxUserNumber.Text;
                bool isAdmin = (userName == "admin" && userNumber == "admin");
                SqlHelper sqlHelper = new SqlHelper(GlobalData.DefaultConnection);
                var userInfo = sqlHelper.QueryFirstOrDefault<UserRole>(UserRoleSql.GetUserInfo(userName, userNumber));
                GlobalData.Username = userName;
                if (userInfo == null && !isAdmin)
                {
                    throw new Exception(@"您输入的用户名或工号有误，请确认后再输入！");
                }
                SaveCredentials(userName, userNumber);
                this.Hide();
                FormMain frmMain = new FormMain();
                frmMain.Tag = FindForm();
                var userRoles = sqlHelper.Query<UserRole>(UserRoleSql.GetUserRoleInfo(userNumber, isAdmin));
                frmMain.btn_JobSettings.Visible = userRoles.Any(q => q.Name == "svnToLenovo");
                frmMain.label_userRole.Text = userName;
                frmMain.ShowDialog();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, @"错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void SaveCredentials(string userName, string userNumber)
        {
            Properties.Settings.Default.SavedUserName = userName;
            Properties.Settings.Default.SavedUserNumber = userNumber;
            Properties.Settings.Default.Save(); // 必须调用 Save()
        }

        private UserRole LoadCredentials()
        {
            return new UserRole
            {
                Name = Properties.Settings.Default.SavedUserName,
                Number = Properties.Settings.Default.SavedUserNumber
            };
        }

        private void Form_sign_Load(object sender, EventArgs e)
        {
            var recentLoginInfo =  LoadCredentials();
            textBoxUserName.Text = recentLoginInfo.Name;
            textBoxUserNumber.Text = recentLoginInfo.Number;
        }
    }
}
