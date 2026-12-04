using LSI_CS_Assembly.VISA;

namespace LSI_CS_Controls.Production
{
	public class LSI_SG_Base : VISA_Instrument
	{
		int attempt = 10;
		public const double MaxFrequency = 230d;// максимальная частота усилителя
		public const double MinFrequency = 0.15d;// минимальная частота усилителя
        private const double MaxAmpl = 13;
        private const string Password = "ABCD";//легкий локальный пароль, для небольшой защиты оборудования(чтобы не превысили усиление для генератора и не сожгли измерители мощности)
        public const double MaxPresetAmpitude = -10;
        private double _MaxAmpitude = MaxPresetAmpitude;

        public double MaxAmpitude
        {
            get => _MaxAmpitude;
            private set
            {
                if (value > MaxAmpl) value = MaxAmpl;
                _MaxAmpitude = value;
            }
        }
        public async Task SetMaxAmlitude(double maxAmplitude, string password)
        {
            if (maxAmplitude > MaxPresetAmpitude && password != Password) throw new Exception("Неверный пароль");
            MaxAmpitude = maxAmplitude;
        }
        public virtual void VISA_USER_Set_Freq(double xxMHz)
		{
			if(xxMHz < MinFrequency) xxMHz = MinFrequency;
			else if(xxMHz > MaxFrequency) xxMHz = MaxFrequency;

            string text = "OUT:FREQ ";
			text += xxMHz.ToString("").Replace(',', '.');
			text += "\n";
			for(int i = 0;i<attempt;i++)
			{
				if (Dev_Set(text).Replace("\n", "") is "Succeed") return;
            }
			throw new Exception("Не удалось выставить частоту");
		}

		public virtual string VISA_USER_Get_Freq()
		{
			VISA_TM.Printf(m_Ins_Handle, "OUT:FREQ?\n");
			string text = VISA_TM.Scanf(m_Ins_Handle);
			return text.Replace("\n", "");
		}

		public virtual void VISA_USER_Set_Amplitude(double xxdBm)
		{
            if (xxdBm > MaxAmpitude) xxdBm = MaxAmpitude;
            string text = "OUT:AMPL ";
			text += xxdBm.ToString("N2").Replace(',', '.');
			text += "\n";
            for (int i = 0; i < attempt; i++)
            {
                if (Dev_Set(text).Replace("\n", "") is "Succeed") return;
            }
            throw new Exception("Не удалось выставить амплитуду");
        }

		public virtual string VISA_USER_Get_Amplitude()
		{
			string cmd = "OUT:AMPL?\n";
			return Dev_Set(cmd).Replace("\n", "");
		}
        public double VISA_USER_Get_Amplitude_Value()
        {
			string text = VISA_USER_Get_Amplitude();
			return Convert.ToDouble(text.Replace('.',','));
        }
        public virtual string VISA_USER_Set_RF_En(bool en)
		{
			string cmd = ((!en) ? "OUT:RF 0\n" : "OUT:RF 1\n");
			return Dev_Set(cmd).Replace("\n", "");
		}

		public virtual string VISA_USER_Get_RF_En()
		{
			string cmd = "OUT:RF?\n";
			cmd = Dev_Set(cmd);
			return cmd.Replace("\n", "");
		}

		public virtual string VISA_USER_Set_ExternRef_En(bool en)
		{
			string cmd = ((!en) ? "SG:REF 0\n" : "SG:REF 1\n");
			return Dev_Set(cmd).Replace("\n", "");
		}

		public virtual string VISA_USER_Get_ExternRef_En()
		{
			string cmd = "SG:REF?\n";
			cmd = Dev_Set(cmd);
			return cmd.Replace("\n", "");
		}

		public virtual string VISA_USER_Set_IP(string ip)
		{
			string text = "IF:IP ";
			text += ip;
			return Dev_Set(text);
		}

		public virtual string VISA_USER_Get_IP()
		{
			string cmd = "IF:IP?\n";
			return Dev_Set(cmd).Replace("\n", "");
		}

		public virtual string VISA_USER_Set_ModulateType(int idx)
		{
			return Dev_Set_Value("MOD:TYPE ", (byte)(idx + 48)).Replace("\n", "");
		}

		public virtual string VISA_USER_Get_Modulate_Statu()
		{
			VISA_TM.Printf(m_Ins_Handle, "MOD:STATU?\n");
			string text = VISA_TM.Scanf(m_Ins_Handle);
			return text.Replace("\n", "");
		}

		public virtual string VISA_USER_Set_ExternalReference(bool en)
		{
			if (en)
			{
				VISA_TM.Printf(m_Ins_Handle, "SGN:REF 1\n");
			}
			else
			{
				VISA_TM.Printf(m_Ins_Handle, "SGN:REF 0\n");
			}
			return VISA_TM.Scanf(m_Ins_Handle).Replace("\n", "");
		}

		public virtual string VISA_USER_Get_ExternalReference()
		{
			VISA_TM.Printf(m_Ins_Handle, "SGN:REF?\n");
			return VISA_TM.Scanf(m_Ins_Handle).Replace("\n", "");
		}

		public virtual string VISA_USER_Set_ModulateParamater(int wave, int depth, int rate, int speed)
		{
			string text = wave + "," + depth + "," + rate + "," + speed + "\n";
			VISA_TM.Printf(m_Ins_Handle, "MOD:PARA " + text);
			return VISA_TM.Scanf(m_Ins_Handle).Replace("\n", "");
		}

		public virtual string VISA_USER_Save_Config()
		{
			string str = "SYS:CFG:SAVE\n";
			VISA_TM.Printf(m_Ins_Handle, str);
			return VISA_TM.Scanf(m_Ins_Handle).Replace("\n", "");
		}

		public virtual string Cal_Set_RefFreq_Adjust(ushort val)
		{
			return Dev_Set_Value("KCE9A66F:FADJ ", val);
		}

		public virtual string Cal_Get_RefFreq_Adjust()
		{
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:FADJ?\n");
			return VISA_TM.Scanf(m_Ins_Handle);
		}

		public virtual string Cal_Save_RefFreq_Adjust()
		{
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:FADJ:SAVE\n");
			return VISA_TM.Scanf(m_Ins_Handle);
		}

		public virtual string Cal_Set_Factory_Settings(byte[] bts)
		{
			return Dev_Set("KCE9A66F:FACTORY ", bts);
		}

		public virtual byte[] Cal_Get_Factory_Settings()
		{
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:FACTORY?\n");
			byte[] array = new byte[500];
			Read(array, (ushort)array.Length);
			return array;
		}

		public virtual string Cal_Set_Freq(double f)
		{
			f *= 10_000_000.0;
			ulong val = (ulong)f;
			return Dev_Set_Value("KCE9A66F:CAL:FREQ ", val);
		}

		public virtual string Cal_Set_AATT(ushort att)
		{
			return Dev_Set_Value("KCE9A66F:CAL:AATT ", att);
		}

		public virtual ushort Cal_Get_AATT()
		{
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:CAL:AATT?\n");
			string s = VISA_TM.Scanf(m_Ins_Handle);
			if (ushort.TryParse(s, out var result))
			{
				return result;
			}
			return ushort.MaxValue;
		}

		public virtual string Cal_Set_DATT(ushort att)
		{
			return Dev_Set_Value("KCE9A66F:CAL:DATT ", att);
		}

		public virtual ushort Cal_Get_DATT()
		{
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:CAL:DATT?\n");
			string s = VISA_TM.Scanf(m_Ins_Handle);
			if (ushort.TryParse(s, out var result))
			{
				return result;
			}
			return ushort.MaxValue;
		}

		public virtual string Cal_Set_Setf_Checking(bool en)
		{
			string cmd = "KCE9A66F:SELFCHECK ";
			return Dev_Set_Value(cmd, en);
		}

		public virtual string Cal_Set_Amplify(bool en)
		{
			byte val = (byte)(en ? 1 : 0);
			return Dev_Set_Value("KCE9A66F:CAL:AMPL ", val);
		}

		public virtual bool Cal_Get_Amplify()
		{
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:CAL:AMPL?\n");
			string text = VISA_TM.Scanf(m_Ins_Handle);
			return text == "1\n";
		}

		public virtual ushort Cal_Get_HPA_Current()
		{
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:HPAC?\n");
			string s = VISA_TM.Scanf(m_Ins_Handle);
			if (ushort.TryParse(s, out var result))
			{
				return result;
			}
			return 0;
		}
	}
}
