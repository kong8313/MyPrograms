using Confirmit.NetCore.Cati.Framework.Services;

namespace Confirmit.CatiSupervisor.Api.Domain.Services;

public class SqlTableUpdatedMessagePublisher
{
    private readonly ICatiMessageBrokerService _catiMessageBrokerService;

    public SqlTableUpdatedMessagePublisher(ICatiMessageBrokerService catiMessageBrokerService)
    {
        _catiMessageBrokerService = catiMessageBrokerService;
    }

    public void PublishBvDialersUpdated(int companyId)
    {
        _catiMessageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvDialers");
    }
    
    public void PublishBvScheduleParamUpdated(int companyId)
    {
        _catiMessageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvScheduleParam");
    }
    
    public void PublishBvTimezoneUpdated(int companyId)
    {
        _catiMessageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvTimezone");
    }
    
    public void PublishBvScheduleUpdated(int companyId)
    {
        _catiMessageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvSchedule");
    }
    
    public void PublishBvInboundTelephoneNumberUpdated(int companyId)
    {
        _catiMessageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvInboundTelephoneNumber");
    }
    
    public void PublishBvPersonGroupUpdated(int companyId)
    {
        _catiMessageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvPersonGroup");
    }
    
    public void PublishBvSurveyUpdated(int companyId)
    {
        _catiMessageBrokerService.SendSqlTableUpdatedNotification(companyId, "BvSurvey");
    }
}