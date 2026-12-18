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

        [Test]
        public void WhenRepositoryRejects_ThenThrowsCertificatePrintConflictException()
        {
            var repository = new Mock<ICertificateRepository>();
            repository
                .Setup(r => r.TryRequestFirstPrint(It.IsAny<Guid>(), It.IsAny<CertificateSendTo>(), It.IsAny<CertificatePrintAddress>(), It.IsAny<DateTime>(), It.IsAny<string>(), It.IsAny<string>()))
                .ReturnsAsync(false);

            var sut = new UpdateCertificatePrintRequestHandler(repository.Object, Mock.Of<ILogger<UpdateCertificatePrintRequestHandler>>());

            Assert.ThrowsAsync<CertificatePrintConflictException>(() => sut.Handle(CreateRequest(Guid.NewGuid(), CertificateSendTo.Apprentice, "Apprentice"), CancellationToken.None));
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
