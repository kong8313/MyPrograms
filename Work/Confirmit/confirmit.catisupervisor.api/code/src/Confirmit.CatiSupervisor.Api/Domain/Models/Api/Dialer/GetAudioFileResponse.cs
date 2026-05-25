using MultimodeSupervisorService;

namespace Confirmit.CatiDialer.Api.Domain.Models.Api;

public class GetAudioFileResponse : DialerResponse
{
    public AudioFile AudioFile { get; set; }
}