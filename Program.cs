using System;
using Haukcode.PcapngUtils.Common;
using Haukcode.PcapngUtils.PcapNG;

namespace RTLReplayServer // Note: actual namespace depends on the project name.
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello World!");

            var configStr = @"{ ""Filename"": ""FeuerwehrKanal456.pcapng"", ""RTLServerIP"": ""10.1.1.40"", ""RTLServerPort"": 1234 }";

            var config = new PCapData(configStr.ToPCapFileConfig());
        }

        static void reader_OnReadPacketEvent(object context, IPacket packet)
        {
            Console.WriteLine(string.Format($"Packet received {packet.Seconds}.{packet.Microseconds}"));
        }
    }
}
