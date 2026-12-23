using System;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using SFA.DAS.AssessorService.Api.Types.Models.Certificates;
using SFA.DAS.AssessorService.Application.Exceptions;
using SFA.DAS.AssessorService.Application.Handlers.Certificates;
using SFA.DAS.AssessorService.Data.Interfaces;
using SFA.DAS.AssessorService.Domain.Consts;
using SFA.DAS.AssessorService.Domain.Entities;
using SFA.DAS.AssessorService.Domain.JsonData;

namespace SFA.DAS.AssessorService.Application.UnitTests.Handlers.Certificates.UpdateCertificatePrintRequestHandlerTests
{
    [TestFixture]
    public class UpdateCertificatePrintRequestHandlerTests
    {
        [TestCase(CertificateSendTo.Apprentice, "Apprentice")]
        [TestCase(CertificateSendTo.Employer, "Employer")]
        public async Task WhenRepositoryAccepts_ThenReturnsUnitValue(CertificateSendTo sendTo, string requestedBy)
        {
            var id = Guid.NewGuid();
            var request = CreateRequest(id, sendTo, requestedBy);
            var repository = new Mock<ICertificateRepository>();
            repository
                .Setup(r => r.TryRequestFirstPrint(id, sendTo, request.Address, request.PrintRequestedAt, requestedBy, request.Address.ContactName))
                .ReturnsAsync(true);

            var result = await new UpdateCertificatePrintRequestHandler(repository.Object, Mock.Of<ILogger<UpdateCertificatePrintRequestHandler>>())
                .Handle(request, CancellationToken.None);

            result.Should().Be(MediatR.Unit.Value);
            repository.VerifyAll();
        }

        [TestCase("2025-01-01", CertificateStatus.PrintRequested, EpaOutcome.Pass, "print already requested")]
        [TestCase(null, CertificateStatus.Submitted, EpaOutcome.Fail, "latest EPA outcome is Fail")]
        [TestCase(null, CertificateStatus.Draft, EpaOutcome.Pass, "certificate status is Draft")]
        [TestCase(null, CertificateStatus.Submitted, EpaOutcome.Pass, "certificate state changed during the request")]
        public void WhenRepositoryRejects_ThenLogsReasonAndThrowsCertificatePrintConflictException(string printRequestedAt, string status, string epaOutcome, string expectedReason)
        {
            var id = Guid.NewGuid();
            var certificate = new Certificate
            {
                Id = id,
                Status = status,
                PrintRequestedAt = printRequestedAt == null ? null : DateTime.Parse(printRequestedAt)
            };
            typeof(CertificateBase).GetProperty(nameof(CertificateBase.LatestEPAOutcome)).SetValue(certificate, epaOutcome);

            var repository = new Mock<ICertificateRepository>();
            repository
                .Setup(r => r.TryRequestFirstPrint(It.IsAny<Guid>(), It.IsAny<CertificateSendTo>(), It.IsAny<CertificatePrintAddress>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(false);
            repository
                .Setup(r => r.GetCertificate<Certificate>(id, false))
                .ReturnsAsync(certificate);
            var logger = new Mock<ILogger<UpdateCertificatePrintRequestHandler>>();

            var sut = new UpdateCertificatePrintRequestHandler(repository.Object, logger.Object);

            var ex = Assert.ThrowsAsync<CertificatePrintConflictException>(() => sut.Handle(CreateRequest(id, CertificateSendTo.Apprentice, "Apprentice"), CancellationToken.None));
            ex.Message.Should().Be(new CertificatePrintConflictException().Message);
            logger.Verify(l => l.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString().Contains(expectedReason)),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.Once);
        }

        [Test]
        public void WhenRepositoryRejectsAndCertificateDoesNotExist_ThenLogsReasonAndThrowsCertificatePrintConflictException()
        {
            var id = Guid.NewGuid();
            var repository = new Mock<ICertificateRepository>();
            repository
                .Setup(r => r.TryRequestFirstPrint(It.IsAny<Guid>(), It.IsAny<CertificateSendTo>(), It.IsAny<CertificatePrintAddress>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(false);
            repository
                .Setup(r => r.GetCertificate<Certificate>(id, false))
                .ReturnsAsync((Certificate)null);
            var logger = new Mock<ILogger<UpdateCertificatePrintRequestHandler>>();
            var sut = new UpdateCertificatePrintRequestHandler(repository.Object, logger.Object);

            Assert.ThrowsAsync<CertificatePrintConflictException>(() =>
                sut.Handle(CreateRequest(id, CertificateSendTo.Apprentice, "Apprentice"), CancellationToken.None));

            logger.Verify(l => l.Log(
                LogLevel.Information,
                It.IsAny<EventId>(),
                It.Is<It.IsAnyType>((v, _) => v.ToString().Contains("certificate could not be found")),
                It.IsAny<Exception>(),
                It.IsAny<Func<It.IsAnyType, Exception, string>>()), Times.Once);
        }

        private static UpdateCertificatePrintRequestCommand CreateRequest(Guid id, CertificateSendTo sendTo, string requestedBy) =>
            new UpdateCertificatePrintRequestCommand
            {
                CertificateId = id,
                PrintRequestedBy = requestedBy,
                PrintRequestedAt = new DateTime(2025, 1, 2, 3, 4, 5, DateTimeKind.Utc),
                SendTo = sendTo,
                Address = new CertificatePrintAddress
                {
                    ContactName = "Contact Name",
                    ContactOrganisation = "Org",
                    ContactAddLine1 = "Line1",
                    ContactPostCode = "PC"
                }
            };
    }
}
