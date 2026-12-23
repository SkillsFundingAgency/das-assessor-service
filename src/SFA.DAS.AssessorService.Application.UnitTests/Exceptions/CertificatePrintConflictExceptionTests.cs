using FluentAssertions;
using NUnit.Framework;
using SFA.DAS.AssessorService.Application.Exceptions;

namespace SFA.DAS.AssessorService.Application.UnitTests.Exceptions
{
    public class CertificatePrintConflictExceptionTests
    {
        [Test]
        public void Constructor_SetsCustomMessage()
        {
            var exception = new CertificatePrintConflictException("Custom message");

            exception.Message.Should().Be("Custom message");
        }
    }
}
