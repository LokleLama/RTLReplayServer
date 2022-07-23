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

            var headSize = (data[12] >> 2) & 0xFC;

            Data = data.Slice(headSize).ToArray();
        }

        public override string ToString()
        {
            return $"{src} > {dst} ({Data.Length})";
        }
    }
}