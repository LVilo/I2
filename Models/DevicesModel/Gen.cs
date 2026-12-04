//using LSI_CS_Assembly.VISA;
//using PortsWork;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Security.Policy;
//using System.Text;
//using System.Threading.Tasks;

//namespace I2_TIK.Models.DevicesModel
//{
//    public class Gen : BaseDevice
//    {
//        private int attempt = 10;
//        private const double MaxAmpl = 13;
//        private const string Password = "ABCD";//легкий локальный пароль, для небольшой защиты оборудования(чтобы не превысили усиление для генератора и не сожгли измерители мощности)
//        public const double MaxPresetAmpitude = -10;
//        private double _MaxAmpitude = MaxPresetAmpitude;

//        public double MaxAmpitude
//        { 
//            get => _MaxAmpitude;
//            private set
//            {
//                if(value > MaxAmpl) value = MaxAmpl;
//                _MaxAmpitude = value;
//            }
//        }
//        public async Task SetMaxAmlitude(double maxAmplitude,string password)
//        {
//            if(maxAmplitude > MaxPresetAmpitude && password != Password) throw new Exception("Неверный пароль");
//            MaxAmpitude = maxAmplitude;
//        }
//        public virtual async Task VISA_USER_Set_Freq(double xxMHz)
//        {
//            string text = "OUT:FREQ ";
//            text += xxMHz.ToString("").Replace(',', '.');
//            text += "\n";
//            for (int i = 0; i < attempt; i++)
//            {
//                string result = await ReadMesage(text);
//                if (result.Replace("\n", "") is "Succeed") return;
//            }
//            throw new Exception("Не удалось выставить частоту");
//        }

//        public virtual async Task<string> VISA_USER_Get_Freq()
//        {
//            string result = await ReadMesage("OUT:FREQ?\n");
//            //VISA_TM.Printf(m_Ins_Handle, );
//            //string text = VISA_TM.Scanf(m_Ins_Handle);
//            return result.Replace("\n", "");
//        }

//        public virtual async Task VISA_USER_Set_Amplitude(double xxdBm)
//        {
//            if(xxdBm > MaxAmpitude) xxdBm = MaxAmpitude;
//            string text = "OUT:AMPL ";
//            text += xxdBm.ToString("N2").Replace(',', '.');
//            text += "\n";
//            for (int i = 0; i < attempt; i++)
//            {
//                string result = await ReadMesage(text);
//                if (result.Replace("\n", "") is "Succeed") return;
//            }
//            throw new Exception("Не удалось выставить амплитуду");
//        }

//        public virtual async  Task<string> VISA_USER_Get_Amplitude()
//        {
//            string cmd = "OUT:AMPL?\n";
//            string result = await ReadMesage(cmd);
//            return result.Replace("\n", "");
//        }
//        public async Task<double> VISA_USER_Get_Amplitude_Value()
//        {
//            string text = await VISA_USER_Get_Amplitude();
//            return Convert.ToDouble(text.Replace('.', ','));
//        }
//        public virtual async Task<string> VISA_USER_Set_RF_En(bool en)
//        {
//            string cmd = ((!en) ? "OUT:RF 0\n" : "OUT:RF 1\n");
//            string result = await ReadMesage(cmd);
//            return result.Replace("\n", "");
//        }

//        public virtual async Task<string> VISA_USER_Get_RF_En()
//        {
//            string cmd = "OUT:RF?\n";
//            string result = await ReadMesage(cmd);
//            return result.Replace("\n", "");
//        }
//    }
//}
