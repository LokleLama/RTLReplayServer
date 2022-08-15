using System.Net.Sockets;

namespace RTLSDR
{
    public class RTL
    {
        public enum SampleRate : int
        {
            SR3_200 = 3200000,
            SR2_800 = 2800000,
            SR2_400 = 2400000,
            SR2_048 = 2048000,
            SR1_920 = 1920000,
            SR1_800 = 1800000,
            SR1_400 = 1400000,
            SR1_024 = 1024000,
            SR0_900 = 900001,
            SR0_250 = 250000
        }
        public enum RTLCommand : byte
        {
            SetFrequency = 0x01,
            SetSampleRate = 0x02,
            SetGainMode = 0x03,
            SetGain = 0x04,
            SetFrequencyCorrection = 0x05,
            SetGainOnStage = 0x06,
            EnableTestMode = 0x07,
            SetAGCMode = 0x08,
            EnableDirectSampling = 0x09,
            TuneOffset = 0x0A,
            RTLXTal = 0x0B,
            TunerXTal = 0x0C,
            SetTunerGainByIndex = 0x0D,
            SetBiasTee = 0x0E
        }

        public struct RTLCommandPackage
        {
            public RTLCommand Command { get; init; }
            public int Data { get; set; }
            public int Length { get{ return Size(); } }

            public RTLCommandPackage(RTLCommand cmd) : this(cmd, 0) { }
            public RTLCommandPackage(SampleRate rate) : this(RTLCommand.SetSampleRate, (int)rate) { }
            public RTLCommandPackage(RTLCommand cmd, int data)
            {
                Command = cmd;
                Data = data;
            }

            public static int Size() { return 5; }

            public SampleRate GetSamplerate(){
                if(!Enum.IsDefined(typeof(SampleRate), Data))
                    throw new ArgumentException();

                return (SampleRate)Data;
            }
            public override string ToString()
            {
                if(Command == RTLCommand.SetSampleRate){
                    return $"{Command}: {GetSamplerate()}";
                }
                return $"{Command}: {Data}";
            }

            public static implicit operator byte[](RTLCommandPackage pack)
            {
                var ret = new byte[Size()];

                ret[0] = (byte)pack.Command;
                
                ret[1] = (byte)((pack.Data >> 24) & 0x00FF);
                ret[2] = (byte)((pack.Data >> 16) & 0x00FF);
                ret[3] = (byte)((pack.Data >> 8) & 0x00FF);
                ret[4] = (byte)((pack.Data) & 0x00FF);

                return ret;
            }
            public static implicit operator RTLCommandPackage(byte[] data)
            {
                if(!Enum.IsDefined(typeof(RTLCommand), data[0]) || data.Length < Size())
                    throw new ArgumentException();

                var param = 0;
                
                param |= (((int)data[1]) << 24);
                param |= (((int)data[2]) << 16);
                param |= (((int)data[3]) << 8);
                param |= (((int)data[4]));

                return new RTLCommandPackage((RTLCommand)data[0], param);
            }
            public static implicit operator RTLCommandPackage(ReadOnlySpan<byte> data)
            {
                if(!Enum.IsDefined(typeof(RTLCommand), data[0]) || data.Length < Size())
                    throw new ArgumentException();

                var param = 0;
                
                param |= (((int)data[1]) << 24);
                param |= (((int)data[2]) << 16);
                param |= (((int)data[3]) << 8);
                param |= (((int)data[4]));

                return new RTLCommandPackage((RTLCommand)data[0], param);
            }
        }

        public struct RTLDongleInfo
        {
            public UInt32 MagicNumber { get; init; }
            public UInt32 TunerType { get; init; }
            public UInt32 TunerGainCount { get; init; }
            public int Length { get{ return Size(); } }

            public RTLDongleInfo(UInt32 type) : this(type, 0) {}
            public RTLDongleInfo(UInt32 type, UInt32 gainCount) : this(0x52544C30, type, gainCount) {}
            private RTLDongleInfo(UInt32 magic, UInt32 type, UInt32 gainCount){
                MagicNumber = magic;
                TunerType = type;
                TunerGainCount = gainCount;
            }
            
            public static int Size() { return 12; }

            public static implicit operator byte[](RTLDongleInfo info)
            {
                var ret = new byte[Size()];
                
                ret[0] = (byte)((info.MagicNumber >> 24) & 0x00FF);
                ret[1] = (byte)((info.MagicNumber >> 16) & 0x00FF);
                ret[2] = (byte)((info.MagicNumber >> 8) & 0x00FF);
                ret[3] = (byte)((info.MagicNumber) & 0x00FF);

                ret[4] = (byte)((info.TunerType >> 24) & 0x00FF);
                ret[5] = (byte)((info.TunerType >> 16) & 0x00FF);
                ret[6] = (byte)((info.TunerType >> 8) & 0x00FF);
                ret[7] = (byte)((info.TunerType) & 0x00FF);

                ret[8]  = (byte)((info.TunerGainCount >> 24) & 0x00FF);
                ret[9]  = (byte)((info.TunerGainCount >> 16) & 0x00FF);
                ret[10] = (byte)((info.TunerGainCount >> 8) & 0x00FF);
                ret[11] = (byte)((info.TunerGainCount) & 0x00FF);

                return ret;
            }
            public static implicit operator RTLDongleInfo(byte[] data)
            {
                if(data.Length < Size())
                    throw new ArgumentException();

                UInt32 magic = 0;
                magic |= (((UInt32)data[0]) << 24);
                magic |= (((UInt32)data[1]) << 16);
                magic |= (((UInt32)data[2]) << 8);
                magic |= (((UInt32)data[3]));

                if(magic != 0x52544C30)
                    throw new ArgumentException();

                UInt32 type = 0;
                type |= (((UInt32)data[4]) << 24);
                type |= (((UInt32)data[5]) << 16);
                type |= (((UInt32)data[6]) << 8);
                type |= (((UInt32)data[7]));

                UInt32 gain = 0;
                gain |= (((UInt32)data[8]) << 24);
                gain |= (((UInt32)data[9]) << 16);
                gain |= (((UInt32)data[10]) << 8);
                gain |= (((UInt32)data[11]));

                return new RTLDongleInfo(magic, type, gain);
            }
            public static implicit operator RTLDongleInfo(ReadOnlySpan<byte> data)
            {
                if(data.Length < Size())
                    throw new ArgumentException();

                UInt32 magic = 0;
                magic |= (((UInt32)data[0]) << 24);
                magic |= (((UInt32)data[1]) << 16);
                magic |= (((UInt32)data[2]) << 8);
                magic |= (((UInt32)data[3]));

                if(magic != 0x52544C30)
                    throw new ArgumentException();

                UInt32 type = 0;
                type |= (((UInt32)data[4]) << 24);
                type |= (((UInt32)data[5]) << 16);
                type |= (((UInt32)data[6]) << 8);
                type |= (((UInt32)data[7]));

                UInt32 gain = 0;
                gain |= (((UInt32)data[8]) << 24);
                gain |= (((UInt32)data[9]) << 16);
                gain |= (((UInt32)data[10]) << 8);
                gain |= (((UInt32)data[11]));

                return new RTLDongleInfo(magic, type, gain);
            }
        }

        public class RTLComm
        {
            private TcpClient _connection;
            private NetworkStream _stream;
            private Action<byte[], int> _receiveAction;
            private Task _receiverTask;
            private bool _receiverRunning;

            public RTLDongleInfo DongleInfo { get; init; }

            public RTLComm(Action<byte[], int> receiveAction, string hostname, UInt16 port = 1234){
                _connection = new TcpClient(hostname, port);

                _stream = _connection.GetStream();

                var tmp = new byte[RTLDongleInfo.Size()];
                if(_stream.Read(tmp, 0, tmp.Length) != tmp.Length){
                    throw new Exception("unable to read dongle information");
                }
                _receiveAction = receiveAction;
            }

            public void SendCommand(RTLCommandPackage cmd){
                _stream.Write(cmd, 0, cmd.Length);
            }
            public void SendCommand(RTLCommand cmd, int data){
                SendCommand(new RTLCommandPackage(cmd, data));
            }
            public void SendCommand(SampleRate samplerate){
                SendCommand(new RTLCommandPackage(samplerate));
            }

            public void StartReceiver(){
                _receiverTask = new Task(() => {
                    var buffer = new byte[2048];
                    while(_receiverRunning){
                        var read = _stream.Read(buffer, 0, buffer.Length);
                        _receiveAction(buffer, read);
                    }
                });
                _receiverRunning = true;
                _receiverTask.Start();
            }

            public void StopReceiver(){
                _receiverRunning = false;
            }
        }
    }
}