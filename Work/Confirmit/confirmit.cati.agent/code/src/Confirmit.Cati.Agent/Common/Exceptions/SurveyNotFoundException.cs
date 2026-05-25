using System;

namespace Confirmit.Cati.Agent.Common.Exceptions;

public class SurveyNotFoundException : Exception
{
    public SurveyNotFoundException(int surveyId) : base($"Survey {surveyId} is not found.")
    {
        SurveyId = surveyId;
    }

    public SurveyNotFoundException(string projectId) : base($"Survey {projectId} is not found.")
    {
        ProjectId = projectId;
    }

    public int SurveyId { get; }

    public string ProjectId { get; }
}