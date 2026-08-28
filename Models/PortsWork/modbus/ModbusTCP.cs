
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace PortsWork
{
    public class ModbusTCP : Modbus
    {
        private TcpClient _client = new TcpClient();
        private NetworkStream _stream;
        //private ModbusMaster _master;

        private ushort _transactionId = 0;

        public string IpAddress { get; set; }
        public int Port { get; set; } = 502;

        public byte UnitId { get; set; } = 1;

        private object methodLock { get; set; } = new object();
        private bool methodRunning { get; set; } = false;

        public ModbusTCP(string ipadress)
        {
            IpAddress = ipadress;
        }
        public async Task RunSurvey(ushort reg)
        {
            while (IsConnected() is true)
            {
                await ReadReg(reg, 1);
                await Task.Delay(1000);
            }
        }
        public async Task Connect()
        {
            _client = new TcpClient();
            await _client.ConnectAsync(IpAddress, Port);
            _stream = _client.GetStream();
            _client.SendTimeout = 1000;
            _client.ReceiveTimeout = 1000;
            _stream.ReadTimeout = 1000;
            _stream.WriteTimeout = 1000;
        }
        public async Task Disconnect()
        {
            _stream?.Close();
            _client?.Close();
        }
        public bool Connected => _client.Connected;
        public bool IsConnected()
        {
            return _client?.Connected ?? false;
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
        public async Task<byte[]> ExchangePrimary(byte[] pdu, int expectedLength, int timeoutMs = 1500, uint attempt = 0)
        {
            string mes = "";
            byte[] frame = BuildMbapHeader(pdu);

            if (Loger.Instance.flag)
            {
                for (int i = 0; i < frame.Length; i++)
                    mes += $"[{Convert.ToString(frame[i], 16)}] ";
                Loger.Instance.Write($"{IpAddress}<<{mes}");
            }

            await _stream.WriteAsync(frame, 0, frame.Length);
            await _stream.FlushAsync();

            int totalBytesToRead = expectedLength + 7; // + MBAP
            byte[] response = new byte[totalBytesToRead];
            int bytesRead = 0;


            using (var cts = new CancellationTokenSource(timeoutMs))
            {
                while (bytesRead < totalBytesToRead)
                {
                    // Читаем доступные данные, но не более оставшегося количества
                    int read = await _stream.ReadAsync(response, bytesRead,
                                                       totalBytesToRead - bytesRead,
                                                       cts.Token);
                    if (read == 0) { throw new IOException("Соединение разорвано."); }
                    bytesRead += read;
                }
            }

            if (Loger.Instance.flag)
            {
                mes = "";
                for (int i = 0; i < response.Length; i++)
                    mes += $"[{Convert.ToString(response[i], 16)}] ";
                Loger.Instance.Write($"{IpAddress}>>{mes}");
            }
            // убираем MBAP
            return response.Skip(7).ToArray();
        }

        private byte[] BuildMbapHeader(byte[] pdu)
        {
            _transactionId++;

            byte[] header = new byte[7];

            header[0] = (byte)(_transactionId >> 8);
            header[1] = (byte)(_transactionId & 0xFF);

            header[2] = 0;
            header[3] = 0;

            ushort length = (ushort)(pdu.Length + 1); // + UnitId
            header[4] = (byte)(length >> 8);
            header[5] = (byte)(length & 0xFF);

            header[6] = UnitId;

            return header.Concat(pdu).ToArray();
        }
        public async Task WriteSingleUInt16(ushort reg, ushort value, byte func = 0x06)
        {
            ushort addr = (ushort)(reg - 1);
            //ushort val = (ushort)(value[1] << 8 | value[0]);

            byte[] pdu = new byte[]
            {
                func,
                (byte)(addr >> 8),
                (byte)(addr & 0xFF),
                (byte)(value >> 8),
                (byte)(value & 0xFF)
            };
            await ExchangeAsync(pdu, 5);
        }
        public async Task WriteSingleSwFloat(ushort reg, float value, byte func = 0x06)
        {
            byte[] b = ConvertModBus.ConvertSWFloatToByteMes(value);
            ushort[] v = new ushort[2];
            v[0] = BitConverter.ToUInt16(b, 0);
            v[1] = BitConverter.ToUInt16(b, 2);
            await WriteMultiple(reg, v);
        }
        public async Task Write(ushort reg, ushort value, byte func = 0x06)
        {
            ushort addr = (ushort)(reg - 1);
            //ushort val = (ushort)(value[1] << 8 | value[0]);

            byte[] pdu = new byte[]
            {
                func,
                (byte)(addr >> 8),
                (byte)(addr & 0xFF),
                (byte)(value >> 8),
                (byte)(value & 0xFF)
            };

            for (int i = 0; i < 20; i++)
            {
                byte[] resp = await ExchangeAsync(pdu, 5);
                if (pdu[3] == resp[3] && pdu[4] == resp[4]) return;
                else await Task.Delay(50);
            }
            throw new TimeoutException();
        }

        public async Task<ushort[]> Read(ushort reg, ushort len, byte func = 0x03)
        {
            ushort addr = (ushort)(reg - 1);

            byte[] pdu = new byte[]
            {
                func,
                (byte)(addr >> 8),
                (byte)(addr & 0xFF),
                (byte)(len >> 8),
                (byte)(len & 0xFF)
            };

            int expected = 2 + len * 2; // func + byte count + data
            byte[] data = await ExchangeAsync(pdu, expected);
            data = data.Skip(2).ToArray();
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
            ushort addr = (ushort)(reg - 1);
            ushort count = (ushort)values.Length;

            byte[] pdu = new byte[6 + values.Length * 2];

            pdu[0] = func;
            pdu[1] = (byte)(addr >> 8);
            pdu[2] = (byte)(addr & 0xFF);
            pdu[3] = (byte)(count >> 8);
            pdu[4] = (byte)(count & 0xFF);
            pdu[5] = (byte)(values.Length * 2);

            for (int i = 0; i < values.Length; i++)
            {
                pdu[6 + i * 2] = (byte)(values[i] >> 8);
                pdu[6 + i * 2 + 1] = (byte)(values[i] & 0xFF);
            }

            byte[] resp = await ExchangeAsync(pdu, 5);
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
            //try
            //{
            return await Read(reg, quantity, func);
            //}
            //catch (Exception ex)
            //{
            //    await Connect();
            //    await Task.Delay(1000);
            //    return await Read(reg, quantity, func);
            //}
        }
        public async Task WriteReg(ushort reg, ushort value, byte funcwrite = 0x06, byte funcread = 0x03)
        {
            try
            {
                await Write(reg, value, funcwrite);
            }
            catch (TimeoutException ex)
            {
                throw new TimeoutException($"Не удалось записать значение в регистр {reg}");
            }
        }
        public async Task WriteReg(ushort reg, ushort[] value, byte funcwrite = 0x10, byte funcread = 0x03)
        {
            try
            {
                for (int i = 0; i < 20; i++)
                {
                    await WriteMultiple(reg, value, funcwrite);
                    await Task.Delay(50);
                    ushort[] result = await Read(reg, (ushort)value.Length);
                    if (value.SequenceEqual(result)) return;
                }
                throw new TimeoutException($"Не удалось записать значение в регистр {reg}");
            }
            catch (TimeoutException ex)
            {
                throw new TimeoutException($"Не удалось записать значение в регистр {reg}");
            }
        }
    }
}