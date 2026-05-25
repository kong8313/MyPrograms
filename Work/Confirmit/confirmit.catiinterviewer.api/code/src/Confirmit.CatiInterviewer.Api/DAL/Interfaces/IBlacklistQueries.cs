using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL.Interfaces
{
    public interface IBlacklistQueries
    {
        Task<bool> IsBlacklistEnabled(int companyId, int surveyId);
        Task<bool> IsTelephoneNumberInBlacklist(int companyId, int surveyId, int interviewId);
        Task<bool> IsTelephoneNumberInBlacklist(int companyId, string telephoneNumber);
    }
}
