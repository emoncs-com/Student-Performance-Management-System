using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Web.Hosting;

namespace StudentPerformanceManagementSystem.Helpers
{
    public static class JsonHelper
    {
        public static List<T> ReadJson<T>(string fileName)
        {
            string path = HostingEnvironment.MapPath("~/Data/" + fileName);

            if (!File.Exists(path))
                return new List<T>();

            string json = File.ReadAllText(path);

            if (string.IsNullOrWhiteSpace(json))
                return new List<T>();

            return JsonConvert.DeserializeObject<List<T>>(json) ?? new List<T>();
        }

        public static void WriteJson<T>(string fileName, List<T> data)
        {
            string path = HostingEnvironment.MapPath("~/Data/" + fileName);

            string json = JsonConvert.SerializeObject(data, Formatting.Indented);

            File.WriteAllText(path, json);
        }
    }
}