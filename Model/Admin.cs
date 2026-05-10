using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace 工厂设备信息管理系统.Model
{
    public class Admins
    {
        [Key]
        public string UserName { get; set; } = "Admin";
        public string Password { get; set; } = "Password";
    }
}
