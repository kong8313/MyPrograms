using System.Threading.Tasks;
using Confirmit.CatiSupervisor.Api.Domain.DataAccess.ApiClients;
using Confirmit.CatiSupervisor.Api.Infrastructure;
using Confirmit.CatiSupervisor.Api.Infrastructure.Settings;
using MultimodeSupervisorService;

namespace Confirmit.CatiSupervisor.Api.Domain.Services.Dialer;

public class TelephonyService
{
    private readonly IUserInfoProvider _userInfoProvider;
    private readonly ICatiDialerApiClient _catiDialerApiClient;
    private readonly SystemSettingsProvider _systemSettingsProvider;
    private readonly ISupervisorService _supervisorService;

    public TelephonyService(IUserInfoProvider userInfoProvider, ICatiDialerApiClient catiDialerApiClient, SystemSettingsProvider systemSettingsProvider, ISupervisorService supervisorService)
    {
        _userInfoProvider = userInfoProvider;
        _catiDialerApiClient = catiDialerApiClient;
        _systemSettingsProvider = systemSettingsProvider;
        _supervisorService = supervisorService;
    }

    public async Task<AudioFile> GetAudioFile(int dialerId, string audioUrl)
    {
        if (_systemSettingsProvider.UseNewDialerApi)
            return (await _catiDialerApiClient.GetAudioFile(_userInfoProvider.CompanyId, dialerId, audioUrl)).AudioFile;

        return (await _supervisorService.GetAudioFileAsync(dialerId, audioUrl)).GetAudioFileResult;
    }
}