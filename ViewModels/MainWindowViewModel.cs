using I2_TIK.Models;
using I2_TIK.ViewModels;
using Models;
using Models.DevicesModel;
using ReactiveUI;
using ReactiveUI.Primitives;
using Service;
using System.Reflection;
using System.Windows.Media.Media3D;

namespace ViewModels
{
    public class MainWindowViewModel : ReactiveObject
    {
        public string Title { get; } = "АРМ I2 ТИК v:" + Version;
        public ReactiveCommand<RxVoid, RxVoid> ClearLogCommand { get;}
        public static DevicesViewModel DevicesViewModel { get; } = new DevicesViewModel();
        public static LiveChartViewModel LiveChartViewModel { get; } = new LiveChartViewModel();
        public LogerViewModel LogerViewModel { get; } = LogerViewModel.Instance;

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
        public MainWindowViewModel()
        {
            ClearLogCommand = ReactiveCommand.CreateFromTask(LogerViewModel.ClearLog);
        }
        public static async Task Closing()
        {
            await LogerViewModel.Instance.Write("Приложение закрывается");
            PortsStorage.Save();
            ConfigStorage.Save();
            await DevicesViewModel.SG.ClosePort();
            await DevicesViewModel.PW1.ClosePort();
            await DevicesViewModel.PW2.ClosePort();
            await DevicesViewModel.Fan.ClosePort();
        }
    }
}
