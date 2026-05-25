using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using Confirmit.NetCore.Cati.TestFramework.Common;
using Confirmit.NetCore.Cati.TestFramework.Data;

namespace Confirmit.NetCore.Cati.TestFramework
{
    public class TestContext
    {
        public CompanyRef Company = null;
        public ConcurrentDictionary<string, SurveyRef> Surveys = new ConcurrentDictionary<string, SurveyRef>();
        public ConcurrentDictionary<string, InterviewRef> Interviews = new ConcurrentDictionary<string, InterviewRef>();
        public ConcurrentDictionary<string, PersonRef> Persons = new ConcurrentDictionary<string, PersonRef>();
        public ConcurrentDictionary<string, PersonGroupRef> PersonGroups = new ConcurrentDictionary<string, PersonGroupRef>();
        public ConcurrentDictionary<string, SchedulingScriptRef> SchedulingScripts = new ConcurrentDictionary<string, SchedulingScriptRef>();
        public ConcurrentDictionary<string, DialerRef> Dialers = new ConcurrentDictionary<string, DialerRef>();
        public ConcurrentDictionary<string, object> SystemSettings = new ConcurrentDictionary<string, object>();
        public ConcurrentDictionary<string, BreakTypeRef> BreakTypes = new ConcurrentDictionary<string, BreakTypeRef>();
        public ConcurrentDictionary<string, CallCenterRef> CallCenter = new ConcurrentDictionary<string, CallCenterRef>();
        public ConcurrentDictionary<string, ExternalNumberRef> ExternalNumbers = new ConcurrentDictionary<string, ExternalNumberRef>();
        public ConcurrentDictionary<string, MessageRef> Messages = new ConcurrentDictionary<string, MessageRef>();
        public ConcurrentDictionary<string, BlacklistItemRef> BlackListItems = new ConcurrentDictionary<string, BlacklistItemRef>();

        public int MaxId = 1;

        public IEnumerable<IObjectRef> GetAll()
        {
            return new IObjectRef[] { }
                .Union(Surveys.Values)
                .Union(Interviews.Values)
                .Union(Persons.Values)
                .Union(PersonGroups.Values)
                .Union(SchedulingScripts.Values)
                .Union(Dialers.Values)
                .Union(BreakTypes.Values)
                .Union(CallCenter.Values)
                .Union(ExternalNumbers.Values);
        }
    }

    public class CompanyRef : TaggedObjectRef<Company>
    {
        public CompanyRef(int id, Company data) : base(data)
        {
            Id = id;
        }
        public int Id { get; }
        public override string TextualId => Id.ToString();
    }

    public class SurveyRef : TaggedObjectRef<Survey>
    {
        public SurveyRef(string projectId, int surveyId, Survey data) : base(data)
        {
            ProjectId = projectId;
            SurveyId = surveyId;
        }
        public string ProjectId { get; }
        public int SurveyId { get; }
        public override string TextualId => SurveyId.ToString();
    }

    public class InterviewRef : TaggedObjectRef<Interview>
    {
        public InterviewRef(SurveyRef survey, int id, Interview data) : base(data)
        {
            Survey = survey;
            Id = id;
        }
        public SurveyRef Survey { get; }
        public int Id { get; }
        public override string TextualId => Id.ToString();
    }

    public class PersonRef : TaggedObjectRef<Person>
    {
        public PersonRef(int id, Person data) : base(data)
        {
            Id = id;
        }
        public int Id { get; }
        public override string TextualId => Id.ToString();
    }

    public class PersonGroupRef : TaggedObjectRef<PersonGroup>
    {
        public PersonGroupRef(int id, PersonGroup data) : base(data)
        {
            Id = id;
        }
        public int Id { get; }
        public override string TextualId => Id.ToString();
    }

    public class DialerRef : TaggedObjectRef<Dialer>
    {
        public DialerRef(int id, Dialer data) : base(data)
        {
            Id = id;
        }
        public int Id { get; }
        public override string TextualId => Id.ToString();
    }

    public class BreakTypeRef : TaggedObjectRef<BreakType>
    {
        public BreakTypeRef(int id, BreakType data) : base(data)
        {
            Id = id;
        }
        public int Id { get; }
        public override string TextualId => Id.ToString();
    }

    public class CallCenterRef : TaggedObjectRef<CallCenter>
    {
        public CallCenterRef(int id, CallCenter data) : base(data)
        {
            Id = id;
        }

        public int Id { get; }
        public override string TextualId => Id.ToString();
    }

    public class ExternalNumberRef : TaggedObjectRef<ExternalNumber>
    {
        public ExternalNumberRef(int id, ExternalNumber data) : base(data)
        {
            Id = id;
        }

        public int Id { get; }
        public override string TextualId => Id.ToString();
    }

    public class SchedulingScriptRef : TaggedObjectRef<SchedulingScript>
    {
        public SchedulingScriptRef(int id, SchedulingScript data) : base(data)
        {
            Id = id;
        }

        public int Id { get; }
        public override string TextualId => Id.ToString();
    }
    public class MessageRef : TaggedObjectRef<Message>
    {
        public MessageRef(int id, Message data) : base(data)
        {
            Id = id;
        }

        public int Id { get; }

        public override string TextualId => Id.ToString();
    }

    public class BlacklistItemRef : TaggedObjectRef<BlacklistItem>
    {
        public BlacklistItemRef(BlacklistItem data) : base(data)
        {
            TextualId = data.Type == BlacklistPatternType.Equal ? data.TelephoneNumber : $"{data.TelephoneNumber}*";
        }

        public override string TextualId { get; }
    }
}