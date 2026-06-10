
using System;
using System.Collections.Generic;
using System.Text;
using 储能集装箱电池仓数据监测系统.Model;

namespace 储能集装箱电池仓数据监测系统.Interface
{
    public interface ISQLiteService
    {
        public void Login(User _user);
        public void Regist(User _user);
    }
}
