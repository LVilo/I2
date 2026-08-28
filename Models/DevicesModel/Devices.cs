using FAN_IO_Pad;
//using I2_TIK.Models.DevicesModel;
using LSI_CS_Assembly.VISA;
using LSI_CS_Controls.Production;
//using PortsWork;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO.Ports;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Models.DevicesModel
{
    public static class Devices
    {
        //private static List<VisaDeviceInformation> usbDevicesInfo;

        //private static List<VisaDeviceInformation> usbDevicesInfo;

        public static FAN_IO Fan = new FAN_IO();
        public static LSI_PowerMeter PW1 = new LSI_PowerMeter();
        public static LSI_PowerMeter PW2 = new LSI_PowerMeter();
        public static LSI_SG_Base SG = new LSI_SG_Base();
        //public static Gen sg = new Gen();
        //public static PW pw1 = new PW();
        //public static PW pw2 = new PW();
        //public static RestModel Rest { get; set; } = new RestModel("");

        //public static async Task<Port> SetMeasureDeviceName(Port device, string name)
        // {

        //    if (name.Contains("COM") || name.Contains("/dev/ttyUSB") || name.Contains("/dev/usbtmc"))
        //    {
        //        await device.SetName(name);
        //    }
        //    else
        //    {
        //        VisaDeviceInformation info = usbDevicesInfo.Find(t => name.Contains(t.devType));
        //        device.usbInfo = info;
        //        await device.SetName(info.description);
        //    }
        //    return await device.IdentifyDeviceType();
        //}
        public static async Task<string[]> GetAllPorts()
        {
            return VISA_TM.GetDevList();

            //usbDevicesInfo = Port.FindVisaDevicesInfo();
            //List<string> usbInfo = new List<string>();
            //usbDevicesInfo.ForEach(t => usbInfo.Add(t.description));
            //return usbInfo.Concat(SerialPort.GetPortNames()).ToArray();
        }
    }
}
