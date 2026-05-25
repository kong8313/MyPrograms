using System;
using System.Net;
using System.Runtime.Caching;

namespace Confirmit.CatiInterviewer.Api.VoiceXml.Utils
{
    public class RemoteFile : IRemoteFile
    {
        private const int ReloadCacheTimeInMin = 30;

        public bool Exists(string url)
        {
            var cachedObject = MemoryCache.Default[url];

            if (cachedObject != null)
            {
                return true;
            }

            HttpWebResponse response = null;
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "HEAD";

                response = (HttpWebResponse)request.GetResponse();

                MemoryCache.Default.Add(url, true, DateTime.Now.AddMinutes(ReloadCacheTimeInMin));
                return true;
            }
            catch (WebException)
            {
                return false;
            }
            finally
            {
                if (response != null)
                {
                    response.Close();
                }
            }
        }
    }
}