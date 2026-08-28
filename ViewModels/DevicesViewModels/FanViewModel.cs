using FAN_IO_Pad;
using Models.DevicesModel;

namespace ViewModels.DevicesViewModels
{
    public class FanViewModel : DevicesContext
    {
        public FanViewModel()
        {
            HeaderText = $"Fan - {ClosedText}";

            var rfCmd = new CommandItem("Включить RF", ExecuteSetRF);
            rfCmd.Parameters.Add(new CommandParameter("Включено", true, typeof(bool)));
            Commands.Add(rfCmd);
        }
        protected override async Task<bool> OpenPort_abstract()
        {
            Devices.Fan = new FAN_IO();
           if( await Devices.Fan.Connect(PortItem))
            {
                Devices.Fan.Set_Fan(true);
                return true;
            }
           else { return false; }
        }

        protected override async Task ClosePort_abstract()
        {
            Devices.Fan.Set_Pin1(false);
            Devices.Fan.Set_Pin2(false);
            Devices.Fan.Set_Pin3(false);
            Devices.Fan.Set_Pin4(false);
            await Devices.Fan.DisConnect();
        }
        public override async Task<bool> IsOpened() => await Devices.Fan.IsOpened();

        private void ExecuteSetRF(CommandItem cmd)
        {
            if (!Devices.Fan.IsOpened().Result) return;
            bool enable = Convert.ToBoolean(cmd.Parameters[0].Value);
            Devices.Fan.Set_Pin1(enable);
            Devices.Fan.Set_Pin2(enable);
            Devices.Fan.Set_Pin3(enable);
            Devices.Fan.Set_Pin4(enable);
            LogerViewModel.Instance.Write($"Усилитель {(enable ? "включён" : "выключен")}");
        }

    }
}
