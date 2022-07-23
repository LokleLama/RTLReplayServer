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

            var config = configStr.ToPCapFileConfig();
            var packages = new PCapData(config);

            var server = new RTLServer((UInt16)config.RTLServerPort);

            foreach (var pack in packages.Packages)
            {
                if(pack.IPv4.TCP.Data.Length > 128){
                    server.IQPackages.Add(pack.IPv4.TCP.Data);
                }else if(pack.IPv4.TCP.Data.Length == RTLComm.RTLCommandPackage.Size()){
                    RTLComm.RTLCommandPackage cmd = pack.IPv4.TCP.Data;
                    Console.WriteLine($"Data contain command: {cmd}");
                }else if(pack.IPv4.TCP.Data.Length == RTLComm.RTLDongleInfo.Size()){
                    RTLComm.RTLDongleInfo info = pack.IPv4.TCP.Data;
                    Console.WriteLine($"Data contain info: {info}");
                }
            }

            server.Start();

            Console.WriteLine("done");
        }
    }
}
