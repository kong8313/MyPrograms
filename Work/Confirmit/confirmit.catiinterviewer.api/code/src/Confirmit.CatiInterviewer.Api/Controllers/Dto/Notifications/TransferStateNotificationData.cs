using Confirmit.NetCore.Cati.Framework.Common;

namespace Confirmit.CatiInterviewer.Api.Controllers.Dto.Notifications
{
    public class TransferStateNotificationData : NotificationData
    {
        public int DialerId { get; set; }
        public string TransferId { get; set; }
        //nullability can be removed after not-disruptive upgrade
        public ConnectionState? ConnectionState { get; set; }
        public TransferParticipant Initiator { get; set; }
        public TransferParticipant Respondent { get; set; }
        public TransferParticipant Target { get; set; }
    }
}