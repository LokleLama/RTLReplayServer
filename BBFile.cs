

namespace RTLReplayServer
{
    public class BBFileWriter{
        private UInt32 MagicNumber = 0x61646262;
        private UInt16 Marker = 0x616d;

        private BinaryWriter _output;

        public BBFileWriter(string filename){
            _output = new BinaryWriter(new FileStream(filename, FileMode.CreateNew));

            _output.Write(MagicNumber);
        }

        public void WritePackage(byte[] data, int count){
            _output.Write(Marker);
            _output.Write(count);
            _output.Write(data, 0, count);
        }
    }
}