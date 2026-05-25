using System.Threading;
using Confirmit.NetCore.Common;
using Confirmit.RabbitMQ.Client;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.NetCore.Cati.Framework.Services
{
    public interface ICatiMessageBrokerService
    {
        void SendSqlTableUpdatedNotification(int companyId, string tableName);
    }

    public class CatiMessageBrokerService(
        IExchangeMessageEmitter exchangeMessageEmitter,
        IConfirmitScopeContext scopeContext) : ICatiMessageBrokerService
    {
        private const string ExchangeNameBackendSqlTableUpdated = "Confirmit.Cati.Backend.SqlTableUpdated";

        public static void Register(IServiceCollection services)
        {
            services.AddMessageBusSupport();
            services.AddExchangeMessageEmitter();
            
            services.AddExchangeAndEmitterForMessage<SqlTableUpdatedNotificationData>(ExchangeNameBackendSqlTableUpdated);
        }

        public record SqlTableUpdatedNotificationData(string TableName);

        public void SendSqlTableUpdatedNotification(int companyId, string tableName)
        {
            var notificationMessage = new SqlTableUpdatedNotificationData(tableName);
            
            exchangeMessageEmitter.Emit(ExchangeNameBackendSqlTableUpdated, notificationMessage, new MessageCorrelationId(scopeContext),
                companyId.ToString(), null, CancellationToken.None);
        }
    }
}