using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace 工厂设备信息管理系统.Model
{
    public class Users
    {
        [Key]
        public String UserName {  get; set; } = "User";
        public String Password {  get; set; } = "Password";
    }
}
