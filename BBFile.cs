

namespace RTLReplayServer
{
    internal class BBFileConstants{
        public static readonly UInt32 MagicNumber = 0x61646262;
        public static readonly UInt16 Marker = 0x616d;
    }
    public class BBFileWriter{
        private BinaryWriter _output;

        public BBFileWriter(string filename){
            _output = new BinaryWriter(new FileStream(filename, FileMode.CreateNew));

            _output.Write(BBFileConstants.MagicNumber);
        }

        public void WritePackage(byte[] data, int count){
            _output.Write(BBFileConstants.Marker);
            _output.Write(count);
            _output.Write(data, 0, count);
        }
    }

    public class BBFileReader{
        private BinaryReader _input;

        public BBFileReader(string filename){
            _input= new BinaryReader(new FileStream(filename, FileMode.Open));
            if(_input.ReadUInt32() != BBFileConstants.MagicNumber){
                _input.Close();
                throw new InvalidDataException("Magic Number not present in file");
            }
        }

        public byte[] ReadPackage(){
            while(_input.ReadUInt16() != BBFileConstants.Marker){
                _input.BaseStream.Seek(-1, SeekOrigin.Current);
            }

            var size = _input.ReadInt32();

            return _input.ReadBytes(size);
        }
    }
}