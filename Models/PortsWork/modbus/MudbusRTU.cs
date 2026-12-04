using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Net.Sockets;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace PortsWork
{
    public class ModbusRTU : Port, Modbus
    {
        public byte SlaveAddress { get; set; } = 1;
		private bool methodRunning { get; set; } = false;

		public ModbusRTU(string portname)
        {
            PortName = portname;
        }
        public async Task Connect()
        {
           await OpenPort();
        }
        public async Task Disconnect()
        {
            await ClosePort();
        }
        public bool IsConnected()
        {
            return IsOpened();
        }
        public void SetParameters(int baudrate, StopBits stop)
        {
            BaudRate = baudrate;
            StopBits = stop;
        }
        public async Task<byte[]> ExchangeAsync(byte[] pdu, int expectedLength, uint attempt = 0)
        {
            while (methodRunning)
            {
                await Task.Delay(10);
            }
            methodRunning = true;

            byte[] data = new byte[expectedLength];
            try
            {
                data = await ExchangePrimary(pdu, expectedLength);
            }
            finally
            {
                methodRunning = false;
            }
            return data;
        }
        public async Task<byte[]> ExchangePrimary(byte[] frame, int expectedLength, int timeoutMs = 1500, uint attempt = 0)
        {
            double charTimeMs = 10.0 / BaudRate * 1000; // для 8N1
            int interframeMs = (int)(charTimeMs * 3.5) + 1;

            await Task.Delay(interframeMs);

            DiscardInBuffer();
            DiscardOutBuffer();
            Write(frame, 0, frame.Length);

            await Task.Delay(interframeMs);

            byte[] resp = new byte[expectedLength];
            int read = 0;
                while (read < expectedLength)
                    read += Read(resp, read, expectedLength - read);
            ValidateCRC(resp);

            return resp;
        }

        private void ValidateCRC(byte[] data)
        {
            ushort crcR = (ushort)(data[^2] | data[^1] << 8);
            ushort crcC = ComputeCRC(data.Take(data.Length - 2).ToArray());

            if (crcR != crcC)
                throw new Exception("CRC error");
        }

        protected static ushort ComputeCRC(byte[] data)
        {
            ushort crc = 0xFFFF;

            foreach (byte b in data)
            {
                crc ^= b;
                for (int i = 0; i < 8; i++)
                    crc = (ushort)((crc & 1) != 0 ? (crc >> 1) ^ 0xA001 : crc >> 1);
            }

            return crc;
        }

        protected static byte[] AddCRC(byte[] frame)
        {
            ushort crc = ComputeCRC(frame);
            return frame.Concat(new byte[] { (byte)(crc & 0xFF), (byte)(crc >> 8) }).ToArray();
        }

        public async Task Write(ushort reg, ushort value, byte func = 0x06)
        {
            if (IsOpened() is false) throw new Exception($"Порт {PortName} не подключен");

            ushort addr = (ushort)(reg - 1);
            //ushort val = (ushort)(value[1] << 8 | value[0]);

            byte[] frame = new byte[]
            {
                SlaveAddress,
                func,
                (byte)(addr >> 8),
                (byte)(addr & 0xFF),
                (byte)(value >> 8),
                (byte)(value & 0xFF)
            };

            frame = AddCRC(frame);

            //byte[] b = await Exchange(frame, 8);

            for (int i = 0; i < 20; i++)
            {
                byte[] resp = await ExchangeAsync(frame, 8);
                if (frame[4] == resp[4] && frame[5] == resp[5]) return;
            }
            throw new TimeoutException($"Не удалось записать значение в регистр {reg}");
            //byte[] r = [b[5], b[4]];
            //ushort result = BitConverter.ToUInt16(r);
            //if (result == value) return true;
            //else return false;
        }

        public async Task<ushort[]> Read(ushort reg, ushort len, byte func = 0x03)
        {
            if (IsOpened() is false) throw new Exception($"Порт {PortName} не подключен");

            ushort addr = (ushort)(reg - 1);

            byte[] frame = new byte[]
            {
                SlaveAddress,
                func,
                (byte)(addr >> 8),
                (byte)(addr & 0xFF),
                (byte)(len >> 8),
                (byte)(len & 0xFF)
            };

            frame = AddCRC(frame);

            int expected = 5 + len * 2;

            byte[] data = await ExchangeAsync(frame, expected);
            data = data.Skip(3).ToArray();
            ushort[] result = new ushort[len];
            for (int i = 0; i < len; i++)
            {
                byte[] b = { data[1], data[0] };
                result[i] = BitConverter.ToUInt16(b);
                data = data.Skip(2).ToArray();
            }
            return result;
        }
        public async Task WriteMultiple(ushort reg, ushort[] values, byte func = 0x10)
        {
            if (IsOpened() is false) throw new Exception($"Порт {PortName} не подключен");

            ushort addr = (ushort)(reg - 1);
            ushort count = (ushort)values.Length;

            byte[] frame = new byte[7 + values.Length*2];

            frame[0] = SlaveAddress;
            frame[1] = func;
            frame[2] = (byte)(addr >> 8);
            frame[3] = (byte)(addr & 0xFF);
            frame[4] = (byte)(count >> 8);
            frame[5] = (byte)(count & 0xFF);
            frame[6] = (byte)(values.Length*2);

            ushort length = 0;
            foreach (ushort value in values)
            {
                frame[7+length] = (byte)(value >> 8);
                frame[7+length+1] = (byte)(value & 0xFF);
                length +=2;
            }
            //for (int i = 0; i < values.Length; i++)
            //{
            //    frame[7 + i] = values[i];
            //    frame[7 + i+1] = values[i];
            //}

            frame = AddCRC(frame);

            await ExchangeAsync(frame, 8);

        }
        public async Task WriteUInt16(ushort reg, ushort value, byte funcwrite = 0x06, byte funcread = 0x03)
        {
            await WriteReg(reg, value, funcwrite, funcread);
        }
        public async Task WriteUInt32(ushort reg, uint value, byte funcwrite = 0x10, byte funcread = 0x03)
        {
            byte[] b = BitConverter.GetBytes(value);
            ushort[] v = new ushort[2];
            v[1] = BitConverter.ToUInt16(b, 0);
            v[0] = BitConverter.ToUInt16(b, 2);
            await WriteReg(reg, v, funcwrite, funcread);
        }
        public async Task WriteSwUInt32(ushort reg, uint value, byte funcwrite = 0x10, byte funcread = 0x03)
        {
            byte[] b = BitConverter.GetBytes(value);
            ushort[] v = new ushort[2];
            v[0] = BitConverter.ToUInt16(b, 0);
            v[1] = BitConverter.ToUInt16(b, 2);
            await WriteReg(reg, v, funcwrite, funcread);
        }
        public async Task WriteInt16(ushort reg, short value, byte funcwrite = 0x06, byte funcread = 0x03)
        {
            byte[] b = ConvertModBus.ConvertInt16ToByteMes(value);

            ushort u = BitConverter.ToUInt16(b);
            await WriteReg(reg, u, funcwrite, funcread);
        }
        public async Task WriteSwFloat(ushort reg, float value, byte funcwrite = 0x10, byte funcread = 0x03)
        {
            byte[] b = ConvertModBus.ConvertSWFloatToByteMes(value);
            ushort[] v = new ushort[2];
            v[0] = BitConverter.ToUInt16(b, 0);
            v[1] = BitConverter.ToUInt16(b, 2);
            await WriteReg(reg, v, funcwrite, funcread);
        }
        public async Task WriteFloat(ushort reg, float value, byte funcwrite = 0x10, byte funcread = 0x03)
        {
            byte[] b = ConvertModBus.ConvertFloatToByteMes(value);
            ushort[] v = new ushort[2];
            v[0] = BitConverter.ToUInt16(b, 0);
            v[1] = BitConverter.ToUInt16(b, 2);
            await WriteReg(reg, v, funcwrite, funcread);
        }
        public async Task<float> ReadFloat(ushort reg, byte func = 0x03)
        {
            ushort[] i = await ReadReg(reg, 2, func);
            return ConvertModBus.ConvertRegistersToFloat(i);
        }
        public async Task<float> ReadSwFloat(ushort reg, byte func = 0x03)
        {
            ushort[] i = await ReadReg(reg, 2, func);
            return ConvertModBus.ConvertRegistersToSwFloat(i);
        }
        public async Task<ushort> ReadUInt16(ushort reg, byte func = 0x03)
        {
            ushort[] i = await ReadReg(reg, 1, func);
            return (ushort)i[0];
        }
        public async Task<uint> ReadUInt32(ushort reg, byte func = 0x03)
        {
            ushort[] values = await ReadReg(reg, 2, func);
            return ((uint)values[0] << 16) | values[1];
        }
        public async Task<uint> ReadSwUInt32(ushort reg, byte func = 0x03)
        {
            ushort[] values = await ReadReg(reg, 2, func);
            return ((uint)values[1] << 16) | values[0];
        }
        public async Task<short> ReadInt16(ushort reg, byte func = 0x03)
        {
            ushort[] i = await ReadReg(reg, 1, func);
            return (short)i[0];
        }
        public async Task<ushort[]> ReadReg(ushort reg, ushort quantity, byte func = 0x03)
        {
                return await Read(reg, quantity, func);
        }
        public async Task WriteReg(ushort reg, ushort value, byte funcwrite = 0x06, byte funcread = 0x03)
        {
                //int attamts = 0;
                //ushort[] result = new ushort[2];
                //do
                //{
                //    if (attamts == 10) throw new Exception("Не получилось записать значечние");
                    await Write(reg, value, funcwrite);
                //    await Task.Delay(50);
                //    result = await Read(reg, 1, funcread);
                //    attamts++;
                //}
                //while (result[0] != value);
        }
        public async Task WriteReg(ushort reg, ushort[] value, byte funcwrite = 0x10, byte funcread = 0x03)
        {
            //int attamts = 0;
            //ushort[] result = new ushort[2];
            //do
            //{
            //    if (attamts == 10) throw new Exception("Не получилось записать значение");
            for (int i = 0; i < 20; i++)
            {
                await WriteMultiple(reg, value, funcwrite);
                await Task.Delay(50);
                ushort[] result = await Read(reg, (ushort)value.Length);
                if (value.SequenceEqual(result)) return;
            }
            throw new TimeoutException($"Не удалось записать значение в регистр {reg}");

            //await Task.Delay(50);
            //result = await Read(reg, 2, funcread);
            //attamts++;
            //}
            //while (result[0] != value[0] && result[1] != value[1]);
        }
    }
}
