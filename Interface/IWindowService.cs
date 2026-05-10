using 工厂设备信息管理系统.Model;

namespace 工厂设备信息管理系统.Interface
{
    public interface IWindowService
    {
        void OpenWindow();
        void OpenWindow(Devices device);
        void CloseWindow();
    }
}
