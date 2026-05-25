using System;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.ServiceModel;
using System.Threading.Tasks;
using Confirmit.NetCore.Cati.TestFramework;
using Confirmit.CatiInterviewer.Api.Services.Retry;
using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Refit;
using Xunit;

namespace Confirmit.CatiInterviewer.Api.xUnitTests.WorkflowEngine.Features
{
    public class RetryCallerTest
    {
        public RetryCallerTest(ITestOutputHelper outputHelper)
        {
            _outputHelper = outputHelper;
            _refitSettings = new RefitSettings();
        }

        private readonly ITestOutputHelper _outputHelper;
        private readonly RefitSettings _refitSettings;


        [Fact]
        public async Task RefitRetry_CallAsync_OnCorrectCall_Success()
        {
            var services = new TestData().Create().InitializeServices(_outputHelper);

            var retryCaller = services.GetService<WebServiceRetryCaller>();

            var result = await retryCaller.CallAsync(() => Task.FromResult(new ApiResponse<bool>(new HttpResponseMessage(HttpStatusCode.OK), true, _refitSettings)));

            result.StatusCode.Should().Be(HttpStatusCode.OK);
            result.Content.Should().BeTrue();
        }

        [Fact]
        public async Task RefitRetry_CallAsync_OnIncorrectCall_Error()
        {
            var logger = new DiagnosticLogger<RefitRetryCaller>();
            var retryCaller = new TestRefitRetryCaller(logger);

            var i = -1;
            Task<ApiResponse<bool>> ApiCall()
            {
                i++;

                var status = i switch
                {
                    0 => HttpStatusCode.InternalServerError,
                    1 => HttpStatusCode.GatewayTimeout,
                    2 => HttpStatusCode.RequestTimeout,
                    3 => HttpStatusCode.ServiceUnavailable,
                    4 => HttpStatusCode.BadGateway,
                    _ => HttpStatusCode.RequestTimeout
                };

                var ex = new DiagnosticApiException(status);
                return Task.FromResult(new ApiResponse<bool>(new HttpResponseMessage(status), false, _refitSettings, ex));
            }

            var logCalled = false;
            logger.OnLogAction = (logLevel, eventId, state, exception) =>
            {
                logCalled = true;
                i.Should().BeInRange(0, 5);

                exception.Should().BeOfType<DiagnosticApiException>();
                var ex = (ApiException)exception;
                ex.Should().NotBeNull();

                ex.StatusCode.Should().Match(s =>
                    i == 0 && (HttpStatusCode)s == HttpStatusCode.InternalServerError ||
                    i == 1 && (HttpStatusCode)s == HttpStatusCode.GatewayTimeout ||
                    i == 2 && (HttpStatusCode)s == HttpStatusCode.RequestTimeout ||
                    i == 3 && (HttpStatusCode)s == HttpStatusCode.ServiceUnavailable ||
                    i == 4 && (HttpStatusCode)s == HttpStatusCode.BadGateway ||
                    (HttpStatusCode)s == HttpStatusCode.RequestTimeout
                );
            };

            var ex = await Assert.ThrowsAsync<DiagnosticApiException>(async () => await retryCaller.CallAsync(ApiCall));
            ex.Should().NotBeNull();
            ex.StatusCode.Should().Be(HttpStatusCode.RequestTimeout);

            logCalled.Should().BeTrue();
        }

        [Fact]
        public async Task RefitRetry_CallAsync_OnIncorrectThenCorrectCall_LogException_Success()
        {
            var logger = new DiagnosticLogger<RefitRetryCaller>();
            var retryCaller = new TestRefitRetryCaller(logger);

            var i = -1;
            Task<ApiResponse<bool>> ApiCall()
            {
                i++;
                if (i > 2)
                    return Task.FromResult(new ApiResponse<bool>(new HttpResponseMessage(HttpStatusCode.OK), true, _refitSettings));

                var status = i switch
                {
                    0 => HttpStatusCode.InternalServerError,
                    1 => HttpStatusCode.GatewayTimeout,
                    2 => HttpStatusCode.RequestTimeout,
                    _ => HttpStatusCode.ServiceUnavailable
                };

                var ex = new DiagnosticApiException(status);
                return Task.FromResult(new ApiResponse<bool>(new HttpResponseMessage(status), false, _refitSettings, ex));
            }

            var logCalled = false;
            logger.OnLogAction = (logLevel, eventId, state, exception) =>
            {
                logCalled = true;
                i.Should().BeInRange(0, 2);

                exception.Should().BeOfType<DiagnosticApiException>();
                var ex = (ApiException)exception;
                ex.Should().NotBeNull();

                ex.StatusCode.Should().Match(s =>
                    i == 0 && (HttpStatusCode)s == HttpStatusCode.InternalServerError ||
                    i == 1 && (HttpStatusCode)s == HttpStatusCode.GatewayTimeout ||
                    i == 2 && (HttpStatusCode)s == HttpStatusCode.RequestTimeout
                );
            };

            var result = await retryCaller.CallAsync(ApiCall);

            result.StatusCode.Should().Be(HttpStatusCode.OK);
            result.Content.Should().BeTrue();
            logCalled.Should().BeTrue();
        }

        [Fact]
        public async Task WebServiceRetryCaller_CallAsync_OnCorrectCall_Success()
        {
            var services = new TestData().Create().InitializeServices(_outputHelper);

            var retryCaller = services.GetService<WebServiceRetryCaller>();

            var result = await retryCaller.CallAsync(() => Task.FromResult(true));

            result.Should().BeTrue();
        }

        [Fact]
        public async Task WebServiceRetryCaller_CallAsync_OnIncorrectCall_Exception()
        {
            var logger = new DiagnosticLogger<WebServiceRetryCaller>();
            var retryCaller = new TestWebServiceRetryCaller(logger);

            var i = -1;
            Task<bool> ApiCall()
            {
                i++;
                throw new CommunicationException("CommunicationException");
            }

            var logCalled = false;
            logger.OnLogAction = (logLevel, eventId, state, exception) =>
            {
                logCalled = true;
                i.Should().BeInRange(0, 5);

                exception.Should().BeOfType<CommunicationException>();
            };

            try
            {
                await retryCaller.CallAsync(ApiCall);
            }
            catch (CommunicationException e)
            {
                e.Should().BeOfType<CommunicationException>();
                e.Message.Should().Be("CommunicationException");
            }

            logCalled.Should().BeTrue();
        }

        [Fact]
        public async Task WebServiceRetryCaller_CallSync_OnIncorrectAndCorrectCall_LogException_Success()
        {
            var logger = new DiagnosticLogger<WebServiceRetryCaller>();
            var retryCaller = new TestWebServiceRetryCaller(logger);

            var i = -1;
            Task<bool> ApiCall()
            {
                i++;
                if (i > 2) return Task.FromResult(true);

                throw new CommunicationException("CommunicationException");
            }

            var logCalled = false;
            logger.OnLogAction = (logLevel, eventId, state, exception) =>
            {
                logCalled = true;
                i.Should().BeInRange(0, 2);
                exception.Should().BeOfType<CommunicationException>();
            };

            var result = await retryCaller.CallAsync(ApiCall);

            result.Should().BeTrue();
            logCalled.Should().BeTrue();
        }

        [Fact]
        public async Task WebServiceRetryCaller_CallAsyncForMethodsWithoutResponse_Success()
        {
            var services = new TestData().Create().InitializeServices(_outputHelper);

            var retryCaller = services.GetService<WebServiceRetryCaller>();

            await retryCaller.CallAsync(() => Task.CompletedTask);
        }

        [Fact]
        public async Task WebServiceRetryCaller_CallAsyncForMethodsWithoutResponse_CorrectAndIncorrectCalls_LogException_Success()
        {
            var logger = new DiagnosticLogger<WebServiceRetryCaller>();
            var retryCaller = new TestWebServiceRetryCaller(logger);

            var i = -1;
            Task ApiCall()
            {
                i++;
                if (i > 2) return Task.CompletedTask;

                throw new CommunicationException("CommunicationException");
            }

            var logCalled = false;
            logger.OnLogAction = (logLevel, eventId, state, exception) =>
            {
                logCalled = true;
                i.Should().BeInRange(0, 2);
                exception.Should().BeOfType<CommunicationException>();
            };

            await retryCaller.CallAsync(ApiCall);

            logCalled.Should().BeTrue();
        }

        [Fact]
        public async Task WebServiceRetryCaller_CallAsyncForMethodsWithoutResponse_IncorrectCalls_MethodThrowsException()
        {
            var logger = new DiagnosticLogger<WebServiceRetryCaller>();
            var retryCaller = new TestWebServiceRetryCaller(logger);

            var i = -1;
            Task ApiCall()
            {
                i++;
                throw new TimeoutException("TimeoutException");
            }

            var logCalled = false;
            logger.OnLogAction = (logLevel, eventId, state, exception) =>
            {
                logCalled = true;
                i.Should().BeInRange(0, 5);

                exception.Should().BeOfType<TimeoutException>();
            };

            try
            {
                await retryCaller.CallAsync(ApiCall);
            }
            catch (TimeoutException e)
            {
                e.Should().BeOfType<TimeoutException>();
                e.Message.Should().Be("TimeoutException");
            }

            logCalled.Should().BeTrue();
        }

        [Fact]
        public async Task HttpRetryCaller_CallAsync_OnCorrectCall_Success()
        {
            var services = new TestData().Create().InitializeServices(_outputHelper);

            var retryCaller = services.GetService<HttpRetryCaller>();

            var result = await retryCaller.CallAsync(() => Task.FromResult(true));

            result.Should().BeTrue();
        }

        [Fact]
        public async Task HttpRetryCaller_CallAsync_OnIncorrectCall_Exception()
        {
            var logger = new DiagnosticLogger<HttpRetryCaller>();
            var retryCaller = new TestHttpRetryCaller(logger);

            var i = -1;
            Task<bool> ApiCall()
            {
                i++;
                throw new WebException("WebException", WebExceptionStatus.SendFailure);
            }

            var logCalled = false;
            logger.OnLogAction = (logLevel, eventId, state, exception) =>
            {
                logCalled = true;
                i.Should().BeInRange(0, 5);

                exception.Should().BeOfType<WebException>();
                exception.As<WebException>().Status.Should().Be(WebExceptionStatus.SendFailure);
            };

            try
            {
                await retryCaller.CallAsync(ApiCall);
            }
            catch (WebException e)
            {
                e.Should().BeOfType<WebException>();
                e.As<WebException>().Status.Should().Be(WebExceptionStatus.SendFailure);
                e.Message.Should().Be("WebException");
            }

            logCalled.Should().BeTrue();
        }

        [Fact]
        public async Task DatabaseRetryCaller_CallAsync_OnCorrectCall_Success()
        {
            var services = new TestData().Create().InitializeServices(_outputHelper);

            var retryCaller = services.GetService<DatabaseRetryCaller>();

            var result = await retryCaller.CallAsync(() => Task.FromResult(true));

            result.Should().BeTrue();
        }

        public class DiagnosticLogger<T> : ILogger<T>
        {
            public Action<LogLevel, EventId, object, Exception> OnLogAction { get; set; }

            public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception exception, Func<TState, Exception, string> formatter)
            {
                OnLogAction?.Invoke(logLevel, eventId, state, exception);
            }

            public bool IsEnabled(LogLevel logLevel)
            {
                return true;
            }

            public IDisposable BeginScope<TState>(TState state)
            {
                return new LogScope();
            }

            private class LogScope : IDisposable
            {
                public void Dispose()
                {
                }
            }
        }

        private class DiagnosticApiException : ApiException
        {
            private DiagnosticApiException(HttpRequestMessage message, HttpMethod httpMethod, HttpStatusCode statusCode, string reasonPhrase, HttpResponseHeaders headers, RefitSettings refitSettings = null) : base(message, httpMethod, "", statusCode, reasonPhrase, headers, refitSettings) { }

            public DiagnosticApiException(HttpStatusCode statusCode) : this(new HttpRequestMessage(),
                new HttpMethod("api"), statusCode, statusCode.ToString(), null)
            { }
        }

        protected static readonly TimeSpan[] TestRetryAttemptSpans =
        {
            TimeSpan.FromMilliseconds(0.5),
            TimeSpan.FromMilliseconds(1),
            TimeSpan.FromMilliseconds(2),
            TimeSpan.FromMilliseconds(4),
            TimeSpan.FromMilliseconds(8)
        };

        private class TestRefitRetryCaller : RefitRetryCaller
        {
            public TestRefitRetryCaller(ILogger<RefitRetryCaller> logger) : base(logger)
            {
                RetryAttemptSpans = TestRetryAttemptSpans;
            }
        }

        private class TestWebServiceRetryCaller : WebServiceRetryCaller
        {
            public TestWebServiceRetryCaller(ILogger<WebServiceRetryCaller> logger) : base(logger)
            {
                RetryAttemptSpans = TestRetryAttemptSpans;
            }
        }

        private class TestHttpRetryCaller : HttpRetryCaller
        {
            public TestHttpRetryCaller(ILogger<HttpRetryCaller> logger) : base(logger)
            {
                RetryAttemptSpans = TestRetryAttemptSpans;
            }
        }
    }
}