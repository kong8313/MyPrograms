using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain.DataAccess.ApiClients;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.Databases;
using Confirmit.Locking;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Identity.Sdk.Clients;
using Microsoft.Extensions.Logging;

namespace Confirmit.Cati.Agent.Domain.Services
{
    public class CompanySynchronizationService : ICompanySynchronizationService
    {
        private const int CatiAddonId = 37;

        private readonly ILogger _logger;
        private readonly ICompanyQueries _companyQueries;
        private readonly IConfirmitAccountsClient _confirmitAccountsClient;
        private readonly ICatiSupervisorClient _catiSupervisorClient;
        private readonly CompanyEvents _companyEvents;
        private readonly IConfirmitTrustedClient _client;
        
        public CompanySynchronizationService(
            ILogger<CompanySynchronizationService> logger,
            ICompanyQueries companyQueries,
            IConfirmitAccountsClient confirmitAccountsClient,
            ICatiSupervisorClient catiSupervisorClient,
            CompanyEvents companyEvents,
            IConfirmitTrustedClient client)
        {
            _logger = logger;
            _companyQueries = companyQueries;
            _confirmitAccountsClient = confirmitAccountsClient;
            _catiSupervisorClient = catiSupervisorClient;
            _companyEvents = companyEvents;
            _client = client;
        }

        public async Task SynchronizeAllCompanies(CancellationToken cancellationToken)
        {
            _logger.LogInformation("Synchronize CATI instance state for all companies");

            var allCompanyIds = await _companyQueries.GetAllConfirmitCompanyIds();
            foreach (var companyId in allCompanyIds)
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                _logger.LogInformation($"Synchronize CATI instance state for the company with id '{companyId}'");
                await Synchronize(companyId);
            }

            var catiInstanceIdsToRemove = await GetCatiInstanceIdsWithoutConfirmitCompany();
            foreach (var instanceId in catiInstanceIdsToRemove)
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                _logger.LogInformation($"Remove CATI instance for the company with id '{instanceId}'");
                await Synchronize(instanceId);
            }

            _logger.LogInformation("Synchronization of CATI instances for all companies has finished successfully");
        }

        public async Task<bool> SynchronizeSafely(int companyId)
        {
            try
            {
                await Synchronize(companyId);

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred during synchronization process");
                return false;
            }
        }
        
        private async Task Synchronize(int companyId)
        {
            using var appLock = await new AppLockFactory().CreateLockAsync(
                "CompanySynchronizationService.SynchronizeWithoutSettingTokens", companyId.ToString(),
                AppLockAsync.LockType.Exclusive, DbLib.GetCatiDefaultConnectInfo(), CancellationToken.None, 360);
            try
            {
                bool isCompanyExist = await _companyQueries.IsConfirmitCompanyExist(companyId);
                bool isCatiInstanceExist = await _companyQueries.IsCatiInstanceExist(companyId);

                if (isCompanyExist)
                {
                    var addons = await _client.InvokeAsync(Constants.CatiSupervisorScopes, () => _confirmitAccountsClient.GetCompanyAddOnsAsync(companyId)).ConfigureAwait(false);
                    
                    if (addons.Items.Any(x => x.Id == CatiAddonId))
                    {
                        if (!isCatiInstanceExist)
                        {
                            _logger.LogInformation(
                                $"Company with id '{companyId}' contains CATI addon so initialize CATI instance");
                            var response = await _client.InvokeAsync(Constants.CatiSupervisorScopes, () => _catiSupervisorClient.InitializeCompanyById(companyId)).ConfigureAwait(false);
                            LogResponse(response, true);
                            _companyEvents.OnCompanyAdded(companyId);
                        }
                        else
                        {
                            _logger.LogInformation(
                                $"Company with id '{companyId}' contains CATI addon and CATI instance exists. Nothing to do.");
                        }
                    }
                    else
                    {
                        if (isCatiInstanceExist)
                        {
                            _logger.LogInformation(
                                $"Company with id '{companyId}' does not contain CATI addon so deinitialize CATI instance");
                            var response = await _client.InvokeAsync(Constants.CatiSupervisorScopes, () => _catiSupervisorClient.DeinitializeCompanyById(companyId)).ConfigureAwait(false);
                            LogResponse(response, false);
                            _companyEvents.OnCompanyRemoved(companyId);
                        }
                        else
                        {
                            _logger.LogInformation(
                                $"Company with id '{companyId}' does not contains CATI addon and CATI instance does not exist. Nothing to do.");
                        }
                    }
                }
                else
                {
                    if (isCatiInstanceExist)
                    {
                        _logger.LogInformation($"No company with id {companyId} anymore so deinitialize CATI instance");
                        var response = await _client.InvokeAsync(Constants.CatiSupervisorScopes, () => _catiSupervisorClient.DeinitializeCompanyById(companyId)).ConfigureAwait(false);
                        LogResponse(response, false);
                        _companyEvents.OnCompanyRemoved(companyId);
                    }
                    else
                    {
                        _logger.LogInformation(
                            $"Company with id '{companyId}' does not contains CATI addon and CATI instance does not exist. Nothing to do.");
                    }
                }
            }
            finally
            {
                await appLock.Release(CancellationToken.None);
            }
        }

        private void LogResponse(HttpResponseMessage response, bool tryToInitialize)
        {
            string successAction = tryToInitialize ? "added" : "removed";
            string falseAction = tryToInitialize ? "initialize" : "deinitialize";
            if (response.IsSuccessStatusCode)
            {
                _logger.LogInformation($"CATI instance was {successAction}");
            }
            else
            {
                _logger.LogError($"An attempt to {falseAction} CATI instance has failed with '{response.StatusCode}' status code");
            }
        }

        private async Task<List<int>> GetCatiInstanceIdsWithoutConfirmitCompany()
        {
            var confirmitCompanyIds = await _companyQueries.GetAllConfirmitCompanyIds();
            var catiInstanceIds = await _companyQueries.GetCatiInstanceIds();

            return catiInstanceIds.Except(confirmitCompanyIds).ToList();
        }

    }
}