using System.ComponentModel.DataAnnotations.Schema;
using Confirmit.CatiSupervisor.Api.Domain.Services.Quota;
using Confirmit.CatiSupervisor.Api.Infrastructure;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

public partial class BvSurveyQuotaCell
{
    private QuotaCellData _data;

    [NotMapped]
    public QuotaCellData Data
    {
        get
        {
            if (_data == null && !string.IsNullOrWhiteSpace(XmlData))
            {
                _data = XmlSerialization.Deserialize<QuotaCellData>(XmlData);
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