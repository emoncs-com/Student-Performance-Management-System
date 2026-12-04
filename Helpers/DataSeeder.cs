using System.IO;
using System.Web.Hosting;

namespace StudentPerformanceManagementSystem.Helpers
{
    /// <summary>
    /// On first start, copies the demo data from ~/App_Data/Seed into ~/App_Data.
    /// Files that already exist are never overwritten, so live data survives redeploys.
    /// Delete a file in App_Data to reset it to the demo data.
    /// </summary>
    public static class DataSeeder
    {
        public static void EnsureData()
        {
            string dataDir = HostingEnvironment.MapPath("~/App_Data");
            string seedDir = Path.Combine(dataDir, "Seed");

            if (!Directory.Exists(seedDir))
                return;

            foreach (string seedFile in Directory.GetFiles(seedDir, "*.json"))
            {
                string target = Path.Combine(dataDir, Path.GetFileName(seedFile));

                try
                {
                    if (!File.Exists(target))
                        File.Copy(seedFile, target);
                }
                catch (IOException)
                {
                    // Read-only App_Data: the app still starts and reads the seed files
                }
                catch (System.UnauthorizedAccessException)
                {
                }
            }
        }
    }
}
