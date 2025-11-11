

namespace Newtonsoft.Json
{
    public static class JsonConvert
    {
        public static string SerializeObject(object value) => "";
        public static string SerializeObject(object value, Formatting formatting) => "";
        public static T DeserializeObject<T>(string value) => default;
    }

    public enum Formatting
    {
        None,
        Indented
    }
}
