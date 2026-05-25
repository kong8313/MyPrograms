using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface ICallTransferQueries
    {
        Task<IEnumerable<InternalTransferTarget>> GetInternalTransferTargets(
            int companyId, int personId, int surveyId, DialType dialTypeId, bool allowTransferToAssignedSurveysOnly, int callCenterId);
        Task<IEnumerable<ExternalTransferTarget>> GetExternalTransferTargets(int companyId, int surveyId);
    }
}
