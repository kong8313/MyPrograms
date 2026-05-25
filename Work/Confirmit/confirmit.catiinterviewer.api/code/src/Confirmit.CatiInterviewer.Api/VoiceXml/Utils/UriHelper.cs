using System;
using System.Linq;
using System.Web;
using Confirmit.Extensibility.Sdk.Utils;

namespace Confirmit.CatiInterviewer.Api.VoiceXml.Utils
{
    public static class UriHelper
    {
        public static Uri MergeUriQuery(this Uri uri, Uri uriToGetQueryFrom)
        {
            var query = HttpUtility.ParseQueryString(uri.Query);

            var queryFrom = HttpUtility.ParseQueryString(uriToGetQueryFrom.Query);
            
            foreach (var key in queryFrom.AllKeys.Except(query.AllKeys))
            {
                query.Add(key, queryFrom[key]);
            }

            var uriBuilder = new UriBuilder(uri)
            {
                Query = query.ToNameValueString(EncodingType.None)
            };

            return uriBuilder.Uri;
        }
    }
}