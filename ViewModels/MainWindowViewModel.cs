using Models.DevicesModel;
using ReactiveUI;
using ReactiveUI.Primitives;
using Service;
using System.Reflection;

namespace ViewModels
{
    public class MainWindowViewModel : ReactiveObject
    {
        public string Title { get; } = "АРМ I2 ТИК v:" + Version;
        public ReactiveCommand<RxVoid, RxVoid> UpdatePortsCommand { get; }
        public static DevicesViewModel DevicesViewModel { get; } = new DevicesViewModel();
        public static string Version
        {
            get
            {
                string version = Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>().InformationalVersion;
                int index = version.IndexOf('+');
                if (index is not -1) return version[..index];
                else return version;
            }
        }
    }
}
