using System;
using System.Windows;
using 工厂设备信息管理系统.ViewModel;

namespace 工厂设备信息管理系统.View
{
    public partial class Login : Window
    {
        private LoginViewModel loginViewModel;

        public Login()
        {
            InitializeComponent();
            loginViewModel = new LoginViewModel();
            loginViewModel.LoginSuccess += OnLoginSuccess;
            DataContext = loginViewModel;
        }

        private void OnLoginSuccess(object sender, EventArgs e)
        {
            SideBar sideBar = new SideBar();
            sideBar.Show();
            this.Close();
        }
    }
}
