using Desktop;
using System.Configuration;
using System.Data;
using System.Windows;

namespace I2_TIK
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        public App()
        {
            try
            {
                OS system = OS.Detect();
                system.CheckDrivers();
            }
            catch (Exception ex)
            {
                OS.MessageBox(IntPtr.Zero, ex.Message, "Ошибка", 0x00000010 | 0x00000000);
            }
        }
    }
}
