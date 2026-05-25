using System.Collections.Generic;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Dapper;

namespace Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database
{
    public class DialersQueries
    {
        private readonly CatiDatabaseContext _databaseContext;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;

        public DialersQueries (CatiDatabaseContext databaseContext, ISqlConnectionProvider sqlConnectionProvider)
        {
            _databaseContext = databaseContext;
            _sqlConnectionProvider = sqlConnectionProvider;
        }

        public async Task<BvDialers> TryGetByIdAsync(int dialerId)
        {
            return await _databaseContext.BvDialers.FirstOrDefaultAsync(x => x.Id == dialerId);
        }

        public async Task<IEnumerable<BvDialers>> GetAllDialers(int companyId)
        {
            const string query = "SELECT * FROM BvDialers";

            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            return await connection.QueryAsync<BvDialers>(query);
        }

        public async Task<BvDialers> AddAsync(BvDialers dialer)
        {
            await _databaseContext.BvDialers.AddAsync(dialer);
            await _databaseContext.SaveChangesAsync();
            return dialer;
        }

        public async Task<bool> UpdateAsync(BvDialers dialerFromDB, BvDialers newDialerData)
        {
            SetNewProperties(dialerFromDB, newDialerData);
            _databaseContext.BvDialers.Update(dialerFromDB);
            await _databaseContext.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int dialerId)
        {
            var dialer = await TryGetByIdAsync(dialerId);
            if (dialer == null)
            {
                return false;
            }

            _databaseContext.BvDialers.Remove(dialer);
            await _databaseContext.SaveChangesAsync();
            return true;
        }

        public async Task ChangeDialerAvailabilityAsync(int companyId, int dialerId, bool isActive)
        {
            const string query = "UPDATE BvDialers SET IsActive = @IsActive, ExpectedState = @ExpectedState WHERE Id = @DialerId";
            
            var expectedState = isActive ? (int)DialerStatus.ConnectedAndActivated : (int)DialerStatus.ConnectedAndDeactivated;
            
            await using var connection = _sqlConnectionProvider.GetConnectionForSpecificCompany(companyId);
            await connection.ExecuteAsync(query, new {
                IsActive = isActive,
                ExpectedState = expectedState,
                DialerId = dialerId
            });
        }

        private static void SetNewProperties(BvDialers oldDialerData, BvDialers newDialerData)
        {
            oldDialerData.Name = newDialerData.Name;
            oldDialerData.TenantId = newDialerData.TenantId;
            oldDialerData.DialerConfigurationTypeId = newDialerData.DialerConfigurationTypeId;
            oldDialerData.DialTypeId = newDialerData.DialTypeId;
            oldDialerData.IsActive = newDialerData.IsActive;
            oldDialerData.WhiteList = newDialerData.WhiteList;
            oldDialerData.ConnectionParameters = newDialerData.ConnectionParameters;
            oldDialerData.ConfigurationParameters = newDialerData.ConfigurationParameters;
            oldDialerData.DialerInterfaceVersion = newDialerData.DialerInterfaceVersion;
            oldDialerData.DialerDriver = newDialerData.DialerDriver;
            oldDialerData.DialerDriverVersion = newDialerData.DialerDriverVersion;
        }
    }
}
