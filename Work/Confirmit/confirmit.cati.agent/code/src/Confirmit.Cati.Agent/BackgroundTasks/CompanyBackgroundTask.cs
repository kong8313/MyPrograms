using System;
using System.Threading;
using System.Threading.Tasks;
using Confirmit.Cati.Agent.Domain;
using Confirmit.Cati.Agent.Domain.DataAccess.Database;
using Confirmit.NetCore.Cati.Framework.ActivityLogging;
using Microsoft.Extensions.DependencyInjection;

namespace Confirmit.Cati.Agent.BackgroundTasks;

public abstract class CompanyBackgroundTask : DatabaseBackgroundTask
{
    private readonly ICompanyQueries _companyQueries;

    protected readonly ActivityLogService ActivityLog;
    private readonly CompanyEvents _companyEvents;

    protected CompanyBackgroundTask(IServiceProvider serviceProvider)
        :base(serviceProvider)
    {
        _companyQueries = serviceProvider.GetService<ICompanyQueries>();
        ActivityLog = serviceProvider.GetService<ActivityLogService>();
        _companyEvents = serviceProvider.GetService<CompanyEvents>();
    }

    public async Task StartForAllCompanies(CancellationToken cancellationToken)
    {
        var companyIds = await _companyQueries.GetCatiInstanceIds();
        foreach (var companyId in companyIds)
        {
            Start(cancellationToken, companyId);
        }
        
        _companyEvents.CompanyAdded += companyId => Start(cancellationToken, companyId);
        _companyEvents.CompanyRemoved += StopAndAwaitForCompany;
    }
}
