using Confirmit.Cati.Agent.Common;

namespace Confirmit.Cati.Agent.Domain.Models.Database;

public class BvSurveyQuotaCellEntity
{
    public int SurveyID { get; set; }
    
    public int QuotaID { get; set; }

    public int CellID { get; set; }

    public int Counter { get; set; }

    public int Limit { get; set; }

    public int LiveCounter { get; set; }

    public int LiveLimit { get; set; }

    public bool IsDisabled { get; set; }

    public bool IsOpen { get; set; }

    public string XmlData { get; set; }

    private QuotaCellData _data;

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