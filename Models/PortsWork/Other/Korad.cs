using PortsWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortsWork.Other
{
    public class Korad : Port
    {

        public bool FlagTest { get; set; } = false;
        public async Task OpenPort(string name)
        {
            PortName = name;
            await OpenPort();
        }
        public async Task<string> IDN()
        {
            return await ReadMessage("*IDN?");
        }
        public async Task<string> Status()
        {
            return await ReadMessage("STATUS?");
        }
        public async Task SetVoltage(double voltage)
        {
            if (voltage > 60) voltage = 60;
            if(voltage < 0) voltage = 0;
            string text = voltage.ToString().Replace(',','.');
            await WriteMessage($"VSET1:{text}");
        }
        public async Task<double> GetVoltage()
        {
            string text = await ReadMessage($"VSET1?");
            text = text.Replace('.',',');
            return Convert.ToDouble(text);
        }

        public async Task SetAmperage(double amperage)
        {
            if (amperage > 5) amperage = 5;
            if (amperage < 0) amperage = 0;
            string text = amperage.ToString().Replace(',','.');
            await WriteMessage($"ISET1:{text}");
        }
        public async Task<double> GetAmperage()
        {
            string text = await ReadMessage($"ISET1?");
            text = text.Replace('.',',');
            return Convert.ToDouble(text);
        }


        public async Task<double> GetVoltageOut()
        {
            string text = await ReadMessage($"VOUT1?");
            text = text.Replace('.',',');
            return Convert.ToDouble(text);
        }
        public async Task<double> GetAmperageOut()
        {
            string text = await ReadMessage($"IOUT1?");
            text = text.Replace('.',',');
            return Convert.ToDouble(text);
        }

        public async Task OutMode(bool mode)
        {
            int value = mode ? 1 : 0;
            await WriteMessage($"OUT{value}");
        }

        public async Task Lock(bool mode)
        {
            int value = mode ? 1 : 0;
            await WriteMessage($"LOCK{value}");
        }
        public async Task StartTest(double V_Main, double deviation,int delay = 0)
        {
            await OutMode(true);
            double LOW = (100 - deviation) / 100;
            double HI = (100 + deviation) / 100;
            double V_HI = V_Main * HI;
            double V_LOW = V_Main * LOW;
            while(FlagTest is true)
            {
                await SetVoltage(V_HI);
                await Task.Delay(delay);
                await SetVoltage(V_LOW);
                await Task.Delay(delay);
            }
        }
        public async Task StopTest()
        {
            await OutMode(false);
            FlagTest = false;
        }
    }
}
