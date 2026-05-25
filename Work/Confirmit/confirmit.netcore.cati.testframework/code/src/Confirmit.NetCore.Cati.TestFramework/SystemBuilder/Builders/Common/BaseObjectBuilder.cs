using System.Threading.Tasks;

namespace Confirmit.NetCore.Cati.TestFramework.SystemBuilder.Builders.Common
{
    public abstract class BaseObjectBuilder<TData> : IObjectBuilder
    {
        public TestBuilder Builder { get; }

        public TestContext Context { get; }

        public TData Data { get; }

        protected BaseObjectBuilder(
            TestBuilder builder,
            TestContext context,
            TData data
            )
        {
            Builder = builder;
            Context = context;
            Data = data;
        }

        public abstract Task CreateAsync();

        public virtual Task SetupAsync() { return Task.CompletedTask; }
    }
}
