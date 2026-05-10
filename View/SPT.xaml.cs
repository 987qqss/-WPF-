using System.Collections.Generic;
using System.Windows.Controls;

namespace 工厂设备信息管理系统.View
{
    public partial class SPT : UserControl
    {
        public SPT()
        {
            InitializeComponent();

            // 填充静态演示数据
            var logs = new List<SystemLog>
            {
                new SystemLog { Time = "2025-07-01 08:00:00", EventType = "信息", Source = "系统启动", Description = "工控管理系统启动完成" },
                new SystemLog { Time = "2025-07-01 08:05:12", EventType = "信息", Source = "设备注册", Description = "新设备 'CNC-05' 已注册" },
                new SystemLog { Time = "2025-07-01 09:12:33", EventType = "警告", Source = "温度监控", Description = "主轴电机温度超过阈值 85°C" },
                new SystemLog { Time = "2025-07-01 10:30:00", EventType = "错误", Source = "数据库", Description = "数据库连接超时，已重连" },
                new SystemLog { Time = "2025-07-01 11:00:00", EventType = "信息", Source = "用户操作", Description = "管理员 admin 登录系统" }
            };

            // 将日志赋值给 DataGrid
            if (FindName("dgLogs") is DataGrid dg)
                dg.ItemsSource = logs;
        }
    }

    // 临时数据类
    public class SystemLog
    {
        public string Time { get; set; }
        public string EventType { get; set; }
        public string Source { get; set; }
        public string Description { get; set; }
    }
}