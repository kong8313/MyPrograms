using Confirmit.NetCore.Cati.Framework.Common;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.NetCore.Cati.TestFramework.Data;
using Confirmit.CatiInterviewer.Api.DAL.Interfaces;
using Confirmit.CatiInterviewer.Api.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Mocks
{
    public class MemoryCallTransferQueries : ICallTransferQueries
    {
        private readonly TestContext _context;

        public List<ExternalNumber> ExternalTransferNumbers { get; set; } = new List<ExternalNumber>();

        public MemoryCallTransferQueries(TestContext context)
        {
            _context = context;
            foreach (var externalNumberRef in context.ExternalNumbers)
            {
                ExternalTransferNumbers.Add(externalNumberRef.Value.Data);
            }
        }

        public Task<IEnumerable<ExternalTransferTarget>> GetExternalTransferTargets(int companyId, int surveyId)
        {
            if (companyId == _context.Company.Id)
            {
                var surveyTag = _context.Surveys.FirstOrDefault(survey => survey.Value.SurveyId == surveyId).Key;
                var result = ExternalTransferNumbers
                    .Where(x => x.Assigns.Contains(surveyTag))
                    .Select(x => new ExternalTransferTarget() { TelephoneNumber = x.Phone, Description = x.Description, Hidden = x.Hidden });
                return Task.FromResult(result);
            }
            throw new ArgumentOutOfRangeException("Wrong company id");
        }

        public Task<IEnumerable<InternalTransferTarget>> GetInternalTransferTargets(
            int companyId, int personId, int surveyId, DialType dialTypeId, bool allowTransferToAssignedSurveysOnly, int callCenterId)
        {
            throw new System.NotImplementedException();
        }
    }
}
