using System.Diagnostics.CodeAnalysis;

namespace RTLReplayServer
{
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
            public override bool Equals([NotNullWhen(true)] object? obj)
            {
                if(obj is null) return false;
                var tmp = obj as IP?;
                if(!tmp.HasValue) return false;
                return this.Address == tmp.Value.Address;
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

        public override string ToString()
        {
            if(TCP is not null){
                return $"{src} > {dst} ({TCP})";
            }
            return $"{src} > {dst}";
        }
    }
}