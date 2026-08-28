using System;
using System.Threading.Tasks;
//using RsVisaLoader;

namespace PortsWork
{
	public class GeneratorSDG1xxx : GeneratorUSB
	{

		public GeneratorSDG1xxx()
		{
			VOLTAGERANGE_MIN = 0.004;
			generator = new VisaDevice();
		}	

		public override async Task ChangeSignalType( SignalType type )
		{
			string typeText = "";
			switch ( type )
			{
				case SignalType.Sine:
					typeText = SIGNALTYPE_SIN;
					break;
				case SignalType.DC:
					typeText = SIGNALTYPE_DCVOLTAGE;
					break;
			}
			await WriteMessage( "C" + channelNum + ": BSWV WVTP, " + typeText + "\n" );
		}
        public override async Task<double> GetVoltage()
        {
            string mes = await ReadMessage($"C{channelNum}:BSWV?");
			//if (mes.Contains("AMP"))
			//{
				double result = 0;	
				int index = mes.IndexOf("AMP") + 4;
				mes = mes[(mes.IndexOf("AMP") + 4)..];
				mes = mes[..(mes.IndexOf("V"))].Replace('.', ',');
				return Convert.ToDouble(mes);
			//}
			//else return 0d;
			
        }
    }
}
