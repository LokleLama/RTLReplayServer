using System.Text.Json;

namespace RTLReplayServer
{
    public enum PCapFileType
    {
        unknown,
        PCap,
        PCapNG
    }

    public class PCapFileConfig
    {
        public string Filename;
        public PCapFileType Filetype;
        public string RTLServerIP;
        public UInt16? RTLServerPort;
        public string RTLClientIP;
    }

    public static class PCapFileConfigExtension
    {
        public static PCapFileConfig ToPCapFileConfig(this Stream input)
        {
            return JsonDocument.Parse(input).RootElement.ToPCapFileConfig();
        }
        public static PCapFileConfig ToPCapFileConfig(this string input)
        {
            return JsonDocument.Parse(input).RootElement.ToPCapFileConfig();
        }
        public static PCapFileConfig ToPCapFileConfig(this JsonElement input)
        {
            PCapFileConfig config = new PCapFileConfig();

            FillStringFields(config, input);
            FillUInt16Fields(config, input);

            JsonElement element;
            var ftype = "unknown";
            if(input.TryGetProperty("Filetype", out element)){
                ftype = element.GetString().ToLower();
            }else{
                ftype = config.Filename.Substring(config.Filename.LastIndexOf('.') +1).ToLower();
            }
            var dict = Enum.GetValues(typeof(PCapFileType)).Cast<PCapFileType>().ToDictionary(x => x.ToString().ToLower(), x => x);
            if(dict.ContainsKey(ftype)){
                config.Filetype = dict[ftype];
            }else{
                config.Filetype = PCapFileType.unknown;
            }

            return config;
        }

        private static void FillStringFields(PCapFileConfig config, JsonElement node)
        {
            foreach (var field in typeof(PCapFileConfig).GetFields().Where(x => x.FieldType == typeof(string)))
            {
                JsonElement element;
                if(node.TryGetProperty(field.Name, out element)){
                    field.SetValue(config, element.GetString());
                }
            }
        }

        private static void FillUInt16Fields(PCapFileConfig config, JsonElement node)
        {
            foreach (var field in typeof(PCapFileConfig).GetFields().Where(x => x.FieldType == typeof(UInt16?)))
            {
                JsonElement element;
                if(node.TryGetProperty(field.Name, out element)){
                    field.SetValue(config, element.GetUInt16());
                }
            }
        }
    }
}