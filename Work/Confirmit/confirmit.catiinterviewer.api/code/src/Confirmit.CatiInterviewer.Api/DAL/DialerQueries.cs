using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Serialization;
using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.Providers.Interfaces;
using Confirmit.CatiInterviewer.WorkflowEngine.Exceptions;
using Confirmit.CatiInterviewer.WorkflowEngine.Models;
using Dapper;

namespace Confirmit.CatiInterviewer.Api.DAL
{
    public class DialerQueries : IDialerQueries
    {
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public DialerQueries(ISqlConnectionProvider sqlConnectionProvider)
        {
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        private const string SelectQuery = "SELECT Id, IsActive, DialTypeId as DialType, DialerOperationalStateNotification FROM BvDialers";

        public async Task<DialerInfo> GetAsync(int companyId, int dialerId)
        {
            var query = SelectQuery + " WHERE Id = @Id";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return await connection.QuerySingleOrDefaultAsync<DialerInfo>(query, new { Id = dialerId });
            }
        }

        public async Task<DialerConfigurationParameters> GetDialerConfigurationParameters(int companyId, int dialerId)
        {
            var query = "SELECT ConfigurationParameters FROM BvDialers WHERE Id = @Id";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var xml = await connection.QuerySingleOrDefaultAsync<string>(query, new { Id = dialerId });

                var xmlDocument = new XmlDocument();
                xmlDocument.LoadXml(xml);

                var configurationParameters = xmlDocument.SelectSingleNode("DialerConfigurationParameters");
                if (configurationParameters != null)
                {
                    var supportedPersonModes = configurationParameters.SelectSingleNode("SupportedPersonModes").InnerText;

                    var isReloginNeededOnCampaignChange = bool.Parse(configurationParameters.SelectSingleNode("IsReloginNeededOnCampaignChange").InnerText);
                    var isHangUpSupported = bool.Parse(configurationParameters.SelectSingleNode("IsHangUpSupported").InnerText);
                    var isPauseOrResumePlaybackSupported = bool.Parse(configurationParameters.SelectSingleNode("IsPauseOrResumePlaybackSupported").InnerText);
                    var isToggleAgentListensToPlaybackOrRespondentSupported = bool.Parse(configurationParameters.SelectSingleNode("IsToggleAgentListensToPlaybackOrRespondentSupported").InnerText);
                    var isDynamicExtensionNumberAllowedForLocalAgents = bool.Parse(configurationParameters.SelectSingleNode("IsDynamicExtensionNumberAllowedForLocalAgents").InnerText);
                    var isDynamicExtensionNumberAllowedForRemoteAgents = bool.Parse(configurationParameters.SelectSingleNode("IsDynamicExtensionNumberAllowedForRemoteAgents").InnerText);

                    return new DialerConfigurationParameters(
                        supportedPersonModes,
                        isDynamicExtensionNumberAllowedForLocalAgents,
                        isDynamicExtensionNumberAllowedForRemoteAgents,
                        isToggleAgentListensToPlaybackOrRespondentSupported,
                        isPauseOrResumePlaybackSupported,
                        isHangUpSupported, isReloginNeededOnCampaignChange);
                }
            }

            return new DialerConfigurationParameters();
        }

        public async Task<DialerInfo[]> GetAllAsync(int companyId)
        {
            var query = SelectQuery;

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                return (await connection.QueryAsync<DialerInfo>(query)).ToArray();
            }
        }

        public async Task<int?> GetActiveDialerIdForSurveyAsync(int companyId, int surveyId, DialType dialType, int[] dialerIds)
        {
            var query = "EXEC BvSpGetNextAvailableDialer @SurveyId, @DialType, @DialerIds";

            using (var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId))
            {
                var result = await connection.ExecuteScalarAsync<int?>(query, new { SurveyId = surveyId, DialType = (int)dialType, DialerIds = string.Join(',', dialerIds) });
                return result == -1 ? null : result;
            }
        }
    }
}
