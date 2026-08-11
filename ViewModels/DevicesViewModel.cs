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
        public static PWViewModel PW { get; set; } = new PWViewModel();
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
                PW.Ports = ports;
                Fan.Ports = ports;
            }
            catch (Exception ex)
            {
                await LogerViewModel.Instance.Write(ex.Message);
            }
        }

    }
}

