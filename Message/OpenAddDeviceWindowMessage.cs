using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace 工厂设备信息管理系统.Message
{
    public class OpenAddDeviceWindowMessage : ValueChangedMessage<string>
    {
        public OpenAddDeviceWindowMessage(string OpenAddWindow) : base(OpenAddWindow) { }


    }
}
