using System.ComponentModel.DataAnnotations.Schema;
using Confirmit.CatiSupervisor.Api.Domain.Services.Quota;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSurveyQuota
{
    private QuotaData _data;

    [NotMapped]
    public QuotaData Data
    {
        get
        {
            if (_data == null && !string.IsNullOrWhiteSpace(XmlData))
            {
                _data = XmlSerialization.Deserialize<QuotaData>(XmlData);
            }
                
            return _data;
        }
            
        set
        {
            _data = value;
            XmlData = XmlSerialization.Serialize(_data);
        }
    }
}