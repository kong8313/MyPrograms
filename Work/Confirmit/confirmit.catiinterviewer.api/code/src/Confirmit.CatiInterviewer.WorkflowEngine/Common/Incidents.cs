using System;
using System.Collections.Generic;
using System.Text;

namespace Confirmit.CatiInterviewer.WorkflowEngine.Common
{
    public class Incidents
    {
        public const string DetectTelephony = "detectTelephonyIncident";
        public const string ConfigureTelephony = "configureTelephonyIncident";
        public const string SetupTelephony = "setupTelephonyIncident";
        public const string WorkingWithTelephony = "workingWithTelephonyIncident";
        public const string SurveyIsClosed = "surveyIsClosed";
        public const string CompleteNotConnectedInterview = "completeNotConnectedInterview";
        public const string IncompatibleTaskChoiceAndSurveyDialingMode = "incompatibleTaskChoiceAndSurveyDialingMode";
        public const string SurveyIsNotPredictiveForAssistedDialType = "surveyIsNotPredictiveForAssistedDialType";
    }
}
