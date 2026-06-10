using CommunityToolkit.Mvvm.Messaging.Messages;
using System;
using System.Collections.Generic;
using System.Text;

namespace 储能集装箱电池仓数据监测系统.Message
{
    class OpenWindowMessage:ValueChangedMessage<string>
    {
        public OpenWindowMessage(string window) :base(window) { }
    }

    class CloseWindowMessage : ValueChangedMessage<string>
    {
        public CloseWindowMessage(string window) : base(window) { }
    }
}
