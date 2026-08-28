using LSI_CS_Controls.Production;
using System;
using System.Linq;
using System.Threading;

namespace LSI_CS_Assembly.VISA
{
	public class VISA_Instrument
	{
		public int m_Ins_Handle;

		public bool IsConnected;

		public string m_PathName;

		protected VISA_Instrument()
		{
			IsConnected = false;
			m_Ins_Handle = 0;
		}

		public virtual async Task<bool> Connect(string pathname)
		{
			if (!IsConnected)
			{
				int num = await Task.Run(async() => VISA_TM.Dev_Open(pathname));
				if (num == 0)
				{
					return false;
				}
				IsConnected = true;
				m_Ins_Handle = num;
				m_PathName = pathname;
			}
			return true;
		}

		public async Task DisConnect()
		{
			if (m_Ins_Handle != 0)
			{
                await Task.Run(async () => VISA_TM.Dev_Close(m_Ins_Handle));
				m_Ins_Handle = 0;
			}
			IsConnected = false;
		}
		protected bool Send_CMD_With_Bytes(string cmd, byte[] dat, ushort idex, ushort len)
		{
			if (idex + len > dat.Length)
			{
				return false;
			}
			char[] array = (cmd + "\n").ToCharArray();
			byte[] array2 = new byte[len + array.Length];
			ushort num = 0;
			char[] array3 = array;
			foreach (char c in array3)
			{
				array2[num] = (byte)c;
				num++;
			}
			len += num;
			while (num < len)
			{
				array2[num] = dat[idex];
				idex++;
				num++;
			}
			Write(array2);
			return true;
		}

		protected void Write(byte[] dat)
		{
			VISA_TM.Visa_Write(m_Ins_Handle, dat, (ushort)dat.Length);
		}

		protected void Write(char[] dat)
		{
			byte[] array = new byte[dat.Length];
			for (int i = 0; i < dat.Length; i++)
			{
				array[i] = (byte)dat[i];
			}
			Write(array);
		}

		protected void Write(string s)
		{
			Write(s.ToCharArray());
		}

		protected bool Write_LongBytes(string cmd_str, byte[] bytes, ushort dev_buf_len)
		{
			uint num = 0u;
			int num2 = bytes.Length;
			byte[] array = new byte[dev_buf_len + 6 + cmd_str.Length];
			char[] array2 = cmd_str.ToCharArray();
			for (int i = 0; i < array2.Length; i++)
			{
				array[i] = (byte)array2[i];
			}
			Array.Copy(BitConverter.GetBytes(dev_buf_len), 0, array, cmd_str.Length + 4, 2);
			string text;
			while (num2 > dev_buf_len)
			{
				Array.Copy(BitConverter.GetBytes(num), 0, array, cmd_str.Length, 4);
				Array.Copy(bytes, num, array, cmd_str.Length + 6, dev_buf_len);
				VISA_TM.Visa_Write(m_Ins_Handle, array, (ushort)(cmd_str.Length + 6 + dev_buf_len));
				text = VISA_TM.Scanf(m_Ins_Handle, null);
				if (text != "Succeed\n")
				{
					return false;
				}
				num += dev_buf_len;
				num2 -= dev_buf_len;
			}
			if (num2 > 0)
			{
				Array.Copy(BitConverter.GetBytes(num), 0, array, cmd_str.Length, 4);
				Array.Copy(BitConverter.GetBytes(num2), 0, array, cmd_str.Length + 4, 2);
				Array.Copy(bytes, num, array, cmd_str.Length + 6, num2);
				VISA_TM.Visa_Write(m_Ins_Handle, array, (ushort)(cmd_str.Length + 6 + num2));
				if (m_PathName.Contains("USB") && (cmd_str.Length + 6 + num2 + 12) % 64 == 0)
				{
					VISA_TM.Visa_Write(m_Ins_Handle, array, 1);
				}
			}
			text = VISA_TM.Scanf(m_Ins_Handle, null);
			if (text != "Succeed\n")
			{
				return false;
			}
			return true;
		}

		public bool Write_LongDoubles(string cmd_str, double[] dats, ushort dev_buf_len)
		{
			byte[] array = new byte[dats.Length * 2];
			int num = 0;
			foreach (double num2 in dats)
			{
				short value = (short)num2;
				byte[] bytes = BitConverter.GetBytes(value);
				array[num] = bytes[0];
				array[num + 1] = bytes[1];
				num += 2;
			}
			return Write_LongBytes(cmd_str, array, dev_buf_len);
		}

		public byte[] Read_LongBytes(string cmd_str, ushort usb_buf_len, uint len_to_read)
		{
			if (len_to_read <= usb_buf_len)
			{
				return Dev_Set_Value_and_Read_Bytes(cmd_str, 0u, (ushort)len_to_read);
			}
			byte[] array = new byte[len_to_read];
			uint num = len_to_read;
			uint num2 = 0u;
			while (num >= usb_buf_len)
			{
				byte[] array2 = Dev_Set_Value_and_Read_Bytes(cmd_str, num2, usb_buf_len);
				if (array2 == null)
				{
					return null;
				}
				if (array2.Length != usb_buf_len)
				{
					return null;
				}
				Array.Copy(array2, 0L, array, num2, usb_buf_len);
				num2 += usb_buf_len;
				num -= usb_buf_len;
			}
			if (num != 0)
			{
				byte[] array2 = Dev_Set_Value_and_Read_Bytes(cmd_str, num2, (ushort)num);
				if (array2 == null)
				{
					return null;
				}
				if (array2.Length != num)
				{
					return null;
				}
				Array.Copy(array2, 0L, array, num2, num);
			}
			return array;
		}

		public bool Write_LongShorts(string cmd_str, short[] dats, ushort dev_buf_len)
		{
			byte[] array = new byte[dats.Length * 2];
			int num = 0;
			foreach (short num2 in dats)
			{
				short value = num2;
				byte[] bytes = BitConverter.GetBytes(value);
				array[num] = bytes[0];
				array[num + 1] = bytes[1];
				num += 2;
			}
			return Write_LongBytes(cmd_str, array, dev_buf_len);
		}

		protected string Dev_Set_Value(string cmd, short val)
		{
			return Dev_Set(cmd, new byte[4]
			{
				(byte)val,
				(byte)(val >> 8),
				0,
				0
			});
		}

		protected int Read(byte[] dat, ushort len)
		{
			return VISA_TM.Visa_Read(m_Ins_Handle, dat, len);
		}

		protected string Dev_Set_Value(string cmd, int val)
		{
			return Dev_Set(cmd, new byte[4]
			{
				(byte)val,
				(byte)(val >> 8),
				(byte)(val >> 16),
				(byte)(val >> 24)
			});
		}

		protected byte[] Dev_Set_Value_and_Read_Bytes(string cmd, uint idx, ushort len)
		{
			return Dev_Set_and_Read_Bytes(cmd, new byte[6]
			{
				(byte)idx,
				(byte)(idx >> 8),
				(byte)(idx >> 16),
				(byte)(idx >> 24),
				(byte)len,
				(byte)(len >> 8)
			}, len);
		}

		protected string Dev_Set_Value(string cmd, uint val)
		{
			return Dev_Set(cmd, new byte[4]
			{
				(byte)val,
				(byte)(val >> 8),
				(byte)(val >> 16),
				(byte)(val >> 24)
			});
		}

		protected string Dev_Set_Value(string cmd, ulong val)
		{
			return Dev_Set(cmd, new byte[8]
			{
				(byte)val,
				(byte)(val >> 8),
				(byte)(val >> 16),
				(byte)(val >> 24),
				(byte)(val >> 32),
				(byte)(val >> 40),
				(byte)(val >> 48),
				(byte)(val >> 56)
			});
		}

		protected string Dev_Set_Value(string cmd, ushort val)
		{
			return Dev_Set(cmd, new byte[2]
			{
				(byte)val,
				(byte)(val >> 8)
			});
		}

		protected string Dev_Set_Value(string cmd, bool val)
		{
			byte[] array = new byte[1];
			if (val)
			{
				array[0] = 1;
			}
			else
			{
				array[0] = 0;
			}
			return Dev_Set(cmd, array);
		}

		protected byte[] Dev_Set_and_Read_Bytes(string cmd, byte[] dat, ushort max_len)
		{
			if (!IsConnected)
			{
				return null;
			}
			byte[] array = new byte[cmd.Length + dat.Length];
			char[] array2 = cmd.ToCharArray();
			ushort num = 0;
			char[] array3 = array2;
			foreach (char c in array3)
			{
				array[num] = (byte)c;
				num++;
			}
			foreach (byte b in dat)
			{
				array[num] = b;
				num++;
			}
			Write(array);
			array = new byte[max_len];
			int num2 = Read(array, max_len);
			if (num2 == 0)
			{
				return null;
			}
			byte[] array4 = new byte[num2];
			Array.Copy(array, array4, num2);
			return array4;
		}

		protected string Dev_Set(string cmd, byte[] dat)
		{
			if (!IsConnected)
			{
				return "";
			}
			byte[] array = new byte[cmd.Length + dat.Length];
			char[] array2 = cmd.ToCharArray();
			ushort num = 0;
			char[] array3 = array2;
			foreach (char c in array3)
			{
				array[num] = (byte)c;
				num++;
			}
			foreach (byte b in dat)
			{
				array[num] = b;
				num++;
			}
			Write(array);
			string text = VISA_TM.Scanf(m_Ins_Handle);
			if (!text.Contains('\n'))
			{
				text += "\n";
			}
			return text;
		}

		protected string Dev_Set(string cmd)
		{
			Loger.Instance.Write($"{m_PathName} << {cmd}");
			if (!IsConnected)
			{
				return "";
			}
			char[] array = cmd.ToCharArray();
			int num = cmd.Length;
			if ((num + 12) % 64 == 0)
			{
				num++;
			}
			if ((num + 12) % 64 >= 61)
			{
				num += 5;
			}
			byte[] array2 = new byte[num];
			ushort num2 = 0;
			char[] array3 = array;
			foreach (char c in array3)
			{
				array2[num2] = (byte)c;
				num2++;
			}
			Write(array2);
			string text;
			if (m_PathName.Contains("USB") || m_PathName.Contains("GPIB"))
			{
				array2 = new byte[1000];
				int num3 = Read(array2, 1000);
				if (num3 == 0)
				{
					return "";
				}
				text = "";
				for (int j = 0; j < num3; j++)
				{
					text += (char)array2[j];
				}
				return text;
			}
			text = VISA_TM.Scanf(m_Ins_Handle);
			if (!text.Contains('\n'))
			{
				text += "\n";
			}
			Loger.Instance.Write($"{m_PathName} >> {text}");
			return text;
        }

		public virtual string Get_SN()
		{
			VISA_TM.Printf(m_Ins_Handle, "SYS:SN?\n");
			byte[] array = new byte[9];
			int num = Read(array, (ushort)array.Length);
			if (num == 0)
			{
				return "xxxxxxxx";
			}
			string text = "";
			for (int i = 0; i < num; i++)
			{
				text += (char)array[i];
			}
			return text.Replace("\n", "");
		}

		public virtual bool Cal_Calear_Table(int t_out)
		{
			VISA_TM.Printf(m_Ins_Handle, "KCE9A66F:CAL:CLAR\n");
			Thread.Sleep(t_out);
			string text = VISA_TM.Scanf(m_Ins_Handle);
			return text == "Succeed\n";
		}

		public virtual bool Cal_Write_Table(short[] dat, ushort dev_buf_len)
		{
			return Write_LongShorts("KCE9A66F:CAL:TABL ", dat, dev_buf_len);
		}
		public virtual string Get_IDN()
		{
			string text = Dev_Set("*IDN?\n");
			return text.Replace("\n", "");
		}

		public virtual void Close()
		{

		}
        public async Task<bool> IsOpened()
        {
            string result = Get_IDN();
            return string.IsNullOrEmpty(result) ? false : true;
        }
    }
}
