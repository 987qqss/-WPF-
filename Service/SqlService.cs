using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using 工厂设备信息管理系统.Model;

namespace 工厂设备信息管理系统.Service
{
    class SqlService//数据库操作服务类
    {
        //加载设备数据
        public List<Devices> LoadDevicesData()
        {
            try {
                using var context = new DbDataContext();
                return context.DbDevices.ToList();
            }
            catch {
                return new List<Devices>();
            }

            
        }

        //用户登录
        public bool UserLogin(Users _user)
        {
            try
            {
                using var context = new DbDataContext();
                var user = context.DbUsers.FirstOrDefault(u => u.UserName == _user.UserName && u.Password == _user.Password);
                if (user == null) 
                { 
                    //MessageBox.Show("用户名或密码错误！"); 
                    return false;
                }
                else 
                { 
                    //MessageBox.Show("用户登录成功！"); 
                    return true;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"登录失败：{ex.Message}\n\n";
                if (ex.InnerException != null)
                {
                    errorMsg += $"内部异常：{ex.InnerException.Message}\n\n";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMsg += $"更深层异常：{ex.InnerException.InnerException.Message}\n\n";
                    }
                }
                errorMsg += $"堆栈跟踪：\n{ex.StackTrace}";
                MessageBox.Show(errorMsg);
                return false;
            }
        }

        //用户注册
        public bool UserRegist(Users _user)
        {
            try 
            {
                using var context = new DbDataContext();
                var existingUser = context.DbUsers.FirstOrDefault(u => u.UserName == _user.UserName);
                if (existingUser != null)
                {
                    //MessageBox.Show("该用户名已存在，请使用其他用户名！");
                    return false;
                }
                context.DbUsers.Add(_user);
                context.SaveChanges();
                //MessageBox.Show("用户注册成功！");
                return true;
            }
            catch (Exception ex)
            {
                string errorMsg = $"注册失败：{ex.Message}\n\n";
                if (ex.InnerException != null)
                {
                    errorMsg += $"内部异常：{ex.InnerException.Message}\n\n";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMsg += $"更深层异常：{ex.InnerException.InnerException.Message}\n\n";
                    }
                }
                errorMsg += $"堆栈跟踪：\n{ex.StackTrace}";
                return false;
                //MessageBox.Show(errorMsg);
            }

        }

        //管理员登录
        public bool AdminLogin(Admins _admin)
        {
            try 
            {
                using var context = new DbDataContext();
                var admin = context.DbAdmin.FirstOrDefault(a => a.UserName == _admin.UserName && a.Password == _admin.Password);
                if (admin == null) 
                { 
                    //MessageBox.Show("用户名或密码错误！"); 
                    return false;
                }
                else 
                { 
                    //MessageBox.Show("管理员登录成功！"); 
                    return true;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"登录失败：{ex.Message}\n\n";
                if (ex.InnerException != null)
                {
                    errorMsg += $"内部异常：{ex.InnerException.Message}\n\n";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMsg += $"更深层异常：{ex.InnerException.InnerException.Message}\n\n";
                    }
                }
                errorMsg += $"堆栈跟踪：\n{ex.StackTrace}";
                MessageBox.Show(errorMsg);
                return false;
            }
        }

        //管理员注册
        public bool AdminRegist(Admins _admin)
        {
            try
            {
                using var context = new DbDataContext();
                
                //// 显示当前数据库路径和操作信息
                //var dbPath = System.IO.Path.GetFullPath("FactoryEquipment.db");
                //MessageBox.Show($"正在注册管理员\n用户名: {_admin.UserName}\n密码: {_admin.Password}\n数据库路径: {dbPath}");
                
                // 检查用户名是否已存在
                var existingAdmin = context.DbAdmin.FirstOrDefault(a => a.UserName == _admin.UserName);
                if (existingAdmin != null)
                {
                    MessageBox.Show("该用户名已存在，请使用其他用户名！");
                    return false;
                }
                
                // 检查用户名是否为空
                if (string.IsNullOrWhiteSpace(_admin.UserName))
                {
                    MessageBox.Show("用户名不能为空！");
                    return false;
                }
                
                context.DbAdmin.Add(_admin);
                context.SaveChanges();
                MessageBox.Show("管理员注册成功！");
                return true;
            }
            catch (Exception ex)
            {
                string errorMsg = $"注册失败：{ex.Message}\n\n";
                if (ex.InnerException != null)
                {
                    errorMsg += $"内部异常：{ex.InnerException.Message}\n\n";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMsg += $"更深层异常：{ex.InnerException.InnerException.Message}\n\n";
                    }
                }
                errorMsg += $"堆栈跟踪：\n{ex.StackTrace}";
                return false;
            }
        }

        //添加设备
        public bool AddDevice(Devices _device)
        {
            try
            {
                using var context = new DbDataContext();

                // 检查设备ID是否已存在
                var existingDevice = context.DbDevices.FirstOrDefault(a => a.Id == _device.Id);
                if (existingDevice != null)
                {
                    MessageBox.Show("该设备ID已存在，请使用其他ID！");
                    return false;
                }

                // 检查设备ID是否为空
                if (string.IsNullOrWhiteSpace(_device.Id))
                {
                    MessageBox.Show("设备ID不能为空！");
                    return false;
                }

                context.DbDevices.Add(_device);
                context.SaveChanges();
                MessageBox.Show("设备添加成功！");
                return true;
            }
            catch (Exception ex)
            {
                string errorMsg = $"添加设备失败：{ex.Message}\n\n";
                if (ex.InnerException != null)
                {
                    errorMsg += $"内部异常：{ex.InnerException.Message}\n\n";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMsg += $"更深层异常：{ex.InnerException.InnerException.Message}\n\n";
                    }
                }
                errorMsg += $"堆栈跟踪：\n{ex.StackTrace}";
                return false;
                //MessageBox.Show(errorMsg);
            }
        }

        //更新设备信息（简化版本）
        public bool UpdateDevice(Devices device)
        {
            try
            {
                using var context = new DbDataContext();
                var existDevice = context.DbDevices.Find(device.Id);
                if (existDevice != null)
                {
                    existDevice.Name = device.Name;
                    existDevice.Model = device.Model;
                    existDevice.InstallationDate = device.InstallationDate;
                    existDevice.Status = device.Status;
                    context.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                string errorMsg = $"更新设备失败：{ex.Message}\n\n";
                if (ex.InnerException != null)
                {
                    errorMsg += $"内部异常：{ex.InnerException.Message}\n\n";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMsg += $"更深层异常：{ex.InnerException.InnerException.Message}\n\n";
                    }
                }
                errorMsg += $"堆栈跟踪：\n{ex.StackTrace}";
                return false;
            }
        }

        //更新设备信息（原始版本，保留向后兼容）
        public bool UpdateDevice(Devices Olddevice, Devices NewDevice)
        {
            try
            {
                if(Olddevice.Id != NewDevice.Id)
                {
                    return false;
                }
                using var context = new DbDataContext();
                var existDevice = context.DbDevices.FindAsync(Olddevice.Id).Result;
                existDevice.Name = NewDevice.Name;
                existDevice.Model = NewDevice.Model;
                existDevice.InstallationDate = NewDevice.InstallationDate;
                existDevice.Status = NewDevice.Status;
                context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                string errorMsg = $"添加设备失败：{ex.Message}\n\n";
                if (ex.InnerException != null)
                {
                    errorMsg += $"内部异常：{ex.InnerException.Message}\n\n";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMsg += $"更深层异常：{ex.InnerException.InnerException.Message}\n\n";
                    }
                }
                errorMsg += $"堆栈跟踪：\n{ex.StackTrace}";
                return false;   
            }
        }

        //删除设备
        public bool DeleteDevice(Devices _device) 
        {
            try
            {
                using var context = new DbDataContext();
                var existDevice = context.DbDevices.FindAsync(_device.Id).Result;
                if (existDevice != null)
                {
                    context.DbDevices.Remove(existDevice);
                    context.SaveChanges();
                    //MessageBox.Show("设备删除成功！");
                    return true;
                }
                else
                {
                    //MessageBox.Show("未找到要删除的设备！");
                    return false;
                }
            }
            catch (Exception ex)
            {
                string errorMsg = $"删除设备失败：{ex.Message}\n\n";
                if (ex.InnerException != null)
                {
                    errorMsg += $"内部异常：{ex.InnerException.Message}\n\n";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMsg += $"更深层异常：{ex.InnerException.InnerException.Message}\n\n";
                    }
                }
                errorMsg += $"堆栈跟踪：\n{ex.StackTrace}";
                //MessageBox.Show(errorMsg);
                return false;
            }
        }

        //查找设备
        public List<Devices> SearchDevice(String KeyWord)
        {
            try
            {   //点击搜索，根据设备名和ID模糊查找
                using var context = new DbDataContext();
                var devices = context.DbDevices.Where(d => d.Name.Contains(KeyWord) || d.Id.Contains(KeyWord)).ToList();
                return devices;
            }
            catch (Exception ex) 
            {
                string errorMsg = $"加载设备失败：{ex.Message}\n\n";
                if (ex.InnerException != null)
                {
                    errorMsg += $"内部异常：{ex.InnerException.Message}\n\n";
                    if (ex.InnerException.InnerException != null)
                    {
                        errorMsg += $"更深层异常：{ex.InnerException.InnerException.Message}\n\n";
                    }
                }
                errorMsg += $"堆栈跟踪：\n{ex.StackTrace}";
                //MessageBox.Show(errorMsg);
                return new List<Devices>();
            }

           
        }

        //public (int SuccessCount, List<string> Errors) ImportStudentsFromFile(string filePath) { }


    }
}
