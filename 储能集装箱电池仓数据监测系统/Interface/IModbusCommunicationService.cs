using System;
using System.Collections.Generic;
using System.Text;
using 储能集装箱电池仓数据监测系统.Model;

namespace 储能集装箱电池仓数据监测系统.Interface
{
    public interface IModbusCommunicationService
    {
        public void Start(CancellationToken appShutdownToken);
        public void Stop();

        public  Task ReadProducer(CancellationToken ct);
        public Task ReadConsumer(CancellationToken ct);
        public Task WriteProducer(ModbusWriteCommand command, CancellationToken ct);
        public  Task WriteConsumer(CancellationToken ct);

    }
}
