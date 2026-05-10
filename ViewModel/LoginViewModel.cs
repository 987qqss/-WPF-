using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Windows;
using 工厂设备信息管理系统.Model;
using 工厂设备信息管理系统.Service;

namespace 工厂设备信息管理系统.ViewModel
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly SqlService _sqlService = new SqlService();
        
        [ObservableProperty] 
        public string _username = string.Empty;

        [ObservableProperty] 
        public string _password = string.Empty;

        [ObservableProperty] 
        public string _accountType;

        public event EventHandler LoginSuccess;//使用事件注入的方式调用View中的方法

        [RelayCommand]
        public void Login()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("用户名和密码不能为空！");
                return;
            }

            bool loginSuccess = false;

            switch(AccountType)
            {
                case "管理员":
                    Admins admin = new Admins() { UserName = Username, Password = Password };
                    loginSuccess = _sqlService.AdminLogin(admin);
                    break;

                case "用户":
                    Users user = new Users() { UserName = Username, Password = Password };
                    loginSuccess = _sqlService.UserLogin(user);
                    break;

                case null:
                    MessageBox.Show("请选择账户类型！");
                    return;
            }

       
            if (loginSuccess)
            {
                LoginSuccess?.Invoke(this, EventArgs.Empty);
            }
        }

        [RelayCommand]
        public void Regist()
        {
            if (string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("用户名和密码不能为空！");
                return;
            }

            if (AccountType == "管理员")
            {
                Admins admin = new Admins() { UserName = Username, Password = Password };
                _sqlService.AdminRegist(admin);
            }
            else if (AccountType == "用户")
            {
                Users user = new Users() { UserName = Username, Password = Password };
                _sqlService.UserRegist(user);
            }
            else
            {
                MessageBox.Show("请选择账户类型！");
            }
        }
    }
}
