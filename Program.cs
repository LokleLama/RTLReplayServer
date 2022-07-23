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

            Console.WriteLine("done");
        }
    }
}
