using LSI_CS_Controls.Production;
using Models.DevicesModel;

namespace ViewModels.DevicesViewModels
{
    public class SGViewModel : DevicesContext
    {
        public SGViewModel()
        {
            HeaderText = $"SG - {ClosedText}";
        }
        protected override async Task<bool> OpenPort_abstract()
        {
            Devices.SG = new LSI_SG_Base();
            return await Devices.SG.Connect(PortItem);
        }

        protected override async Task ClosePort_abstract()
        {
            await Devices.SG.DisConnect();
        }
        public override bool IsOpened() => Devices.SG.IsConnected;
    }
}
