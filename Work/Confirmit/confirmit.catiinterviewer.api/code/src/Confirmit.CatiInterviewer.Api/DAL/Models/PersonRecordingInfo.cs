using System;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class PersonRecordingInfo
    {
        public int Id;
        public int PersonId;
        public int InterviewId;
        public int SurveyId;
        public DateTime TimeStamp;
        public bool HasEvents;
    }
}