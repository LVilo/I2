using LSI_CS_Controls.Production;
using System;
using System.Collections.Generic;
using System.Text;

namespace LSI_CS_Assembly.VISA
{
	public class VISA_TM : VISA32
	{
		private static int m_defaultRM;

		private static Dictionary<int, bool> flag_Stream_Scanf = new Dictionary<int, bool>();

		public static string[] GetDevList()
		{
			if (m_defaultRM == 0)
			{
				VISA32.viOpenDefaultRM(out m_defaultRM);
			}
			StringBuilder stringBuilder = new StringBuilder();
			List<string> list = new List<string>();
			if (VISA32.viFindRsrc(m_defaultRM, "tcp?*", out var vi, out var retCount, stringBuilder) == 0)
			{
				list.Add(stringBuilder.ToString());
				for (int i = 1; i < retCount; i++)
				{
					VISA32.viFindNext(vi, stringBuilder);
					list.Add(stringBuilder.ToString());
				}
			}
			if (VISA32.viFindRsrc(m_defaultRM, "gpib?*", out vi, out retCount, stringBuilder) == 0)
			{
				list.Add(stringBuilder.ToString());
				for (int i = 1; i < retCount; i++)
				{
					VISA32.viFindNext(vi, stringBuilder);
					list.Add(stringBuilder.ToString());
				}
			}
			if (VISA32.viFindRsrc(m_defaultRM, "usb?*", out vi, out retCount, stringBuilder) == 0)
			{
				list.Add(stringBuilder.ToString());
				for (int i = 1; i < retCount; i++)
				{
					VISA32.viFindNext(vi, stringBuilder);
					list.Add(stringBuilder.ToString());
				}
			}
			if (VISA32.viFindRsrc(m_defaultRM, "asrl?*", out vi, out retCount, stringBuilder) == 0)
			{
				list.Add(stringBuilder.ToString());
				for (int i = 1; i < retCount; i++)
				{
					VISA32.viFindNext(vi, stringBuilder);
					list.Add(stringBuilder.ToString());
				}
			}
			if (list.Count != 0)
			{
				string[] array = new string[list.Count];
				int num = 0;
				foreach (string item in list)
				{
					array[num] = item;
					num++;
				}
				return array;
			}
			VISA32.viClose(vi);
			return null;
		}

		public static bool Dev_Close(int devhdl)
		{
			int num = VISA32.viClose(devhdl);
			flag_Stream_Scanf.Remove(devhdl);
			if (num != 0)
			{
				return false;
			}
			return true;
		}

		public static int Dev_Open(string pathname)
		{
			if (m_defaultRM == 0)
			{
				VISA32.viOpenDefaultRM(out m_defaultRM);
			}
			if (VISA32.viOpen(m_defaultRM, pathname, 0, 0, out var vi) != 0)
			{
				return 0;
			}
			flag_Stream_Scanf.Add(vi, pathname.Contains("TCPIP"));
			return vi;
		}

		public static int Visa_Write(int dev, byte[] dat, int len)
		{
			int retCount = 0;
			if ((len + 12) % 64 > 60)
			{
				len += 4;
				byte[] array = new byte[len];
				Array.Copy(dat, 0, array, 0, len);
				dat = array;
			}
			int num = VISA32.viWrite(dev, dat, len, out retCount);
			return retCount;
		}

		public static int Visa_Read(int dev, byte[] buf, int len)
		{
			int retCount = 0;
			int num = VISA32.viRead(dev, buf, len, out retCount);
			return retCount;
		}

		public static bool Printf(int dev, string str)
		{
			Loger.Instance.Write($"Visa << {str}");
			if (VISA32.viPrintf(dev, str) != 0)
            {
				return false;
			}
			return true;
		}

		public static bool Scanf(int dev, string formats, StringBuilder buf)
		{
			if (VISA32.viScanf(dev, formats, buf) != 0)
			{
				return false;
			}
			return true;
		}

		public static string Scanf(int dev, string formats)
		{
			if (formats == null)
			{
				formats = "%t";
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (Scanf(dev, formats, stringBuilder))
			{
				return stringBuilder.ToString();
			}
			return "!!!Error!!!";
		}

		public static string Scanf(int dev)
		{
			string text = "";
			if (!flag_Stream_Scanf[dev])
			{
				return Scanf(dev, null);
			}
			byte[] array = new byte[1];
			int num = 0;
			while (true)
			{
				bool flag = true;
				int retCount = 0;
				VISA32.viRead(dev, array, 1, out retCount);
				if (retCount != 1)
				{
					return "";
				}
				if (array[0] == 10)
				{
					break;
				}
				text += (char)array[0];
				if (num > 1000)
				{
					return "";
				}
				num++;
			}
			Loger.Instance.Write($"Visa >> {text}");
			return text;
        }
	}
}
