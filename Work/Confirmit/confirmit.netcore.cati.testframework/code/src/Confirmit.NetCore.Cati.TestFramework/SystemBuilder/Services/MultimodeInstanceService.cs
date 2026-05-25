using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Databases;
using Confirmit.Locking;
using Confirmit.NetCore.Accounts.Sdk;
using Confirmit.NetCore.Accounts.Sdk.Models;
using Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Refit;
using Company = Confirmit.NetCore.Cati.TestFramework.Data.Company;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Services
{
    public class MultimodeInstanceService
    {
        private readonly ICatiSupervisorClient _supervisorClient;
        private readonly IConfirmitAccountsClient _accountsClient;

        public MultimodeInstanceService(ICatiSupervisorClient supervisorClient, IConfirmitAccountsClient accountsClient)
        {
            _supervisorClient = supervisorClient;
            _accountsClient = accountsClient;
        }

        public async Task CreateCompanyInCatiIfNeededAsync(int companyId, Company company)
        {
            using (var appLock = await new AppLockFactory().CreateLockAsync(
                       $"Confirmit.Cati.TestingFramework.CreateCompanyInCati", companyId.ToString(),
                       AppLockAsync.LockType.Exclusive, DbLib.GetCatiDefaultConnectInfo(), CancellationToken.None, 600))
            {
                try
                {
                    await CreateCompanyInCatiIfNeededInternalAsync(companyId, company);
                }
                finally
                {
                    await appLock.Release(CancellationToken.None);
                }

                if (CatiWebServices.IsCatiInContainer)
                {
                    await WaitForBackend(companyId);
                }
            }
        }

        private async Task WaitForBackend(int companyId)
        {
            var timer = Stopwatch.StartNew();
            const int timeoutInMinutes = 6;
            HttpStatusCode? statusCode;
            var needExtraWait = false;

            do
            {
                (var isReady, statusCode) = await IsCatiBackendReady(companyId);
                if (isReady)
                {
                    if (needExtraWait)
                    {
                        // Give additional time to start WCF services and propagate DNS changes
                        // Only wait here if the backend was not ready initially, e.g. it was in fact created here
                        await Task.Delay(TimeSpan.FromSeconds(15));
                    }

                    return;
                }

                needExtraWait = true;
                await Task.Delay(TimeSpan.FromSeconds(1));
            } while (timer.Elapsed.TotalMinutes < timeoutInMinutes);

            throw new Exception(
                $"Backend container for company {companyId} not ready after {timeoutInMinutes} minutes. Last status code: {statusCode?.ToString() ?? "null"}");
        }

        public async Task<(bool, HttpStatusCode?)> IsCatiBackendReady(int companyId)
        {
            try
            {
                var httpClient = new HttpClient();
                var response = await httpClient.GetAsync($"http://cati-backend-{companyId}/catiapi/healthz/ready");
                return (response.IsSuccessStatusCode, response.StatusCode);
            }
            catch
            {
                return (false, null);
            }
        }

        public async Task RemoveCatiCompany(int companyId)
        {
            await DisableCatiAddOns(companyId);
            await _supervisorClient.DeinitializeCompanyById(companyId);
        }

        private async Task CreateCompanyInCatiIfNeededInternalAsync(int companyId, Company company)
        {
            if (company.Isolated)
            {
                await RemoveCatiCompany(companyId);
            }

            await EnableCatiAddOns(companyId);

            var databaseEngine = new DatabaseService(companyId);
            databaseEngine.EnableCatiInConfirmitCompany(company);
        }

        private async Task EnableCatiAddOns(int companyId)
        {
            if (await _accountsClient.GetCompanyAddOnAsync(companyId, CompanyAddOns.Cati) == null)
                await _accountsClient.AddCompanyAddOnAsync(companyId, CompanyAddOns.Cati);

            if (await _accountsClient.GetCompanyAddOnAsync(companyId, CompanyAddOns.CatiIvr) == null)
                await _accountsClient.AddCompanyAddOnAsync(companyId, CompanyAddOns.CatiIvr);

            if (await _accountsClient.GetCompanyAddOnAsync(companyId, CompanyAddOns.CatiCallCenters) == null)
                await _accountsClient.AddCompanyAddOnAsync(companyId, CompanyAddOns.CatiCallCenters);
        }

        private async Task DisableCatiAddOns(int companyId)
        {
            if (await _accountsClient.GetCompanyAddOnAsync(companyId, CompanyAddOns.Cati) != null)
                await _accountsClient.DeleteCompanyAddOnAsync(companyId, CompanyAddOns.Cati);

            if (await _accountsClient.GetCompanyAddOnAsync(companyId, CompanyAddOns.CatiIvr) != null)
                await _accountsClient.DeleteCompanyAddOnAsync(companyId, CompanyAddOns.CatiIvr);

            if (await _accountsClient.GetCompanyAddOnAsync(companyId, CompanyAddOns.CatiCallCenters) != null)
                await _accountsClient.DeleteCompanyAddOnAsync(companyId, CompanyAddOns.CatiCallCenters);
        }
    }
}