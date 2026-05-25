using System;
using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.Database;
using Confirmit.CatiSupervisor.Api.Domain.Services.Dialer;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using Confirmit.Databases;
using Confirmit.NetCore.Accounts.Sdk.Models;

namespace Confirmit.CatiSupervisor.Api.Domain.Services;

public class IvrConfigurationService
{
    private readonly IConfirmitCompanySettingsProvider _companySettingsProvider;
    private readonly ToggleSettingsProvider _toggleSettingsProvider;
    private readonly DialerService _dialerService;

    public IvrConfigurationService(IConfirmitCompanySettingsProvider companySettingsProvider, ToggleSettingsProvider toggleSettingsProvider, DialerService dialerService)
    {
        _companySettingsProvider = companySettingsProvider;
        _toggleSettingsProvider = toggleSettingsProvider;
        _dialerService = dialerService;
    }

    public async Task<bool> IsCustomIvrEnabled(int companyId)
    {
        var catiAddon = await _companySettingsProvider.CompanyHasAddon(companyId, CompanyAddOns.Cati);
        var catiSharedAddon = await _companySettingsProvider.CompanyHasAddon(companyId, CompanyAddOns.SharedCati);

        if (catiAddon is false && catiSharedAddon is false)
            return false;

        companyId = DbLib.GetParentCatiCompanyId(companyId);

        var ivrAddon = await _companySettingsProvider.CompanyHasAddon(companyId, CompanyAddOns.CatiIvr);
        if (ivrAddon is false)
            return false;

        var ivrEnabled = _toggleSettingsProvider.IsIvrEnabledForCompany(companyId);
        var catiAgentIvrThread = _toggleSettingsProvider.CatiAgentIvrThread(companyId);

        if (ivrEnabled is false || catiAgentIvrThread is false)
            return false;

        var dialerFeatures = await _dialerService.GetSupportedFeatures(companyId);

        return dialerFeatures.CustomIvrPipeline ?? false;
    }
}