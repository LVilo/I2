using LSI_CS_Controls.Production;
using Models.DevicesModel;

namespace ViewModels.DevicesViewModels
{
    public class PWViewModel : DevicesContext
    {
        public PWViewModel()
        {
            HeaderText = $"PW - {ClosedText}";
        }
        protected override async Task<bool> OpenPort_abstract()
        {
            Devices.PW = new LSI_PowerMeter();
            return await Devices.PW.Connect(PortItem);
        }

        protected override async Task ClosePort_abstract()
        {
            await Devices.PW.DisConnect();
        }
        public override bool IsOpened() => Devices.PW.IsConnected;
    }
}
