using I2_TIK.Models;
using Models;
using Models.DevicesModel;
using ReactiveUI;
using ReactiveUI.Primitives;
using ViewModels.DevicesViewModels;

namespace ViewModels
{
    public partial class DevicesViewModel : ViewModelBase
    {
        public ReactiveCommand<RxVoid, RxVoid> UpdatesPortsCommand { get; set; }

        public static SGViewModel SG { get; set; } = new SGViewModel();
        public static PWViewModel PW1 { get; set; } = new PWViewModel(Devices.PW1,"PW1");
        public static PWViewModel PW2 { get; set; } = new PWViewModel(Devices.PW2, "PW2");
        public static FanViewModel Fan { get; set; } = new FanViewModel();

        public DevicesViewModel()
        {
            UpdatesPortsCommand = ReactiveCommand.CreateFromTask(UpdatesPorts);
            PortsStorage.Load();
            UpdatesPorts().Wait();
        }
        public async Task UpdatesPorts()
        {
            try
            {
                string[] ports = await Devices.GetAllPorts();
                SG.Ports = ports;
                PW1.Ports = ports;
                PW2.Ports = ports;
                Fan.Ports = ports;
            }
            catch (Exception ex)
            {
                await LogerViewModel.Instance.Write(ex.Message);
            }
        }

    }
}

