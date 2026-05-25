using System.Collections;
using System.Collections.Generic;
using Confirmit.SurveyDesign.Model;

namespace Confirmit.CatiSupervisor.Api.Domain.Models.Api.Survey;

public class SurveyQuestion
{
    public string Id { get; set; }
    public string Title { get; set; }
    public NodeType Type { get; set; }
    public IEnumerable<SurveySingleQuestionAnswer> Answers { get; set; }
}

public class SurveySingleQuestionAnswer
{
    public string Code { get; set; }
    public string Text { get; set; }
}