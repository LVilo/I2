using I2_TIK.Models;
using Models;
using Models.DevicesModel;
using ReactiveUI;
using ReactiveUI.Primitives;
using Service;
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
            OpenPorts();
        }
        public void OpenPorts()
        {
            try
            {
                if(string.IsNullOrEmpty(SG.PortItem)) SG.PortItem = "ASRL1::INSTR";
                if (string.IsNullOrEmpty(PW1.PortItem)) PW1.PortItem = "USB0::33825::8198::CB5B4CD5::0::INSTR";
                if (string.IsNullOrEmpty(PW2.PortItem)) PW2.PortItem = "USB0::33825::8198::5C591FF1::0::INSTR";
                if (string.IsNullOrEmpty(Fan.PortItem)) Fan.PortItem = "ASRL2::INSTR";

                SG.OpenPort();
                PW1.OpenPort();
                PW2.OpenPort();
                Fan.OpenPort();
            }
            catch (Exception ex)
            {
                Dialog.ShowMessage(ex.Message);
            }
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

