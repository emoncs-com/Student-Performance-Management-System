using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Web.Hosting;

namespace StudentPerformanceManagementSystem.Helpers
{
    /// <summary>
    /// Reads and writes the JSON data files in ~/App_Data.
    /// App_Data is never served to browsers by IIS, so the files stay private.
    /// </summary>
    public static class JsonHelper
    {
        private const string DataFolder = "~/App_Data/";

        // One lock for all files keeps concurrent requests from corrupting data
        private static readonly object FileLock = new object();

        public static List<T> ReadJson<T>(string fileName)
        {
            string path = HostingEnvironment.MapPath(DataFolder + fileName);

            lock (FileLock)
            {
                // Not seeded yet (e.g. App_Data not writable): fall back to the demo data
                if (!File.Exists(path))
                    path = HostingEnvironment.MapPath(DataFolder + "Seed/" + fileName);

                if (!File.Exists(path))
                    return new List<T>();

                string json = File.ReadAllText(path);

                if (string.IsNullOrWhiteSpace(json))
                    return new List<T>();

                return JsonConvert.DeserializeObject<List<T>>(json) ?? new List<T>();
            }
        }

        public static void WriteJson<T>(string fileName, List<T> data)
        {
            string path = HostingEnvironment.MapPath(DataFolder + fileName);
            string json = JsonConvert.SerializeObject(data, Formatting.Indented);

            lock (FileLock)
            {
                Directory.CreateDirectory(Path.GetDirectoryName(path));

                // Write to a temp file first, then swap, so a crash never leaves half a file
                string temp = path + ".tmp";
                File.WriteAllText(temp, json);

                File.Copy(temp, path, true);
                File.Delete(temp);
            }
        }
    }
}
