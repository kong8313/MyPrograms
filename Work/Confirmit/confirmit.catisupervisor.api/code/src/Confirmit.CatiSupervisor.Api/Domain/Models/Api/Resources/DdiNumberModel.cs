using Confirmit.CatiSupervisor.Api.Domain.Models.Database.Generated;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Resources
{
    public class DdiNumberModel
    {
        public DdiNumberModel() { }

        public DdiNumberModel(BvInboundTelephoneNumber model)
        {
            DialerId = model.DialerId;
            SurveyId = model.SurveyId ?? 0;
            TelephoneNumber = model.TelephoneNumber;
        }

        public BvInboundTelephoneNumber ToModel()
        {
            return new BvInboundTelephoneNumber()
            {
                DialerId = DialerId,
                SurveyId = SurveyId,
                TelephoneNumber = TelephoneNumber
            };
        }

        public int DialerId { get; set; }
        public int SurveyId { get; set; }
        public string TelephoneNumber { get; set; }
    }
}
