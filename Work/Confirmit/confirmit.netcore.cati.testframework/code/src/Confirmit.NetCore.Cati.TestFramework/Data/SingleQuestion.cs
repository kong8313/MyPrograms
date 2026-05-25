using Confirmit.SurveyDesign.Model.Forms;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class SingleQuestion : Question
    {
        public bool ReplicateDataForMultimode { get; set; } = true;
        public string Precodes { get; set; }
        public VariableDataType VariableType { get; set; } = VariableDataType.Background;

    }
}
