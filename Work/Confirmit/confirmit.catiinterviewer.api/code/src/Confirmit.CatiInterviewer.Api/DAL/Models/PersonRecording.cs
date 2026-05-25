using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Confirmit.CatiInterviewer.Api.DAL.Models
{
    public class PersonRecording
    {
        public int Id;
        public int PersonId;
        public int InterviewId;
        public int SurveyId;
        public DateTime TimeStamp;
        public bool HasAudio;
        public bool RequestAudio;
        public byte[] EventsFile;
        public byte[] StartingFile;
        public bool IsRecording;
        public bool IsComplete;
        public DateTime ClientTimeUtc;
        public DateTime ServerTimeUtc;
        public int? CallId;
        public int ExtendedStatus;
        public int CallCenterId;
        public string RespondentName;
        public string TelephoneNumber;
        public int InterviewDuration;
        public DateTime RecordCreationTime; 
    }
}
