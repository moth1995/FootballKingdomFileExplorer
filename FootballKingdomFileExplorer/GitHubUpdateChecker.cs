using System;
using System.IO;
using System.Net;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text;

namespace FootballKingdomFileExplorer
{
    internal static class GitHubUpdateChecker
    {
        [DataContract]
        private sealed class GitHubRelease
        {
            [DataMember(Name = "tag_name")]
            public string TagName { get; set; }

            [DataMember(Name = "html_url")]
            public string HtmlUrl { get; set; }
        }

        internal sealed class UpdateResult
        {
            public bool HasUpdate;
            public Version CurrentVersion;
            public Version LatestVersion;
            public string LatestTag;
            public string ReleaseUrl;
        }

        public static UpdateResult CheckLatestRelease(
            string owner,
            string repo,
            Version currentVersion)
        {
            if (string.IsNullOrEmpty(owner))
                throw new ArgumentException("owner is null or empty");

            if (string.IsNullOrEmpty(repo))
                throw new ArgumentException("repo is null or empty");

            if (currentVersion == null)
                throw new ArgumentNullException("currentVersion");

            ValidateFourPartVersion(currentVersion, "currentVersion");

            EnableTls12();

            string url =
                "https://api.github.com/repos/" +
                owner + "/" + repo + "/releases/latest";

            string json = DownloadJson(url);

            GitHubRelease release = Deserialize(json);

            if (string.IsNullOrEmpty(release.TagName))
                throw new InvalidOperationException("GitHub release has empty tag_name.");

            Version latestVersion = ParseFourPartTag(release.TagName);

            UpdateResult result = new UpdateResult();
            result.CurrentVersion = currentVersion;
            result.LatestVersion = latestVersion;
            result.LatestTag = release.TagName;
            result.ReleaseUrl = release.HtmlUrl;
            result.HasUpdate = latestVersion > currentVersion;

            return result;
        }

        private static void EnableTls12()
        {
            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            }
            catch
            {
            }
        }

        private static string DownloadJson(string url)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.UserAgent = "FootballKingdomFileExplorer";
            req.Accept = "application/vnd.github+json";

            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            using (Stream s = resp.GetResponseStream())
            using (StreamReader r = new StreamReader(s, Encoding.UTF8))
            {
                return r.ReadToEnd();
            }
        }

        private static GitHubRelease Deserialize(string json)
        {
            if (string.IsNullOrEmpty(json))
                throw new InvalidOperationException("GitHub response is empty.");

            using (MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(json)))
            {
                DataContractJsonSerializer ser =
                    new DataContractJsonSerializer(typeof(GitHubRelease));

                object obj = ser.ReadObject(ms);

                GitHubRelease rel = obj as GitHubRelease;
                if (rel == null)
                    throw new InvalidOperationException("Invalid GitHub JSON format.");

                return rel;
            }
        }

        private static Version ParseFourPartTag(string tag)
        {
            string s = tag.Trim();

            if (s.StartsWith("v", StringComparison.OrdinalIgnoreCase))
                s = s.Substring(1);

            if (!TryParseVersion(s, out Version v))
                throw new InvalidOperationException("Invalid version tag: " + s);

            ValidateFourPartVersion(v, "tag_name (" + tag + ")");
            return v;
        }
        public static bool TryParseVersion(string input, out Version result)
        {
            result = null;
            try
            {
                result = new Version(input);
                return true;
            }
            catch (ArgumentException)
            {
                return false;
            }
            catch (FormatException)
            {
                return false;
            }
            catch (OverflowException)
            {
                return false;
            }
        }
        private static void ValidateFourPartVersion(Version v, string name)
        {
            if (v.Major < 0 || v.Minor < 0 || v.Build < 0 || v.Revision < 0)
            {
                throw new InvalidOperationException(
                    "Version must contain 4 components (Major.Minor.Build.Revision): " +
                    name + " = " + v.ToString());
            }
        }
    }
}
