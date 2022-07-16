using Haukcode.PcapngUtils;
using Haukcode.PcapngUtils.Common;
using Haukcode.PcapngUtils.PcapNG;

namespace RTLReplayServer
{
    public class PCapData
    {
        private List<EthernetPackage> _packages = new List<EthernetPackage>();

        public PCapData(PCapFileConfig config)
        {
            using (var reader = IReaderFactory.GetReader(config.Filename))
            {
                var token = new CancellationToken();

                IPv4Package.IP? serverIP = null;
                IPv4Package.IP? clientIP = null;

                if(config.RTLServerIP is not null){
                    serverIP = config.RTLServerIP;
                }
                if(config.RTLClientIP is not null){
                    clientIP = config.RTLClientIP;
                }

                uint seconds = 0;
                CommonDelegates.ReadPacketEventDelegate handler = (obj, packet) =>
                {
                    var tcpip = new EthernetPackage(packet.Data);
                    var valid = true;
                    var fromServer = false;

                    if(serverIP is not null){
                        if(!(tcpip.IPv4.src == serverIP || tcpip.IPv4.dst == serverIP)){
                            valid = false;
                        }else if(tcpip.IPv4.src == serverIP){
                            fromServer = true;
                        }
                    }

                    if(clientIP is not null){
                        if(!(tcpip.IPv4.src == clientIP || tcpip.IPv4.dst == clientIP)){
                            valid = false;
                        }else if(tcpip.IPv4.dst == clientIP){
                            fromServer = true;
                        }
                    }

                    if(config.RTLServerPort is not null){
                        if(tcpip.IPv4.TCP.src != config.RTLServerPort && tcpip.IPv4.TCP.dst != config.RTLServerPort){
                            valid = false;
                        }
                    }

                    if(valid){
                        if(seconds == 0){
                            seconds = packet.Seconds;
                        }
                        if(tcpip.IPv4.TCP.Data.Length > 0){
                            _packages.Add(tcpip);
                            if(fromServer)
                                Console.WriteLine($"{packet.Seconds -seconds}.{packet.Microseconds}: {tcpip.IPv4.TCP.Data.Length} {tcpip.IPv4.src} > {tcpip.IPv4.dst}");
                            else
                                Console.WriteLine($"{packet.Seconds -seconds}.{packet.Microseconds}: {tcpip.IPv4.TCP.Data.Length} {tcpip.IPv4.dst} < {tcpip.IPv4.src}");
                        }
                    }
                };
                reader.OnReadPacketEvent += handler;
                reader.ReadPackets(token);
                reader.OnReadPacketEvent -= handler;
            }
        }

        private bool FilterPackage(PCapFileConfig config, EthernetPackage package)
        {
            return false;
        }
    }
}