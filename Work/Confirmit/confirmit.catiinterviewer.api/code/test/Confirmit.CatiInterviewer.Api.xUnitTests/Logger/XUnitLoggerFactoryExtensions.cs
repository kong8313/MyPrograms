using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.Logger
{
    public static class XUnitLoggerFactoryExtensions
    {
        public static ILoggingBuilder AddXUnit(this ILoggingBuilder builder, ITestOutputHelper outputHelper)
        {
            var serviceDescriptor = ServiceDescriptor.Singleton<ILoggerProvider, XUnitLoggerProvider>(x=>new XUnitLoggerProvider(outputHelper));

            builder.Services.TryAddEnumerable(serviceDescriptor);

            return builder;
        }
    }
}