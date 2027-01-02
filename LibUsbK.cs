using System;
using System.Runtime.InteropServices;

namespace Com.Skylanders.Kiosk
{
    internal static class LibUsbK
    {
        private const string Dll = "libusbK";
        private const CallingConvention Cc = CallingConvention.Winapi;

        internal const uint PipeTransferTimeout = 0x03;

        [StructLayout(LayoutKind.Sequential, Pack = 1)]
        internal struct SetupPacket
        {
            public byte RequestType;
            public byte Request;
            public ushort Value;
            public ushort Index;
            public ushort Length;
        }

        [StructLayout(LayoutKind.Sequential)]
        internal struct PipeInformation
        {
            public int PipeType;
            public byte PipeId;
            public ushort MaximumPacketSize;
            public byte Interval;
        }

        [DllImport(Dll, CallingConvention = Cc, SetLastError = true)]
        internal static extern bool LstK_Init(out IntPtr deviceList, int flags);

        [DllImport(Dll, CallingConvention = Cc, SetLastError = true)]
        internal static extern bool LstK_Free(IntPtr deviceList);

        [DllImport(Dll, CallingConvention = Cc, SetLastError = true)]
        internal static extern bool LstK_FindByVidPid(IntPtr deviceList, int vid, int pid, out IntPtr deviceInfo);

        [DllImport(Dll, CallingConvention = Cc, SetLastError = true)]
        internal static extern bool UsbK_Init(out IntPtr handle, IntPtr deviceInfo);

        [DllImport(Dll, CallingConvention = Cc, SetLastError = true)]
        internal static extern bool UsbK_Free(IntPtr handle);

        [DllImport(Dll, CallingConvention = Cc, SetLastError = true)]
        internal static extern bool UsbK_QueryPipe(IntPtr handle, byte altSetting, byte pipeIndex, out PipeInformation info);

        [DllImport(Dll, CallingConvention = Cc, SetLastError = true)]
        internal static extern bool UsbK_SetPipePolicy(IntPtr handle, byte pipeId, uint policyType, uint valueLength, ref uint value);

        [DllImport(Dll, CallingConvention = Cc, SetLastError = true)]
        internal static extern bool UsbK_ControlTransfer(IntPtr handle, SetupPacket setup, byte[] buffer, uint length, out uint transferred, IntPtr overlapped);

        [DllImport(Dll, CallingConvention = Cc, SetLastError = true)]
        internal static extern bool UsbK_ReadPipe(IntPtr handle, byte pipeId, byte[] buffer, uint length, out uint transferred, IntPtr overlapped);
    }
}
