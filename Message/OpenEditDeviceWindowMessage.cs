using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace 工厂设备信息管理系统.Message
{
    public  class OpenEditDeviceWindowMessage : ValueChangedMessage<string>
    {
        public OpenEditDeviceWindowMessage(string OpenEditWindow) :base(OpenEditWindow) { }
    }
}
