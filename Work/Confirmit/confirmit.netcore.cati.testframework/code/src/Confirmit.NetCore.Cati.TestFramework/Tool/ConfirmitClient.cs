using System;
using System.Collections.Concurrent;

namespace Confirmit.NetCore.Cati.TestFramework.Tool
{
    public class ConfirmitClient
    {
        public TestContext Context { get; }
        public Indexer<string, ClientSurvey> Surveys { get; }

        public ConfirmitClient(TestContext context)
        {
            Context = context;

            Surveys = new Indexer<string, ClientSurvey>(index =>
                new ClientSurvey(Context, context.Surveys[index]));
        }
    }

    public class Indexer<TIn, TOut>
    {
        private readonly Func<TIn, TOut> _getter;

        private readonly ConcurrentDictionary<TIn, TOut> _cache = new ConcurrentDictionary<TIn, TOut>();

        public TOut this[TIn index] => _cache.ContainsKey(index) ? _cache[index] : _cache[index] = _getter(index);

        public Indexer(Func<TIn, TOut> getter)
        {
            _getter = getter;
        }
    }

    public class ClientSurvey : SurveyRef
    {
        public ClientRespondents Respondents { get; }

        public ClientSurvey(TestContext context, SurveyRef @ref) : base(@ref.ProjectId, @ref.SurveyId, @ref.Data)
        {
            Respondents = new ClientRespondents(context, this);
        }
    }

    public class ClientRespondents
    {
        public TestContext Context { get; }
        public ClientSurvey Survey { get; }

        public ClientRespondents(TestContext context, ClientSurvey survey)
        {
            Context = context;
            Survey = survey;
        }
    }
}