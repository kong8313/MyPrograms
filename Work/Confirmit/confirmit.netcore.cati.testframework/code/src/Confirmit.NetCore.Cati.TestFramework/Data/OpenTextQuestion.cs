using Confirmit.SurveyDesign.Model.Forms;

namespace Confirmit.NetCore.Cati.TestFramework.Data
{
    public class OpenTextQuestion : Question
    {
        public bool ReplicateDataForMultimode { get; set; } = false;
        public VariableDataType VariableType { get; set; } = VariableDataType.Background;
    }
}
