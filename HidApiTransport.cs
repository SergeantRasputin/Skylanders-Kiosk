using System;

namespace Com.Skylanders.Kiosk
{
    internal sealed class HidApiTransport : IPortalTransport
    {
        private IntPtr deviceHandle = IntPtr.Zero;

        internal HidApiTransport()
        {
            HidApi.hid_init();
        }

        public bool Open(int vendorId, int productId)
        {
            deviceHandle = HidApi.hid_open((ushort)vendorId, (ushort)productId, IntPtr.Zero);

            if (deviceHandle == IntPtr.Zero)
                return false;

            HidApi.hid_set_nonblocking(deviceHandle, 1);
            return true;
        }

        public void Close()
        {
            if (deviceHandle != IntPtr.Zero)
            {
                HidApi.hid_close(deviceHandle);
                deviceHandle = IntPtr.Zero;
            }
        }

        public bool IsDevicePresent(int vendorId, int productId)
        {
            IntPtr list = HidApi.hid_enumerate((ushort)vendorId, (ushort)productId);
            bool present = (list != IntPtr.Zero);
            if (list != IntPtr.Zero)
            {
                HidApi.hid_free_enumeration(list);
            }
            return present;
        }

        public int Write(byte[] report)
        {
            return HidApi.hid_write(deviceHandle, report, (UIntPtr)report.Length);
        }

        public int Read(byte[] buffer)
        {
            return HidApi.hid_read(deviceHandle, buffer, (UIntPtr)buffer.Length);
        }

        public void Dispose()
        {
            Close();
            HidApi.hid_exit();
        }
    }
}
