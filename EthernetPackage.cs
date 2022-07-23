using System.Diagnostics.CodeAnalysis;

namespace RTLReplayServer
{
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
            public override bool Equals([NotNullWhen(true)] object? obj)
            {
                if(obj is null) return false;
                var tmp = obj as Mac?;
                if(!tmp.HasValue) return false;
                return this.Address == tmp.Value.Address;
            }

            public static bool operator ==(Mac a, Mac b) => a.Address == b.Address;
            public static bool operator !=(Mac a, Mac b) => a.Address != b.Address;
        }

        public Mac src {get; init;}
        public Mac dst {get; init;}
        public UInt16 type {get; init;}

        public IPv4Package IPv4{get; init;}
        public EthernetPackage(ReadOnlySpan<byte> data){
            dst = data.Slice(0, 6);
            src = data.Slice(6, 6);

            type = (UInt16)(((UInt16)data[12]) << 8 | ((UInt16)data[13]));
            if(type == 0x0800){
                IPv4 = new IPv4Package(data.Slice(14, data.Length -14));
            }
        }

        public override string ToString()
        {
            if(IPv4 is not null){
                return IPv4.ToString();
            }
            return $"{src} > {dst} (type: 0x{type:X4})";
        }
    }
}