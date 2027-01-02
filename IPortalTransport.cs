using System;

namespace Com.Skylanders.Kiosk
{
    public enum UsbLibrary
    {
        HidApi,
        LibUsbK
    }
    internal interface IPortalTransport : IDisposable
    {
        bool Open(int vendorId, int productId);
        void Close();
        bool IsDevicePresent(int vendorId, int productId);
        int Write(byte[] report);
        int Read(byte[] buffer);
    }
}
