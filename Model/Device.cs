using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace 工厂设备信息管理系统.Model
{
    public enum DeviceStatus
    {
        Running,
        Stopped,
        Scrapped,
        Maintenance
    }
    public class Devices
    {
        //设备：设备ID，设备名称，规格型号、安装日期，设备状态（运行中、停机、报废、维修中）
        [Key]
        public String Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Model { get; set; } = string.Empty;
        public DateTime InstallationDate { get; set; }
        public DeviceStatus Status { get; set; } = DeviceStatus.Running;

    }
}
