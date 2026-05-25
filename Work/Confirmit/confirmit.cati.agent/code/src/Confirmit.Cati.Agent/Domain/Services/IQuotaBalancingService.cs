using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.Models;
using Confirmit.Cati.Agent.Domain.Models.Database;

namespace Confirmit.Cati.Agent.Domain.Services;

public interface IQuotaBalancingService
{
    Task<QuotaBalancingResult> BalanceQuotaIfNeeded(int companyId, int surveyId, string projectId, TimeSpan totalRunPeriod, List<BvQuotaBalancingEntity> quotas);
}