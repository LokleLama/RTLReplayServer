using System.Diagnostics;
using System.Net;
using System.Net.Sockets;

namespace RTLReplayServer
{
    public class RTLServer
    {
        private RTLComm.RTLDongleInfo _dongleInfo;
        private TcpListener _listener;
        public List<byte[]> IQPackages { get; init; }

        public RTLServer() : this(new RTLComm.RTLDongleInfo(0x05, 0x1D)) { }
        public RTLServer(int port) : this(new RTLComm.RTLDongleInfo(0x05, 0x1D), port) { }
        public RTLServer(RTLComm.RTLDongleInfo typeInfo) : this(typeInfo, 1234) { }
        public RTLServer(RTLComm.RTLDongleInfo typeInfo, int port) : this(typeInfo, 1234, IPAddress.Any) { }
        public RTLServer(RTLComm.RTLDongleInfo typeInfo, int port, IPAddress addr)
        {
            _dongleInfo = typeInfo;
            _listener = new TcpListener(addr, port);
            IQPackages = new List<byte[]>();
        }

        public void Start()
        {
            _listener.Start();

            while(true){
                var client = _listener.AcceptTcpClient();

                var stream = client.GetStream();

                var readTask = new Task(() => {
                    while(true){
                        var tmp = new byte[RTLComm.RTLCommandPackage.Size()];
                        if(stream.Read(tmp, 0, tmp.Length) == tmp.Length){
                            try{
                                RTLComm.RTLCommandPackage pack = tmp;
                                Console.WriteLine($"{pack}");
                            }catch(Exception){
                                Console.WriteLine("received package without meaning");
                            }
                        }else{
                            Console.WriteLine("received package too small");
                        }
                    }
                });

                readTask.Start();

                stream.Write(_dongleInfo, 0, _dongleInfo.Lenght);

                while(true){
                    var stopwatch = new Stopwatch();
                    var bytecount = 0L;
                    stopwatch.Start();
                    foreach (var pack in IQPackages)
                    {
                        stream.Write(pack, 0, pack.Length);
                        bytecount += pack.Length;
                    }
                    stopwatch.Stop();
                    
                    var samplerate = ((float)(bytecount /2)) /stopwatch.Elapsed.TotalSeconds;
                    Console.WriteLine($"Sent {bytecount}bytes in {stopwatch.Elapsed}s this equals to {samplerate}");
                }
            }

            _listener.Stop();
        }
    }
}