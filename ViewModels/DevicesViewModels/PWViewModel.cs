using LSI_CS_Controls.Production;
using Models.DevicesModel;

namespace ViewModels.DevicesViewModels
{
    public class PWViewModel : DevicesContext
    {
        public LSI_PowerMeter PW {  get; set; }
        public PWViewModel(LSI_PowerMeter pW,string header)
        {
            HeaderText = $"{header} - {ClosedText}";

            var freqCmd = new CommandItem("Установить частоту", ExecuteSetFrequency);
            freqCmd.Parameters.Add(new CommandParameter("Частота (МГц)", 1.0, typeof(double)));
            Commands.Add(freqCmd);

            var freqGetCmd = new CommandItem("Прочитать частоту", ExecuteGetFrequency);
            freqGetCmd.Parameters.Add(new CommandParameter("Частота (МГц)", 1.0, typeof(string)));
            Commands.Add(freqGetCmd);

            var ampldbCmd = new CommandItem("dBm", GetAmplDB);
            ampldbCmd.Parameters.Add(new CommandParameter("Амплитуда (dBm)", 0, typeof(string)));
            Commands.Add(ampldbCmd);

            var amplwcmd = new CommandItem("W", GetAmplW);
            amplwcmd.Parameters.Add(new CommandParameter("Мощность", 0, typeof(string)));
            Commands.Add(amplwcmd);
            PW = pW;
        }
        protected override async Task<bool> OpenPort_abstract()
        {
            double V0_RMS = PortItem is "USB0::33825::8198::CB5B4CD5::0::INSTR" ? 0.256d : 0.229d;
            PW = new LSI_PowerMeter(V0_RMS);
            return await PW.Connect(PortItem);
        }

        protected override async Task ClosePort_abstract()
        {
            await PW.DisConnect();
        }
        public override async Task<bool> IsOpened() => await PW.IsOpened();

        private void ExecuteSetFrequency(CommandItem cmd)
        {
            if (!PW.IsOpened().Result) // проверка, что устройство открыто
            {
                // Логируем ошибку или выбрасываем исключение
                LogerViewModel.Instance.Write("Устройство не подключено");
                return;
            }
            double freq = Convert.ToDouble(cmd.Parameters[0].Value);
            PW.Set_Freq(freq);
            LogerViewModel.Instance.Write($"Частота установлена: {freq} МГц");
        }
        private void ExecuteGetFrequency(CommandItem cmd)
        {
            if (!PW.IsOpened().Result) // проверка, что устройство открыто
            {
                // Логируем ошибку или выбрасываем исключение
                LogerViewModel.Instance.Write("Устройство не подключено");
                return;
            }
            string freq = PW.Get_Freq();
            cmd.Parameters[0].Value = freq;
        }
        private void GetAmplDB(CommandItem cmd)
        {
            if (!PW.IsOpened().Result) // проверка, что устройство открыто
            {
                // Логируем ошибку или выбрасываем исключение
                LogerViewModel.Instance.Write("Устройство не подключено");
                return;
            }
            PW.Set_Unit(0);
            string result = PW.Get_Power_Average();
            cmd.Parameters[0].Value = result;
        }
        private void GetAmplW(CommandItem cmd)
        {
            if (!PW.IsOpened().Result) // проверка, что устройство открыто
            {
                // Логируем ошибку или выбрасываем исключение
                LogerViewModel.Instance.Write("Устройство не подключено");
                return;
            }
            PW.Set_Unit(1);
            string result = PW.Get_Power_Average();
            cmd.Parameters[0].Value = result;
        }
    }
}
