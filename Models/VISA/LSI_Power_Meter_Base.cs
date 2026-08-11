using System;
using LSI_CS_Assembly.VISA;

namespace LSI_CS_Controls.Production
{
	public class LSI_Power_Meter_Base : VISA_Instrument
	{
		public int BUF_MAX_LEN = 6000;

		public int Get_ADC_Value()
		{
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:ADC?\n");
			byte[] array = new byte[10];
			int num = VISA_TM.Visa_Read(m_Ins_Handle, array, 2);
			if (num != 2)
			{
				return 0;
			}
			return BitConverter.ToUInt16(array, 0);
		}

		public bool Clear_Cal_Table()
		{
			return Dev_Set("KCE9A66F:CLR_T\n") == "Succeed\n";
		}

		public bool Write_Cal_Table(byte[] dbs)
		{
			return Write_LongBytes("KCE9A66F:WCAL ", dbs, 4032);
		}

		public short[] Get_Cal_Tbl_Cfg()
		{
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:G_TBLCFG?\n");
			byte[] array = new byte[200];
			int num = VISA_TM.Visa_Read(m_Ins_Handle, array, 200);
			if (num != 200)
			{
				return null;
			}
			short[] array2 = new short[100];
			for (int i = 0; i < 100; i++)
			{
				array2[i] = BitConverter.ToInt16(array, i * 2);
			}
			return array2;
		}

		public ushort[] Get_ADC_Wave()
		{
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:ADCWAVE?\n");
			byte[] array = new byte[BUF_MAX_LEN];
			int num = VISA_TM.Visa_Read(m_Ins_Handle, array, BUF_MAX_LEN);
			if (num <= 2)
			{
				return null;
			}
			ushort[] array2 = new ushort[num / 2];
			for (int i = 0; i < num / 2; i++)
			{
				array2[i] = BitConverter.ToUInt16(array, i * 2);
			}
			return array2;
		}

		public override string Get_SN()
		{
			if (!IsConnected)
			{
				return "xxxxxxxxxxxx";
			}
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:SN?\n");
			byte[] array = new byte[24];
			int num = Read(array, (ushort)array.Length);
			if (num == 0)
			{
				return "xxxxxxxxxxxx";
			}
			string text = "";
			for (int i = 0; i < num; i++)
			{
				text += (char)array[i];
			}
			return text.Replace("\n", "");
		}
	}
}
