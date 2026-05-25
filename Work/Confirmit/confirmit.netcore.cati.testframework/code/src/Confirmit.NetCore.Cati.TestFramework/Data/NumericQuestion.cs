using Confirmit.SurveyDesign.Model.Forms;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class NumericQuestion: Question
    {
        public bool ReplicateDataForMultimode { get; set; } = true;
        public VariableDataType VariableType { get; set; } = VariableDataType.Background;
    }
}
