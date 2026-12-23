using System;
using System.IO;
using System.Net;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using SFA.DAS.AssessorService.Application.Api.Middleware;
using SFA.DAS.AssessorService.Application.Exceptions;

namespace SFA.DAS.AssessorService.Application.Api.UnitTests.Middleware
{
    [TestFixture]
    public class ErrorHandlingMiddlewareTests
    {
        [Test]
        public async Task WhenCertificatePrintConflictExceptionIsThrown_ThenReturnsConflict()
        {
            var exception = new CertificatePrintConflictException();

            var context = await InvokeWithException(exception);

            context.Response.StatusCode.Should().Be((int)HttpStatusCode.Conflict);
            context.Response.ContentType.Should().Be("application/json");
            (await ReadBody(context)).Should().Contain("409");
        }

        [Test]
        public async Task WhenUnhandledExceptionIsThrown_ThenReturnsInternalServerError()
        {
            var context = await InvokeWithException(new InvalidOperationException("boom"));

            context.Response.StatusCode.Should().Be((int)HttpStatusCode.InternalServerError);
            (await ReadBody(context)).Should().Contain("boom");
        }

        [Test]
        public async Task WhenNoExceptionIsThrown_ThenStatusCodeIsUnchanged()
        {
            var context = new DefaultHttpContext();
            var sut = new ErrorHandlingMiddleware(_ => Task.CompletedTask, Mock.Of<ILogger<ErrorHandlingMiddleware>>());

            await sut.Invoke(context);

            context.Response.StatusCode.Should().Be((int)HttpStatusCode.OK);
        }

        private static async Task<DefaultHttpContext> InvokeWithException(Exception exception)
        {
            var context = new DefaultHttpContext();
            context.Response.Body = new MemoryStream();
            var sut = new ErrorHandlingMiddleware(_ => throw exception, Mock.Of<ILogger<ErrorHandlingMiddleware>>());

            await sut.Invoke(context);

            return context;
        }

        private static async Task<string> ReadBody(DefaultHttpContext context)
        {
            context.Response.Body.Seek(0, SeekOrigin.Begin);
            return await new StreamReader(context.Response.Body).ReadToEndAsync();
        }
    }
}
