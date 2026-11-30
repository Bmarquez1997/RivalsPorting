using System;
using Newtonsoft.Json;

namespace RivalsPorting.Models.API.Responses;

public class MappingsResponse
{
    [JsonProperty("url")] public string URL;
    [JsonProperty("fileName")] public string Filename;
    [JsonProperty("length")] public long Length;
    [JsonProperty("uploaded")] public DateTime Uploaded;
    [JsonProperty("meta")] public MappingsMeta? Meta;
}

public class MappingsMeta
{
    [JsonProperty("version")] public string Version;
    [JsonProperty("compressionMethod")] public string CompressionMethod;
}