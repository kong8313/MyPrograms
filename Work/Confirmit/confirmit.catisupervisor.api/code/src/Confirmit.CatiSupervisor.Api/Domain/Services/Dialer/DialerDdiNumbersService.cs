using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Handmade;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.ActivityEvents;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Microsoft.EntityFrameworkCore;
using MultimodeSupervisorService;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Dialer
{
    public class DialerDdiNumbersService
    {
        private readonly CatiDatabaseContext _databaseContext;
        private readonly ISupervisorService _supervisorService;
        private readonly ActivityLogService _activityLog;
        private readonly SqlTableUpdatedMessagePublisher _sqlTableUpdatedMessagePublisher;
        private readonly IUserInfoProvider _userInfoProvider;

        public DialerDdiNumbersService(CatiDatabaseContext databaseContext,
            ISupervisorService supervisorService,
            ActivityLogService activityLog,
            SqlTableUpdatedMessagePublisher sqlTableUpdatedMessagePublisher,
            IUserInfoProvider userInfoProvider)
        {
            _databaseContext = databaseContext;
            _supervisorService = supervisorService;
            _activityLog = activityLog;
            _sqlTableUpdatedMessagePublisher = sqlTableUpdatedMessagePublisher;
            _userInfoProvider = userInfoProvider;
        }

        public async Task<BvInboundTelephoneNumber[]> GetAllAsync()
        {
            return await _databaseContext.BvInboundTelephoneNumber.ToArrayAsync();
        }
        
        public async Task<BvInboundTelephoneNumber[]> GetBySurveyId(int surveyId)
        {
            return await _databaseContext.BvInboundTelephoneNumber.Where(x=>x.SurveyId == surveyId).ToArrayAsync();
        }

        public async Task InsertAsync(BvInboundTelephoneNumber model)
        {
            var evt = new AddDdiNumberEvent(model.TelephoneNumber);

            _databaseContext.BvInboundTelephoneNumber.Add(model);

            await _databaseContext.SaveChangesAsync();
            _sqlTableUpdatedMessagePublisher.PublishBvInboundTelephoneNumberUpdated(_userInfoProvider.CompanyId);

            await _supervisorService.ConfigureInboundDdiNumbersAsync(model.DialerId);

            await _activityLog.SaveAsync(evt);
        }

        public async Task DeleteAsync(string telephoneNumber)
        {
            var evt = new DeleteDdiNumberEvent(telephoneNumber);

            var toRemove = await _databaseContext.BvInboundTelephoneNumber.SingleAsync(x => x.TelephoneNumber == telephoneNumber);

            _databaseContext.BvInboundTelephoneNumber.Remove(toRemove);

            await _databaseContext.SaveChangesAsync();
            _sqlTableUpdatedMessagePublisher.PublishBvInboundTelephoneNumberUpdated(_userInfoProvider.CompanyId);

            await _activityLog.SaveAsync(evt);
        }
    }
}