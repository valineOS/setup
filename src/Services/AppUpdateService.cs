using System;
using System.Net;
using System.Web.Script.Serialization;

namespace ValineOS.Setup.Services
{
    public sealed class AppUpdateInfo
    {
        public string Version { get; set; }
        public string Url { get; set; }
        public string Notes { get; set; }
        public bool Available { get; set; }
        public string Error { get; set; }

        public AppUpdateInfo()
        {
            Version = "";
            Url = "";
            Notes = "";
            Error = "";
        }
    }

    public static partial class AppUpdateService
    {
        public const string CurrentVersion = "0.1.0";
        public const string ManifestUrl = "https://github.com/valineOS/setup/releases/latest/download/update.json";

        public static AppUpdateInfo Check()
        {
            AppUpdateInfo info = new AppUpdateInfo();
            try
            {
                ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
                using (WebClient wc = new WebClient())
                {
                    wc.Headers["User-Agent"] = "valineOS-setup";
                    string json = wc.DownloadString(ManifestUrl);
                    JavaScriptSerializer js = new JavaScriptSerializer();
                    AppUpdateInfo remote = js.Deserialize<AppUpdateInfo>(json);
                    if (remote != null)
                    {
                        info.Version = remote.Version;
                        info.Url = remote.Url;
                        info.Notes = remote.Notes;
                        info.Available = Compare(remote.Version, CurrentVersion) > 0;
                    }
                }
            }
            catch (Exception ex) { info.Error = ex.Message; }
            return info;
        }

        private static int Compare(string a, string b)
        {
            Version va, vb;
            if (Version.TryParse(a, out va) && Version.TryParse(b, out vb)) return va.CompareTo(vb);
            return string.Compare(a, b, StringComparison.OrdinalIgnoreCase);
        }
    }
}
