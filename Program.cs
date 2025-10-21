using System;
using argEvaluation;
using Haukcode.PcapngUtils.Common;
using Haukcode.PcapngUtils.PcapNG;
using RTLSDR;
using static RTLSDR.RTL;

namespace RTLReplayServer // Note: actual namespace depends on the project name.
{
    internal class Program
    {
        private struct Config
        {
            public enum Mode{
                Server = 0,
                Client,
                Relay
            };
            public enum Filetype{
                Invalid,
                PCap,
                BaseBandData
            };
            private Filetype _filetype;

            public Mode mode;
            public string IPAddress;
            public string filename;
            public Filetype filetype { 
                get{
                    if(_filetype != Filetype.Invalid){
                        return _filetype;
                    }
                    return estimateFiletype(filename);
                }
                set{
                    _filetype = value;
                }
            }
            public PCapFileConfig fileconfig;

            private Filetype estimateFiletype(string filename){
                var ending = filename.Split('.', StringSplitOptions.RemoveEmptyEntries).Last().ToLower();

                if(ending == "pcap") return Filetype.PCap;
                if(ending == "pcapng") return Filetype.PCap;
                if(ending == "bbdata") return Filetype.BaseBandData;
                return Filetype.Invalid;
            }
        }

        private static bool keepRunning = true;
        static void Main(string[] args)
        {
            var config = new Config();
            var arguments = new argEval();
            arguments.Add(new argParameter<string>("client", 'c', "Enables the Client Mode", x => { config.mode = Config.Mode.Client; config.IPAddress = x; }));
            arguments.Add(new argParameter("server", 's', "Enables the Server Mode", () => config.mode = Config.Mode.Server));
            arguments.Add(new argParameter<string>("relay", 'r', "Enables the Relay Mode", x => { config.mode = Config.Mode.Relay; config.IPAddress = x;}));

            arguments.Add(new argParameter<string>("output", 'o', "Specifies the output file in client or relais mode", x => config.filename = x));
            arguments.Add(new argParameter<string>("input", 'i', "Specifies the input file name in server mode", x => config.filename = x));

            arguments.Evaluate(args);

            switch(config.mode){
                case Config.Mode.Server: ServerMode(config); break;
                case Config.Mode.Client: ClientMode(config); break;
                case Config.Mode.Relay: RelayMode(config); break;
                default: Console.Error.WriteLine("Mode is unspecified!"); break;
            }
        }

        static void ClientMode(Config config)
        {
            if(config.filetype != Config.Filetype.BaseBandData){
                Console.Error.WriteLine($"Ouput file format not supported: {config.filetype}");
                return;
            }

            if(config.IPAddress == string.Empty){
                Console.Error.WriteLine("IP Address not specified!");
                return;
            }

            Console.CancelKeyPress += (object? sender, ConsoleCancelEventArgs e) => {
                if(!Program.keepRunning){
                    e.Cancel = true;
                }
                Program.keepRunning = false;
            };

            var IP = config.IPAddress;
            ushort port = 1234;
            if(config.IPAddress.Contains(':')){
                var tmp = config.IPAddress.Split(':');
                if(tmp.Length != 2){
                    Console.Error.WriteLine("Wrong Argument Count for IP");
                    return;
                }
                IP = tmp[0];
                port = ushort.Parse(tmp[1]);
            }

            var output = new BBFileWriter(config.filename);
            var client = new RTLComm((data, count) => {
                output.WritePackage(data, count);
            }, IP, port);

            client.StartReceiver();

            client.SendCommand(SampleRate.SR2_048);
            client.SendCommand(RTLCommand.SetFrequencyCorrection, 0);
            client.SendCommand(RTLCommand.SetFrequency, 159500000);
            client.SendCommand(RTLCommand.SetAGCMode, 1);
            client.SendCommand(RTLCommand.SetGainMode, 1);
            client.SendCommand(RTLCommand.SetTunerGainByIndex, 0);
            client.SendCommand(RTLCommand.SetGainMode, 0);

            while(Program.keepRunning){
                Thread.Sleep(100);
            }

            client.StopReceiver();
        }

        static void RelayMode(Config config)
        {
            Console.WriteLine("Not yet implemented");

            try{
                var input = new BBFileReader(config.filename);
                while(true){
                    var tmp = input.ReadPackage();
                    if(tmp[0] == 'R' && tmp[1] == 'T' && tmp[2] == 'L'){
                        Console.WriteLine("Found Welcome Message");
                    }else{
                        Console.WriteLine($"read package with size {tmp.Length}");
                    }
                }
            }catch(Exception){
                Console.WriteLine("File Done");
            }
        }

        static void ServerMode(Config config)
        {
            var configStr = @"{ ""Filename"": ""FeuerwehrKanal456.pcapng"", ""RTLServerIP"": ""10.1.1.40"", ""RTLServerPort"": 1234 }";

            config.fileconfig = configStr.ToPCapFileConfig();
            var packages = new PCapData(config.fileconfig);

            var server = new RTLServer((UInt16)config.fileconfig.RTLServerPort);

            foreach (var pack in packages.Packages)
            {
                if(pack.IPv4.TCP.Data.Length > 128){
                    server.IQPackages.Add(pack.IPv4.TCP.Data);
                }else if(pack.IPv4.TCP.Data.Length == RTL.RTLCommandPackage.Size()){
                    RTL.RTLCommandPackage cmd = pack.IPv4.TCP.Data;
                    Console.WriteLine($"Data contain command: {cmd}");
                }else if(pack.IPv4.TCP.Data.Length == RTL.RTLDongleInfo.Size()){
                    RTL.RTLDongleInfo info = pack.IPv4.TCP.Data;
                    Console.WriteLine($"Data contain info: {info}");
                }
            }

            server.Start();

            Console.WriteLine("done");
        }
    }
}
