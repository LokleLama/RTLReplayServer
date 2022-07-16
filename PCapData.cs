using Haukcode.PcapngUtils;
using Haukcode.PcapngUtils.Common;
using Haukcode.PcapngUtils.PcapNG;

namespace RTLReplayServer
{
    public class TCPPackage
    {
        public UInt16 src {get; init;}
        public UInt16 dst {get; init;}

        public byte[] Data {get; init;}

        public TCPPackage(ReadOnlySpan<byte> data){
            src = (UInt16)(((UInt16)data[0]) << 8 | data[1]);
            dst = (UInt16)(((UInt16)data[2]) << 8 | data[3]);

            Data = data.Slice(20).ToArray();
        }
    }
    public class IPv4Package
    {
        public readonly struct IP{
            public readonly UInt32 Address;

            public IP(UInt32 address){
                this.Address = address;
            }

            public override string ToString()
            {
                var a = (Address >> 24) & 0x00FF;
                var b = (Address >> 16) & 0x00FF;
                var c = (Address >> 8) & 0x00FF;
                var d = (Address) & 0x00FF;
                return $"{a}.{b}.{c}.{d}";
            }

            public static implicit operator IP(ReadOnlySpan<byte> data){
                var ip = ((UInt32)data[0]) << 3*8;
                ip |= ((UInt32)data[1]) << 2*8;
                ip |= ((UInt32)data[2]) << 1*8;
                ip |= ((UInt32)data[3]) << 0*8;

                return new IP(ip);
            }

            public static implicit operator IP(string data){
                var element = data.Split('.');
                var ip = UInt32.Parse(element[0]) << 3*8;
                ip |= UInt32.Parse(element[1]) << 2*8;
                ip |= UInt32.Parse(element[2]) << 1*8;
                ip |= UInt32.Parse(element[3]) << 0*8;
                return new IP(ip);
            }

            public static bool operator ==(IP a, IP b) => a.Address == b.Address;
            public static bool operator !=(IP a, IP b) => a.Address != b.Address;
        }
    
        public IP src {get; init;}
        public IP dst {get; init;}

        public UInt16 Identification {get; init;}
        public byte TTL {get; init;}

        public TCPPackage TCP {get; init; }

        public IPv4Package(ReadOnlySpan<byte> data){
            var version    = data[0];
            var service    = data[1];
            var length     = ((UInt16)data[2]) << 8 | data[3];
            Identification = (UInt16)(((UInt16)data[4]) << 8 | data[5]);
            var flags      = ((UInt16)data[6]) << 8 | data[7];
            TTL            = data[8];
            var proto      = data[9];
            var checksum   = ((UInt16)data[10]) << 8 | data[11];
            src = data.Slice(12, 4);
            dst = data.Slice(16, 4);
            TCP = new TCPPackage(data.Slice(20, data.Length -20));
        }
    }
    public class EthernetPackage
    {
        public readonly struct Mac
        {
            public readonly UInt64 Address;

            public Mac(UInt64 address){
                this.Address = address;
            }

            public override string ToString()
            {
                var a = (Address >> 40) & 0x00FF;
                var b = (Address >> 32) & 0x00FF;
                var c = (Address >> 24) & 0x00FF;
                var d = (Address >> 16) & 0x00FF;
                var e = (Address >> 8) & 0x00FF;
                var f = (Address) & 0x00FF;
                return $"{a:X2}:{b:X2}:{c:X2}:{d:X2}:{e:X2}:{f:X2}";
            }

            public static implicit operator Mac(ReadOnlySpan<byte> data){
                var Mac = ((UInt64)data[0]) << 5*8;
                Mac |= ((UInt64)data[1]) << 4*8;
                Mac |= ((UInt64)data[2]) << 3*8;
                Mac |= ((UInt64)data[3]) << 2*8;
                Mac |= ((UInt64)data[4]) << 1*8;
                Mac |= ((UInt64)data[5]) << 0*8;

                return new Mac(Mac);
            }

            public static bool operator ==(Mac a, Mac b) => a.Address == b.Address;
            public static bool operator !=(Mac a, Mac b) => a.Address != b.Address;
        }

        public Mac src {get; init;}
        public Mac dst {get; init;}

        public IPv4Package IPv4{get; init;}
        public EthernetPackage(ReadOnlySpan<byte> data){
            dst = data.Slice(0, 6);
            src = data.Slice(6, 6);

            var type = ((int)data[12]) << 8 | ((int)data[13]);
            if(type == 0x0800){
                IPv4 = new IPv4Package(data.Slice(14, data.Length -14));
            }
        }
    }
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

                    if(serverIP is not null){
                        if(!(tcpip.IPv4.src == serverIP || tcpip.IPv4.dst == serverIP)){
                            valid = false;
                        }
                    }

                    if(clientIP is not null){
                        if(!(tcpip.IPv4.src == clientIP || tcpip.IPv4.dst == clientIP)){
                            valid = false;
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
                        _packages.Add(tcpip);
                        Console.WriteLine($"{packet.Seconds -seconds}.{packet.Microseconds}: {tcpip.IPv4.TCP.Data.Length}");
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