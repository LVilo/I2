using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace PortsWork
{
	public interface Modbus
	{

        public Task<byte[]> ExchangePrimary(byte[] frame, int expectedLength, int timeoutMs = 1500, uint attempt = 0);
        /// <summary>
        /// запись значения в регистр. Номер регистра задается +1 от настоящего(для удобства)
        /// </summary>
        /// <param name="reg">номре регистра(необходимо записать номер регистра в модскане)</param>
        /// <param name="value"></param>
        /// <param name="func">номер функции</param>
        /// <returns></returns>
        public Task Write(ushort reg, ushort value, byte func = 0x06);
        public Task<ushort[]> Read(ushort reg, ushort len, byte func= 0x03);
        public Task WriteMultiple(ushort reg, ushort[] values, byte func = 0x10);

        public Task Connect();
        public Task Disconnect();
        public bool IsConnected();

        public Task WriteInt16(ushort reg, short value, byte funcwrite = 0x06, byte funcread = 0x03);
        public Task WriteUInt16(ushort reg, ushort value, byte funcwrite = 0x06, byte funcread = 0x03);
        public Task WriteUInt32(ushort reg, uint value, byte funcwrite = 0x10, byte funcread = 0x03);
        public Task WriteSwUInt32(ushort reg, uint value, byte funcwrite = 0x10, byte funcread = 0x03);
        public Task WriteSwFloat(ushort reg, float value, byte funcwrite = 0x10, byte funcread = 0x03);
        public Task WriteFloat(ushort reg, float value, byte funcwrite = 0x10, byte funcread = 0x03);

        public Task<short> ReadInt16(ushort reg, byte func = 0x03);
        public Task<ushort> ReadUInt16(ushort reg, byte func = 0x03);
        public Task<uint> ReadUInt32(ushort reg, byte func = 0x03);
        public Task<uint> ReadSwUInt32(ushort reg, byte func = 0x03);
        public Task<float> ReadSwFloat(ushort reg, byte func = 0x03);
        public Task<float> ReadFloat(ushort reg, byte func = 0x03);

        //public Task<ushort[]> ReadReg(ushort reg, ushort quantity, byte func = 0x03);
        //public Task WriteReg(ushort reg, ushort value, byte funcwrite = 0x06, byte funcread = 0x03);
        //public Task WriteReg(ushort reg, ushort[] value, byte funcwrite = 0x10, byte funcread = 0x03);


    }
}
