using Confirmit.CatiSupervisor.Api.Common.Utilities;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Models;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public class CallHistoryService(
        CallHistoryQueries callHistoryQueries,
        IUserInfoProvider userInfoProvider)
    {
        public IQueryable<CallHistory> GetCallHistoryIQueryable()
        {
            return callHistoryQueries.GetCallHistoryIQueryable();
        }

        public async IAsyncEnumerable<CallHistory> GetCallHistoryStream(
            string[] surveyIds,
            DateTime? startTime,
            DateTime? endTime)
        {
            int companyId = userInfoProvider.CompanyId;
            using (var reader = await callHistoryQueries.GetReader(companyId, surveyIds, startTime, endTime))
            {
                var data = GetFromReader(reader);
                foreach (var item in data)
                {
                    yield return item;
                }
            }
        }

        public async Task<ResourceCollection<CallHistory>> GetCallHistoryResourceCollection(
            int pageSize,
            int page,
            string[] surveyIds,
            DateTime? startTime,
            DateTime? endTime)
        {
            int companyId = userInfoProvider.CompanyId;
            using (var reader = await callHistoryQueries.GetReader(companyId, pageSize, page, surveyIds, startTime, endTime))
            {
                var data = GetFromReader(reader).ToList();
                var totalCount = await callHistoryQueries.GetCount(companyId, surveyIds, startTime, endTime);
                return new ResourceCollection<CallHistory>()
                {
                    TotalCount = totalCount,
                    ItemCount = data.Count,
                    Items = data
                };
            }
        }

        private IEnumerable<CallHistory> GetFromReader(IDataReader reader)
        {
            var parser = reader.GetRowParser<CallHistory>();

            while (reader.Read())
            {
                yield return parser(reader);
            }
        }
    }
}
