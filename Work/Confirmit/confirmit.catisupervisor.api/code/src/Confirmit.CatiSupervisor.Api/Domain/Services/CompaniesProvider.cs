using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Accounts.Sdk.Models;
using Dapper;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Refit;
using ICompaniesClient = Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients.ICompaniesClient;

namespace Confirmit.CatiSupervisor.Api.Domain.Services
{
    public interface ICompaniesProvider
    {
        Task<bool> CheckIfCompanyIsAvailableForSwitch(int companyId);

        Task<Company> GetCurrentCompany();

        IAsyncEnumerable<CompanyListItem> GetCompaniesWithCatiAddon();

        Task WaitUntilBackendServicesAreRemovedOnAllServers(int companyId);

        Task WaitUntilBackendServicesAreRunningOnAllServers(int companyId);
        
        Task WaitUntilBackendContainerReady(int companyId);
    }

    public class CompaniesProvider : ICompaniesProvider
    {
        private readonly ICompaniesClient _companiesClient;
        private readonly IConfirmitAccountsClient _accountsClient;
        private readonly ILogger<CompaniesProvider> _logger;
        private readonly IUserInfoProvider _userInfoProvider;
        private readonly IConfirmitCompanySettingsProvider _confirmitCompanySettingsProvider;
        private readonly ISqlConnectionProvider _sqlConnectionProvider;
        private readonly CompanyInstanceQueries _companyInstanceQueries;

        private const int DefaultWaitingTime = 180;

        public CompaniesProvider(
            ICompaniesClient companiesClient,
            IConfirmitAccountsClient accountsClient,
            ILogger<CompaniesProvider> logger,
            IUserInfoProvider userInfoProvider,
            ISqlConnectionProvider sqlConnectionProvider,
            CompanyInstanceQueries companyInstanceQueries, IConfirmitCompanySettingsProvider confirmitCompanySettingsProvider)
        {
            _companiesClient = companiesClient;
            _accountsClient = accountsClient;
            _logger = logger;
            _userInfoProvider = userInfoProvider;
            _sqlConnectionProvider = sqlConnectionProvider;
            _companyInstanceQueries = companyInstanceQueries;
            _confirmitCompanySettingsProvider = confirmitCompanySettingsProvider;
        }

        public async Task<Company> GetCurrentCompany()
        {
            return await _accountsClient.GetCompanyByIdAsync(_userInfoProvider.CompanyId);
        }

        public async Task<bool> CheckIfCompanyIsAvailableForSwitch(int companyId)
        {
            try
            {
                var company = await _accountsClient.GetCompanyByIdAsync(companyId);
                var hasAddon = await _confirmitCompanySettingsProvider.CompanyHasCatiAddon(company.Id);
                if (hasAddon)
                {
                    return await _companyInstanceQueries.IsMultimodeInstanceInitialized(companyId);
                }

                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error has occured while trying to check if company {companyId} is available for switch.");
                return false;
            }
        }

        public async IAsyncEnumerable<CompanyListItem> GetCompaniesWithCatiAddon()
        {
            var catiCompanyIds = new HashSet<int>(await _companyInstanceQueries.GetAllCatiCompanyIds());
            
            await foreach (var company in GetAllCompaniesAvailableForUser())
            {
                if (catiCompanyIds.Contains(company.Id))
                {
                    var companyListItem = new CompanyListItem()
                    {
                        IsActive = _userInfoProvider.CompanyId == company.Id,
                        CompanyId = company.Id,
                        Name = company.Name,
                    };
                    if (_userInfoProvider.NativeCompanyId == companyListItem.CompanyId)
                    {
                        companyListItem.Name += " (Default)";
                    }

                    yield return companyListItem;
                }
            }
        }

        public async Task WaitUntilBackendServicesAreRemovedOnAllServers(int companyId)
        {
            await WaitUntilBackendServicesCountReachTargetCount(companyId, 0);
        }

        public async Task WaitUntilBackendServicesAreRunningOnAllServers(int companyId)
        {
            await using (var connection = _sqlConnectionProvider.DefaultInstanceConnection)
            {
                var differentServersCountForDefaultService = await GetStartedServiceCountForCompanyInstance(connection, 0);

                await WaitUntilBackendServicesCountReachTargetCount(companyId, differentServersCountForDefaultService);
            }
        }

        public async Task WaitUntilBackendContainerReady(int companyId)
        {
            await WaitUntilBackendServicesCountReachCondition(companyId, x => x > 0);
        }

        private async Task WaitUntilBackendServicesCountReachTargetCount(int companyId, int targetCount)
        {
            await WaitUntilBackendServicesCountReachCondition(companyId, currentCount => currentCount == targetCount);
        }

        private async Task WaitUntilBackendServicesCountReachCondition(int companyId, Func<int,bool> condition)
        {
            using (var connection = _sqlConnectionProvider.DefaultInstanceConnection)
            {
                var deadlineTime = DateTime.UtcNow.AddSeconds(DefaultWaitingTime);
                int currentCount = -1;
                while (DateTime.UtcNow < deadlineTime)
                {
                    currentCount = await GetStartedServiceCountForCompanyInstance(connection, companyId);

                    if (condition(currentCount))
                    {
                        return;
                    }

                    await Task.Delay(1000);
                }

                throw new Exception(
                    $"Running backend services count did not reach target count. Current count: {currentCount}, companyId: {companyId}");
            }
        }

        private async Task<int> GetStartedServiceCountForCompanyInstance(SqlConnection connection, int companyId)
        {
            var cmdText = $"SELECT COUNT(*) FROM [BvStartedServices] WHERE ServiceName = 'Confirmit.CATI.Backend.Rel${companyId}'";
            return await connection.ExecuteScalarAsync<int>(cmdText);
        }

        private async IAsyncEnumerable<CompanyResponseItem> GetAllCompaniesAvailableForUser()
        {
            int count;
            const int pageSize = 100;
            var page = 1;
            do
            {
                var companiesRequest = await _companiesClient.GetCompanies((page - 1) * pageSize, pageSize);

                foreach (var company in companiesRequest.Content.Items)
                {
                    yield return company;
                }
                count = companiesRequest.Content.Items.Count;
                page++;
            } while (count == pageSize);
        }
    }
}
