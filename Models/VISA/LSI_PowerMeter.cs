using I2_TIK.ViewModels;
using LSI_CS_Assembly.VISA;
using System;
using System.Globalization;

namespace LSI_CS_Controls.Production
{
	public class LSI_PowerMeter : LSI_Power_Meter_Base
	{
		int attempt = 10;
        public double V0_RMS { get; private set; }

		public void SetV0(double V0_RMS)
		{
            this.V0_RMS = V0_RMS;
        }
        public LSI_PowerMeter(double V0_RMS)
		{
			SetV0(V0_RMS);
        }
		public double GetV_RMS()
		{
			double dBm = Get_dBm();
		    return Math.Round(V0_RMS * Math.Pow(10d, Convert.ToDouble(dBm) / 20.0d), 6);
        }
		public double ConvertToRMS(double dBm)
		{
            return V0_RMS * Math.Pow(10d, Convert.ToDouble(dBm) / 20.0d);
        }
        public double GetV_PP()
        {
            double dBm = Get_dBm();
            double RMS = ConvertToRMS(dBm);
            return Math.Round(RMS * 2 * Math.Sqrt(2), 6);
        }
        public double GetV_A()
        {
            double dBm = Get_dBm();
            double RMS = ConvertToRMS(dBm);
            return Math.Round(RMS * Math.Sqrt(2), 6);
        }
        public double GetP()
        {
            double dBm = Get_dBm();
            double RMS = ConvertToRMS(dBm);
            return Math.Round(Math.Pow(RMS,2) / 50d, 6);
        }
        public bool Set_Work_Mode(int mode)
		{
			bool setter = false;
			for (int i = 0; i < attempt; i++)
			{
				if (mode == 1)
				{
					setter = Dev_Set("MODE PULS") == "Succeed\n";
				}
				else setter = Dev_Set("MODE AVG") == "Succeed\n";
				if (setter) return true;
			}
			throw new Exception("Не удалось выставить частоту");
		}

		public string Get_Work_Mode()
		{
			return Dev_Set("MODE?\n").Replace("\n", "");
		}

		public bool Set_Freq(double f)
		{
			for(int i = 0; i<attempt;i++)
			{
                VISA_TM.Printf(m_Ins_Handle, $"FREQ {f}\n".Replace(',', '.'));
				if (VISA_TM.Scanf(m_Ins_Handle).Contains("Succeed")) return true;
				Thread.Sleep(20);
            }
			throw new Exception("Не удалось выставить частоту");
		}

		public string Get_Freq()
		{
			VISA_TM.Printf(m_Ins_Handle, "FREQ?\n");
			string text = VISA_TM.Scanf(m_Ins_Handle);
			return text.Replace("\n", "");
		}

		public bool Set_Unit(int idx)
		{
			for (int i = 0; i < attempt; i++)
			{
				if (idx == 0)
				{
					VISA_TM.Printf(m_Ins_Handle, "UNIT DBM\n");
				}
				else
				{
					VISA_TM.Printf(m_Ins_Handle, "UNIT WATT\n");
				}
				if (VISA_TM.Scanf(m_Ins_Handle) == "Succeed\n") return true;
			}
			throw new Exception("Не удалось выставить Unit");
		}

		public string Get_Unit()
		{
			VISA_TM.Printf(m_Ins_Handle, "UNIT?\n");
			string text = VISA_TM.Scanf(m_Ins_Handle);
			return text.Replace("\n", "");
		}
		public double Get_dBm()
		{
			Set_Unit(0);
			return Get_Power_Average_Value();
		}
        public double Get_W()
        {
            Set_Unit(1);
            return Get_Power_Average_Value();
        }
        public string Get_Power_Average()
		{
			if (!IsConnected)
			{
				return "Fail";
			}
			VISA_TM.Printf(m_Ins_Handle, "FETCH?\n");
			string text = VISA_TM.Scanf(m_Ins_Handle);
			if (text == "")
			{
				return "Fail";
			}
			return text.Replace("\n", "");
		}

		public double Get_Power_Average_Value()
		{
			if (!IsConnected)
			{
				return -999.0;
			}
			VISA_TM.Printf(m_Ins_Handle, "FETCH?\n");
			string text = VISA_TM.Scanf(m_Ins_Handle);
			switch (text)
			{
			case "":
				return -70.0;
			case "Too High\n":
				return 999.0;
			case "Too Low\n":
				return -999.0;
			default:
			{
				if (text.Contains(" dBm"))
				{
					text = text.Replace(" dBm", "");
				}
				if (text.Contains(" dBmV"))
				{
					text = text.Replace(" dBmV", "");
				}
				if (text.Contains(" dBuV"))
				{
					text = text.Replace(" dBuV", "");
				}
				if (text.Contains(" mW"))
				{
					text = text.Replace(" mW", "");
				}
				if (text.Contains(" uW"))
				{
					text = text.Replace(" uW", "");
				}
				if (text.Contains(" nW"))
				{
					text = text.Replace(" nW", "");
				}
				if (text.Contains(" pW"))
				{
					text = text.Replace(" pW", "");
				}
				//double result = -15.0;
				return Convert.ToDouble(text.Replace('.',',').Replace("\n",""), new CultureInfo("ru-RU"));
			}
			}
		}

		public bool Set_Average(int t)
		{
			if (t > 100000 || t <= 1)
			{
				return false;
			}
			VISA_TM.Printf(m_Ins_Handle, "AVG " + t + "\n");
			return VISA_TM.Scanf(m_Ins_Handle) == "Succeed\n";
		}

		public string Get_Average()
		{
			VISA_TM.Printf(m_Ins_Handle, "AVG?\n");
			string text = VISA_TM.Scanf(m_Ins_Handle);
			return text.Replace("\n", "");
		}

		public uint[] Get_Watt_Wave()
		{
			byte[] array = new byte[BUF_MAX_LEN];
			byte[] array2 = new byte[BUF_MAX_LEN * 100];
			int num = 0;
			while (true)
			{
				bool flag = true;
				VISA_TM.Printf(m_Ins_Handle, "WAVE:WATT?\n");
				int num2 = VISA_TM.Visa_Read(m_Ins_Handle, array, BUF_MAX_LEN);
				if (num2 < 4)
				{
					break;
				}
				Array.Copy(array, 0, array2, num, num2);
				num += num2;
			}
			if (num <= 4)
			{
				return null;
			}
			uint[] array3 = new uint[num / 4];
			for (int i = 0; i < num / 4; i++)
			{
				array3[i] = BitConverter.ToUInt32(array2, i * 4);
			}
			return array3;
		}

		public double[] Get_dBm_Wave()
		{
			byte[] array = new byte[BUF_MAX_LEN];
			byte[] array2 = new byte[BUF_MAX_LEN * 100];
			int num = 0;
			while (true)
			{
				bool flag = true;
				VISA_TM.Printf(m_Ins_Handle, "WAVE:DBM?\n");
				int num2 = VISA_TM.Visa_Read(m_Ins_Handle, array, BUF_MAX_LEN);
				if (num2 < 2)
				{
					break;
				}
				Array.Copy(array, 0, array2, num, num2);
				num += num2;
			}
			if (num < 2)
			{
				return null;
			}
			double[] array3 = new double[num / 2];
			for (int i = 0; i < num / 2; i++)
			{
				array3[i] = (double)BitConverter.ToInt16(array2, i * 2) / 100.0;
			}
			return array3;
		}

		public bool Get_Peak_Statu()
		{
			return Dev_Set("PSTA?\n") == "DONE\n";
		}

		public Instrument_PM_Agilent_E4416A_Peak_Paramater[] Get_Peak()
		{
			VISA_TM.Printf(m_Ins_Handle, "PEAK?\n");
			byte[] array = new byte[640];
			int num = VISA_TM.Visa_Read(m_Ins_Handle, array, 640);
			Instrument_PM_Agilent_E4416A_Peak_Paramater[] result = null;
			if (num != 72)
			{
				return result;
			}
			result = new Instrument_PM_Agilent_E4416A_Peak_Paramater[1];
			result[0].Pow_Max = BitConverter.ToInt16(array, 0);
			result[0].Pow_Min = BitConverter.ToInt16(array, 2);
			result[0].Pow_Average = BitConverter.ToInt16(array, 4);
			result[0].Pow_Top = BitConverter.ToInt16(array, 6);
			result[0].Pow_Base = BitConverter.ToInt16(array, 8);
			result[0].Width = BitConverter.ToUInt32(array, 12);
			result[0].Petiod = BitConverter.ToUInt32(array, 16);
			result[0].Puls.rise0 = BitConverter.ToUInt32(array, 20);
			result[0].Puls.rise1 = BitConverter.ToUInt32(array, 24);
			result[0].Puls.fall = BitConverter.ToUInt32(array, 28);
			result[0].Puls.top_len = BitConverter.ToUInt32(array, 32);
			result[0].Puls.base_len = BitConverter.ToUInt32(array, 36);
			result[0].Puls_Ex.rise0_begin = BitConverter.ToUInt32(array, 40);
			result[0].Puls_Ex.rise0_end = BitConverter.ToUInt32(array, 44);
			result[0].Puls_Ex.fall_begin = BitConverter.ToUInt32(array, 48);
			result[0].Puls_Ex.fall_end = BitConverter.ToUInt32(array, 52);
			result[0].Puls_Ex.rise1_begin = BitConverter.ToUInt32(array, 56);
			result[0].Puls_Ex.rise_len = BitConverter.ToUInt32(array, 60);
			result[0].Puls_Ex.fall_len = BitConverter.ToUInt32(array, 64);
			result[0].Status = array[68];
			return result;
		}

		public bool Set_Disp_Window_Len(int len)
		{
			VISA_TM.Printf(m_Ins_Handle, "WAVE:WIN " + len + "\n");
			return VISA_TM.Scanf(m_Ins_Handle) == "Succeed\n";
		}

		public string Get_Disp_Window_Len()
		{
			string text = Dev_Set("WAVE:WIN?\n");
			return text.Replace("\n", "");
		}

		public bool Set_Trig_Type(int type)
		{
			switch (type)
			{
			case 0:
				return Dev_Set("TRIG:TYPE FREE") == "Succeed\n";
			case 1:
				return Dev_Set("TRIG:TYPE INTE") == "Succeed\n";
			case 2:
				return Dev_Set("TRIG:TYPE EXTE") == "Succeed\n";
			default:
				return false;
			}
		}

		public string Get_Trig_Type()
		{
			return Dev_Set("TRIG:TYPE?\n").Replace("\n", "");
		}

		public bool Set_Extern_Trig_Edge(bool pose)
		{
			if (pose)
			{
				return Dev_Set("TRIG:EDGE RISE") == "Succeed\n";
			}
			return Dev_Set("TRIG:EDGE FALL") == "Succeed\n";
		}

		public string Get_Extern_Trig_Edge()
		{
			string text = Dev_Set("TRIG:EDGE?\n");
			return text.Replace("\n", "");
		}

		public bool Set_Pick_Mode(int mode)
		{
			switch (mode)
			{
			case 0:
				return Dev_Set("TRIG:PICK FXWD") == "Succeed\n";
			case 1:
				return Dev_Set("TRIG:PICK CYCL") == "Succeed\n";
			default:
				return Dev_Set("TRIG:PICK PULS") == "Succeed\n";
			}
		}

		public string Get_Pick_Mode()
		{
			return Dev_Set("TRIG:PICK?\n").Replace("\n", "");
		}

		public bool Set_TrigLevel_Auto()
		{
			return Dev_Set("TRIG:LVAUTO\n") == "Succeed\n";
		}

		public bool Set_TrigLevel(double level)
		{
			return Dev_Set("TRIG:LEVEL " + level.ToString("f2")) == "Succeed\n";
		}

		public string Get_TrigLevel()
		{
			string text = Dev_Set("TRIG:LEVEL?\n");
			return text.Replace("\n", "");
		}

		public bool Set_Trigger_Level(int level)
		{
			VISA_TM.Printf(m_Ins_Handle, "TRIG:LEVEL " + level + "\n");
			return VISA_TM.Scanf(m_Ins_Handle) == "Succeed\n";
		}

		public bool Clear_Last_Data()
		{
			VISA_TM.Printf(m_Ins_Handle, "CLR\n");
			return VISA_TM.Scanf(m_Ins_Handle) == "Succeed\n";
		}
        
    }
}
