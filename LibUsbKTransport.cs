using System;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace Com.Skylanders.Kiosk
{
    internal sealed class LibUsbKTransport : IPortalTransport
    {
        private const int ErrorSemTimeout = 121;

        private const byte RequestTypeClassInterfaceOut = 0x21;
        private const byte HidSetReport = 0x09;
        private const ushort OutputReport = 0x0200;

        private IntPtr handle = IntPtr.Zero;
        private byte inPipe;
        private readonly byte[] inBuffer = new byte[64];

        internal LibUsbKTransport()
        {
            if (LibUsbK.LstK_Init(out IntPtr list, 0))
                LibUsbK.LstK_Free(list);
        }

        public bool Open(int vendorId, int productId)
        {
            Close();

            if (!LibUsbK.LstK_Init(out IntPtr list, 0))
                return false;

            try
            {
                if (!LibUsbK.LstK_FindByVidPid(list, vendorId, productId, out IntPtr info))
                    return false;

                if (!LibUsbK.UsbK_Init(out handle, info))
                {
                    Debug.WriteLine("libusbK: UsbK_Init failed, error " + Marshal.GetLastWin32Error());
                    handle = IntPtr.Zero;
                    return false;
                }
            }
            finally
            {
                LibUsbK.LstK_Free(list);
            }

            inPipe = FindInterruptIn();
            if (inPipe == 0)
            {
                Debug.WriteLine("libusbK: no interrupt IN endpoint found");
                Close();
                return false;
            }

            SetTimeout(0x00, 100);
            SetTimeout(inPipe, 20);
            return true;
        }

        private byte FindInterruptIn()
        {
            const int interrupt = 3;

            for (byte i = 0; LibUsbK.UsbK_QueryPipe(handle, 0, i, out LibUsbK.PipeInformation pipe); i++)
            {
                if (pipe.PipeType == interrupt && (pipe.PipeId & 0x80) != 0)
                    return pipe.PipeId;
            }

            return 0;
        }

        private void SetTimeout(byte pipe, uint milliseconds)
        {
            LibUsbK.UsbK_SetPipePolicy(handle, pipe, LibUsbK.PipeTransferTimeout, sizeof(uint), ref milliseconds);
        }

        public void Close()
        {
            if (handle != IntPtr.Zero)
            {
                LibUsbK.UsbK_Free(handle);
                handle = IntPtr.Zero;
            }
        }

        public bool IsDevicePresent(int vendorId, int productId)
        {
            if (!LibUsbK.LstK_Init(out IntPtr list, 0))
                return false;

            bool present = LibUsbK.LstK_FindByVidPid(list, vendorId, productId, out _);
            LibUsbK.LstK_Free(list);
            return present;
        }

        public int Write(byte[] report)
        {
            if (handle == IntPtr.Zero)
                return -1;

            byte[] payload = new byte[report.Length - 1];
            Array.Copy(report, 1, payload, 0, payload.Length);

            LibUsbK.SetupPacket setup = new LibUsbK.SetupPacket
            {
                RequestType = RequestTypeClassInterfaceOut,
                Request = HidSetReport,
                Value = OutputReport,
                Index = 0,
                Length = (ushort)payload.Length
            };

            bool ok = LibUsbK.UsbK_ControlTransfer(handle, setup, payload, (uint)payload.Length, out _, IntPtr.Zero);
            return ok ? report.Length : -1;
        }

        public int Read(byte[] buffer)
        {
            if (handle == IntPtr.Zero)
                return -1;

            if (!LibUsbK.UsbK_ReadPipe(handle, inPipe, inBuffer, (uint)inBuffer.Length, out uint transferred, IntPtr.Zero))
                return Marshal.GetLastWin32Error() == ErrorSemTimeout ? 0 : -1;

            int count = Math.Min((int)transferred, buffer.Length);
            Array.Copy(inBuffer, buffer, count);
            return count;
        }

        public void Dispose()
        {
            Close();
        }
    }
}
