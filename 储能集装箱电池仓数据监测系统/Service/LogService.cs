using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using 储能集装箱电池仓数据监测系统.Model;

namespace 储能集装箱电池仓数据监测系统.Service
{
    public static class LogService
    {
        //全局实例化一个OperationLog类型的集合Logs，并且带通知属性
        public static ObservableCollection<OperationLog>Logs{ get; } = new ObservableCollection<OperationLog>();

        //全局添加日志的方法
        public static void AddLog(string content)
        {
            if(UserSession.IsLogin)//如果用户登录了添加日志
            Logs.Add(new OperationLog
            {
                OperatorName = UserSession.CurrentUser?.UserName ?? "未登录用户",//如果添加的用户名为空就返回“未登录”用户

                OperationContent = content,//日志内容

                OperationDate = DateTime.Now
            });
        }
    }
}
