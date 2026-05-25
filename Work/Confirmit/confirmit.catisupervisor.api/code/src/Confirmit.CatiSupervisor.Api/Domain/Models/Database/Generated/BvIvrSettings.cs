using System;
using System.Collections.Generic;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvIvrSettings
{
    public int LanguageId { get; set; }

    public string LanguageDescription { get; set; }

    public string WrongInputAudioUrl { get; set; }

    public string WrongInputText { get; set; }

    public string WrongInputExitAudioUrl { get; set; }

    public string WrongInputExitText { get; set; }
}
