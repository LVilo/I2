using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PortsWork.Other
{
    public static class PrinterDriverHelper
    {
        private const int DM_IN_BUFFER = 8;
        private const int DM_OUT_BUFFER = 2;

        private const int DM_PAPERLENGTH = 0x00000004;
        private const int DM_PAPERWIDTH = 0x00000008;

        [DllImport("winspool.drv", CharSet = CharSet.Auto)]
        private static extern bool OpenPrinter(
            string pPrinterName,
            out IntPtr phPrinter,
            IntPtr pDefault);

        [DllImport("winspool.drv", CharSet = CharSet.Auto)]
        private static extern bool ClosePrinter(
            IntPtr hPrinter);

        [DllImport("winspool.drv", CharSet = CharSet.Auto)]
        private static extern int DocumentProperties(
            IntPtr hwnd,
            IntPtr hPrinter,
            string pDeviceName,
            IntPtr pDevModeOutput,
            IntPtr pDevModeInput,
            int fMode);

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct DEVMODE
        {
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string dmDeviceName;

            public short dmSpecVersion;
            public short dmDriverVersion;
            public short dmSize;
            public short dmDriverExtra;

            public int dmFields;

            public short dmOrientation;
            public short dmPaperSize;
            public short dmPaperLength;
            public short dmPaperWidth;
        }

        public static void SetCustomPaperSize(
            string printerName,
            int widthMm,
            int heightMm)
        {
            if (!OpenPrinter(printerName, out IntPtr hPrinter, IntPtr.Zero))
                throw new Exception($"Не удалось открыть принтер {printerName}");

            try
            {
                int size = DocumentProperties(
                    IntPtr.Zero,
                    hPrinter,
                    printerName,
                    IntPtr.Zero,
                    IntPtr.Zero,
                    0);

                if (size <= 0)
                    throw new Exception("Не удалось получить DEVMODE.");

                IntPtr pDevMode = Marshal.AllocHGlobal(size);

                try
                {
                    DocumentProperties(
                        IntPtr.Zero,
                        hPrinter,
                        printerName,
                        pDevMode,
                        IntPtr.Zero,
                        DM_OUT_BUFFER);

                    DEVMODE dm =
                        Marshal.PtrToStructure<DEVMODE>(pDevMode);

                    dm.dmFields |= DM_PAPERWIDTH | DM_PAPERLENGTH;

                    // DEVMODE использует 0.1 мм
                    dm.dmPaperWidth = (short)(widthMm * 10);
                    dm.dmPaperLength = (short)(heightMm * 10);

                    Marshal.StructureToPtr(dm, pDevMode, true);

                    DocumentProperties(
                        IntPtr.Zero,
                        hPrinter,
                        printerName,
                        pDevMode,
                        pDevMode,
                        DM_IN_BUFFER | DM_OUT_BUFFER);
                }
                finally
                {
                    Marshal.FreeHGlobal(pDevMode);
                }
            }
            finally
            {
                ClosePrinter(hPrinter);
            }
        }
    }
}
