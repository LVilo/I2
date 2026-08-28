using LSI_CS_Controls.Production;
using Models.DevicesModel;
using ReactiveUI.Primitives;
using System.Windows.Documents;
using System.Windows.Interop;

namespace ViewModels.DevicesViewModels
{
    public class SGViewModel : DevicesContext
    {
        public SGViewModel()
        {
            HeaderText = $"SG - {ClosedText}";

            var freqvisaCmd = new CommandItem("Установить частоту Visa", ExecuteSetVisaFrequency);
            freqvisaCmd.Parameters.Add(new CommandParameter("Частота (МГц)", 1.0, typeof(double)));
            Commands.Add(freqvisaCmd);

            var freqgetvisaCmd = new CommandItem("Прочитать частоту Visa", ExecuteGetVisaFrequency);
            freqgetvisaCmd.Parameters.Add(new CommandParameter("Частота (МГц)", "", typeof(string)));
            Commands.Add(freqgetvisaCmd);

            var powerCmd = new CommandItem("Установить мощность", ExecuteSetPower);
            powerCmd.Parameters.Add(new CommandParameter("Мощность (дБм)", -40.0, typeof(double)));
            Commands.Add(powerCmd);

            var powergetCmd = new CommandItem("Прочитать мощность", ExecuteGetPower);
            powergetCmd.Parameters.Add(new CommandParameter("Мощность (дБм)", "", typeof(string)));
            Commands.Add(powergetCmd);

            var rfCmd = new CommandItem("Режим выхода", ExecuteSetRF);
            rfCmd.Parameters.Add(new CommandParameter("Режим", false, typeof(bool)));
            Commands.Add(rfCmd);

            var rfgetCmd = new CommandItem("Включить RF", ExecuteGetRF);
            rfgetCmd.Parameters.Add(new CommandParameter("Включено", "", typeof(string)));
            Commands.Add(rfgetCmd);

            var modeCmd = new CommandItem("Режим Волны", SetMode);
            modeCmd.Parameters.Add(new CommandParameter("Тип", 0, typeof(int)));
            Commands.Add(modeCmd);

            var modulatePulsCmd = new CommandItem("Режим модуляции Puls", SetModulatePuls);
            modulatePulsCmd.Parameters.Add(new CommandParameter("Ширина", 10000, typeof(double)));
            modulatePulsCmd.Parameters.Add(new CommandParameter("Цикл", 20000, typeof(double)));
            Commands.Add(modulatePulsCmd);

            var modulateAMCmd = new CommandItem("Режим модуляции AM", SetModulateAM);
            modulateAMCmd.Parameters.Add(new CommandParameter("Форма модуляции", 0, typeof(int)));
            modulateAMCmd.Parameters.Add(new CommandParameter("Глубина модуляции", 50, typeof(double)));
            modulateAMCmd.Parameters.Add(new CommandParameter("Частота модуляции", 1250, typeof(int)));
            Commands.Add(modulateAMCmd);

            var modulateFMCmd = new CommandItem("Режим модуляции FM", SetModulateFM);
            modulateFMCmd.Parameters.Add(new CommandParameter("Форма модуляции", 0, typeof(int)));
            modulateFMCmd.Parameters.Add(new CommandParameter("Макс. девиация частоты", 10000, typeof(double)));
            modulateFMCmd.Parameters.Add(new CommandParameter("Частота модуляции", 1250, typeof(int)));
            Commands.Add(modulateFMCmd);

            var modulatePMCmd = new CommandItem("Режим модуляции PM", SetModulatePM);
            modulatePMCmd.Parameters.Add(new CommandParameter("Фазовый сдвиг", 180, typeof(double)));
            modulatePMCmd.Parameters.Add(new CommandParameter("Частота модуляции", 1.25, typeof(double)));
            Commands.Add(modulatePMCmd);
        }
        protected override async Task<bool> OpenPort_abstract()
        {
            //Devices.SG = new LSI_SG_Base();
            //return await Devices.SG.Connect(PortItem);
            Devices.SG = new LSI_SG_Base();
            return await Devices.SG.Connect(PortItem);
        }

        protected override async Task ClosePort_abstract()
        {
            //Devices.SG.VISA_USER_Set_RF_En(false);
            //Devices.SG.VISA_USER_Set_ExternRef_En(false);
            //await Devices.SG.DisConnect();
            Devices.SG.VISA_USER_Set_RF_En(false);
            await Devices.SG.DisConnect();
        }
        public override async Task<bool> IsOpened() => await Devices.SG.IsOpened();

        private async void ExecuteSetVisaFrequency(CommandItem cmd)
        {
            if (!await Devices.SG.IsOpened()) // проверка, что устройство открыто
            {
                // Логируем ошибку или выбрасываем исключение
                LogerViewModel.Instance.Write("Устройство не подключено");
                return;
            }
            double freq = Convert.ToDouble(cmd.Parameters[0].Value);
            Devices.SG.VISA_USER_Set_Freq(freq);
            LogerViewModel.Instance.Write($"Частота установлена: {freq} МГц");
        }
        private async void ExecuteGetVisaFrequency(CommandItem cmd)
        {
            if (!await Devices.SG.IsOpened()) // проверка, что устройство открыто
            {
                // Логируем ошибку или выбрасываем исключение
                LogerViewModel.Instance.Write("Устройство не подключено");
                return;
            }
            string result =  Devices.SG.VISA_USER_Get_Freq();
            cmd.Parameters[0].Value = result;
            LogerViewModel.Instance.Write($"Частота установлена: {result} МГц");
        }
        private async void ExecuteSetPower(CommandItem cmd)
        {
            if (!await Devices.SG.IsOpened()) return;
            double power = Convert.ToDouble(cmd.Parameters[0].Value);
            Devices.SG.VISA_USER_Set_Amplitude(power);
            LogerViewModel.Instance.Write($"Мощность установлена: {power} дБм");
        }
        private async void ExecuteGetPower(CommandItem cmd)
        {
            if (!await Devices.SG.IsOpened()) return;
            string power = Devices.SG.VISA_USER_Get_Amplitude();
            cmd.Parameters[0].Value = power;
            LogerViewModel.Instance.Write($"Мощность установлена: {power} дБм");
        }
        private async void ExecuteSetRF(CommandItem cmd)
        {
            if (!await Devices.SG.IsOpened()) return;
            bool enable = Convert.ToBoolean(cmd.Parameters[0].Value);
            Devices.SG.VISA_USER_Set_RF_En(enable);
            LogerViewModel.Instance.Write($"RF {(enable ? "включён" : "выключен")}");
        }
        private async void ExecuteGetRF(CommandItem cmd)
        {
            if (!await Devices.SG.IsOpened()) return;
            string enable = Devices.SG.VISA_USER_Get_RF_En();
            cmd.Parameters[0].Value = enable;
            LogerViewModel.Instance.Write($"RF {enable}");
        }
        private async void SetMode(CommandItem cmd)
        {
            if (!await Devices.SG.IsOpened()) return;
            int type = Convert.ToInt32(cmd.Parameters[0].Value);
            Devices.SG.VISA_USER_Set_ModulateType(type);
            LogerViewModel.Instance.Write($"Установлен тип {type}");
        }
        public void ConvFreqToRateAndSpeed(double freq, out ushort rate, out ushort speed)
        {
            freq = 0.004 * freq;
            if (1.0 / freq > 1.0 && 1.0 / freq < 65535.0)
            {
                speed = 0;
                rate = Convert.ToUInt16(1.0 / freq);
            }
            else if (2.0 / freq > 1.0 && 2.0 / freq < 65535.0)
            {
                speed = 1;
                rate = Convert.ToUInt16(2.0 / freq);
            }
            else if (5.0 / freq > 1.0 && 5.0 / freq < 65535.0)
            {
                speed = 2;
                rate = Convert.ToUInt16(5.0 / freq);
            }
            else if (10.0 / freq > 1.0 && 10.0 / freq < 65535.0)
            {
                speed = 3;
                rate = Convert.ToUInt16(10.0 / freq);
            }
            else if (20.0 / freq > 1.0 && 20.0 / freq < 65535.0)
            {
                speed = 4;
                rate = Convert.ToUInt16(20.0 / freq);
            }
            else if (50.0 / freq > 1.0 && 50.0 / freq < 65535.0)
            {
                speed = 5;
                rate = Convert.ToUInt16(50.0 / freq);
            }
            else
            {
                speed = 6;
                rate = Convert.ToUInt16(100.0 / freq);
            }
        }
        private async void SetModulatePuls(CommandItem cmd)
        {
            if (!await Devices.SG.IsOpened()) return;
            double result = Convert.ToDouble(cmd.Parameters[0].Value);
            double result2 = Convert.ToDouble(cmd.Parameters[1].Value);

            if (result > result2)
            {
                result = result2;
            }
            else if (result2 > 1000.0 * result)
            {
                result = result2 / 1000.0;
            }
            int num = Convert.ToInt32(1000.0 * result);
            int num2 = Convert.ToInt32(1000.0 * result2);
            ushort num3 = Convert.ToUInt16(num2 / 4000 + 1);
            ushort rate = Convert.ToUInt16(num2 / 4 / num3);
            ushort depth = Convert.ToUInt16(num / 4 / num3);

            Devices.SG.VISA_USER_Set_ModulateType(1);
            Devices.SG.VISA_USER_Set_ModulateParamater(0, depth, rate, num3);
            LogerViewModel.Instance.Write($"установлен тип Puls c с параметрами модуляции {0} {result}us {result2}us");
        }
        private async void SetModulateAM(CommandItem cmd)
        {
            if (!await Devices.SG.IsOpened()) return;
            int typemodul = Convert.ToInt32(cmd.Parameters[0].Value);
            double depthd = Convert.ToDouble(cmd.Parameters[1].Value);
            double freq = Convert.ToInt32(cmd.Parameters[2].Value);

            ushort depth = Convert.ToUInt16(100.0 * depthd);

            ConvFreqToRateAndSpeed(freq, out ushort rate, out ushort speed);

            Devices.SG.VISA_USER_Set_ModulateType(2);
            Devices.SG.VISA_USER_Set_ModulateParamater(typemodul, depth, rate, speed);
            LogerViewModel.Instance.Write($"установлен тип AM c с параметрами модуляции {typemodul} {depth}% {freq}кГц");
        }
        private async void SetModulateFM(CommandItem cmd)
        {
            if (!await Devices.SG.IsOpened()) return;
            int typemodul = Convert.ToInt32(cmd.Parameters[0].Value);
            double depthd = Convert.ToDouble(cmd.Parameters[1].Value);
            double freq = Convert.ToInt32(cmd.Parameters[2].Value);

            ushort depth = Convert.ToUInt16(depthd * 5.0);

            ConvFreqToRateAndSpeed(freq, out ushort rate, out ushort speed);

            Devices.SG.VISA_USER_Set_ModulateType(3);
            Devices.SG.VISA_USER_Set_ModulateParamater(typemodul, depth, rate, speed);
            LogerViewModel.Instance.Write($"установлен тип FM c с параметрами модуляции {typemodul} {depth}% {freq}кГц");
        }
        private async void SetModulatePM(CommandItem cmd)
        {
            if (!await Devices.SG.IsOpened()) return;
            double depthd = Convert.ToDouble(cmd.Parameters[0].Value);
            double freq = Convert.ToDouble(cmd.Parameters[1].Value);

            ushort depth = Convert.ToUInt16(depthd / 0.036);

            ConvFreqToRateAndSpeed(freq, out ushort rate, out ushort speed);

            Devices.SG.VISA_USER_Set_ModulateType(4);
            Devices.SG.VISA_USER_Set_ModulateParamater(0, depth, rate, speed);
            LogerViewModel.Instance.Write($"установлен тип PM c с параметрами модуляции {depth}% {freq}кГц");
        }
    }
}
