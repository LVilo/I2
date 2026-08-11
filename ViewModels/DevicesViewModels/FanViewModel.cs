using FAN_IO_Pad;
using Models.DevicesModel;

namespace ViewModels.DevicesViewModels
{
    public class FanViewModel : DevicesContext
    {
        public FanViewModel()
        {
            HeaderText = $"Fan - {ClosedText}";
        }
        protected override async Task<bool> OpenPort_abstract()
        {
            Devices.Fan = new FAN_IO();
            return await Devices.Fan.Connect(PortItem);
        }

        protected override async Task ClosePort_abstract()
        {
            await Devices.Fan.DisConnect();
        }
        public override bool IsOpened() => Devices.Fan.IsConnected;
    }
}
