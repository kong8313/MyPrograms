using System;
using System.Collections.Generic;
using System.Web;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Services
{
    public class InterviewUrlBuilder
    {
        public const string ReloadParameter = "__catiReload";
        public const string ResumeParameter = "__resume";
        public const string ReviewingParameter = "__reviewing";
        public const string LanguageParameter = "l";

        public static string BuildReviewUrl(string url, int languageId)
        {
            return ChangeUrl(url, languageId,
                new[] { ResumeParameter, ReloadParameter },
                new Dictionary<string, string>
                {
                    {
                        ReviewingParameter, "1"
                    }
                });
        }

        public static string BuildContinueInterviewUrl(string url, int languageId)
        {
            return ChangeUrl(url, languageId,
                new[] { ResumeParameter },
                new Dictionary<string, string>
                {
                    {
                        ReloadParameter, "1"
                    }
                });
        }


        public static string SetLanguageInUrl(string url, int languageId)
        {
            return ChangeUrl(url, languageId);
        }

        private static string ChangeUrl(string interviewUrl, int languageId, string[] paramsToRemove = null, Dictionary<string, string> paramsToAdd = null)
        {
            var uri = new Uri(interviewUrl);
            var parameters = HttpUtility.ParseQueryString(uri.Query);

            if (paramsToRemove != null)
            {
                foreach (var param in paramsToRemove)
                {
                    parameters.Remove(param);
                }
            }

            if (paramsToAdd != null)
            {
                foreach (KeyValuePair<string, string> param in paramsToAdd)
                {
                    parameters.Set(param.Key, param.Value);
                }
            }

            parameters.Set(LanguageParameter, languageId.ToString());

            var uriBuilder = new UriBuilder(uri)
            {
                Query = parameters.ToString()
            };

            return uriBuilder.Uri.ToString();
        }
    }
}