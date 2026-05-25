using System.Collections.Generic;
using Confirmit.CatiSupervisor.Api.Common.Enums;
using Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;

namespace Confirmit.CatiSupervisor.Api.Common;

public class DialerSettingTemplate
{
    public DialerSettingTemplate()
    {
        DialerConfigurationParameters = new List<DialerParameter>();
        DialerConnectionParameters = new List<DialerParameter>();
        DialerSurveyParameters = new List<DialerParameter>();
    }

    public string Name { get; set; }
    public DiallerType DialerType { get; set; }
    public List<DialerParameter> DialerConnectionParameters { get; set; }
    public List<DialerParameter> DialerConfigurationParameters { get; set; }
    public List<DialerParameter> DialerSurveyParameters { get; set; }
}
public class DialerConfigurationList
{
    public List<DialerSettingTemplate> DialerSettingTemplates { get; set; }
}
