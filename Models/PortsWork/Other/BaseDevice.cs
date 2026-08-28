using PortsWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PortsWork
{
    public class BaseDevice : Port
    {
        public async Task OpenPort(string name)
        {
            PortName = name;
            await OpenPort();
        }
        public async Task WriteMesage(string mes)
        {
            await WriteMessage(mes);
        }
        public async Task<string> ReadMesage(string mes)
        {
           return await ReadMessage(mes);
        }
        public async Task<string> GetIDN()
        {
            return await ReadMessage(MESSAGE_IDN);
        }
    }
}
