using System;
using System.ServiceModel;
using System.ServiceModel.Channels;
using System.Threading.Tasks;
using Confirmit.Configuration;
using Microsoft.IdentityModel.Tokens;
using ManagementMultimodeInstance;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.WebServices
{
    public class ManagementService
    {
        private readonly ManagementServiceClient _service;

        public ManagementService(int companyId, string clusterSuffix)
        {
            string url;
            if (!string.IsNullOrEmpty(clusterSuffix))
            {
                url = $"http://cati-backend-{companyId}.{clusterSuffix}/Rel/ManagementMultimodeInstance{companyId}";
            }
            else if (MultimodeService.IsCatiInContainer)
            {
                url = $"http://cati-backend-{companyId}/Rel/ManagementMultimodeInstance{companyId}";
            }
            else
            {
                var defaultUrl = ConfirmitConfiguration.GetStringValue(
                    "MultimodeWebServiceURL",
                    string.Empty);

                url = defaultUrl + companyId;
            }

            var binding = url.StartsWith("https", StringComparison.OrdinalIgnoreCase)
                ? GetBinding<BasicHttpsBinding>()
                : GetBinding<BasicHttpBinding>();

            var customBinding = new CustomBinding(binding);

            _service = new ManagementServiceClient(
                customBinding,
                new EndpointAddress(url));
        }

        private static HttpBindingBase GetBinding<T>() where T : HttpBindingBase, new()
        {
            HttpBindingBase binding = new T
            {
                MaxReceivedMessageSize = 16777216,
                ReaderQuotas = { MaxArrayLength = 2147483647, MaxStringContentLength = 5242880, MaxDepth = 128 }
            };

            return binding;
        }

        public async Task AddRespondent(string projectId, int respondentId, int its)
        {
            await _service.AddRespondentAsync(new AddRespondentRequest(projectId, respondentId, its));
        }
        
        public async Task StartRecording(string projectId, int respondentId, string label)
        {
            await _service.StartRecordingAsync(new StartRecordingRequest(projectId, respondentId, label));
        }
        
        public async Task StopRecording(string projectId, int respondentId, string stopRecordingMode)
        {
            await _service.StopRecordingAsync(new StopRecordingRequest(projectId, respondentId, stopRecordingMode));
        }
        
        private enum FusionDataRoleID
        {
            Cati = 2,
            Cawi = 32,
            Capi = 64
        }

        public async Task SaveInterviewHistoryAndControlData(string projectId, 
            int interviewerId, int interviewId, string status,
            int duration, DateTime endTime, string respondentName,
            string telephoneNumber, int lastChannelId)
        {
            var time = new DateTime(endTime.Year, endTime.Month, endTime.Day, endTime.Hour, endTime.Minute,
                endTime.Second, endTime.Millisecond, DateTimeKind.Local);

            var interviewHistoryData = new InterviewHistoryData
            {
                projectID = projectId,
                respondentPhone = telephoneNumber,
                time = time.ToUniversalTime(),
                interviewID = interviewId,
                status = status,
                appointmentID = 0,
                netDuration = duration,
                grossDuration = duration,
                totalDuration = duration,
                interviewerID = interviewerId,
                roleID = (int)FusionDataRoleID.Cawi
            };

            var interviewControlData = new InterviewControlData
            {
                projectID = projectId,
                interviewID = interviewId,
                respondentName = respondentName,
                respondentPhone = telephoneNumber,
                status = status,
                totalDuration = duration,
                lastCallTime = time.ToUniversalTime(),
                interviewerID = interviewerId,
                roleID = (int)FusionDataRoleID.Cawi,
                lastChannelID = (byte)lastChannelId
            };

            await _service.SaveInterviewHistoryAndControlDataAsync(
                new SaveInterviewHistoryAndControlDataRequest(interviewHistoryData, interviewControlData));
        }
    }
}