using System;
using System.Linq;
using System.Threading.Tasks;
using FluentAssertions;
using NUnit.Framework;
using SFA.DAS.AssessorService.Api.Types.Models.Certificates;
using SFA.DAS.AssessorService.Data.IntegrationTests.Repositories;
using SFA.DAS.AssessorService.Data.IntegrationTests.Services;
using SFA.DAS.AssessorService.Domain.Consts;
using SFA.DAS.AssessorService.Domain.Entities;
using SFA.DAS.AssessorService.Domain.Exceptions;
using SFA.DAS.AssessorService.Domain.JsonData;

namespace SFA.DAS.AssessorService.Data.IntegrationTests.Repositories.CertificateRepositoryTests
{
    public class TryRequestFirstPrintTests : TestBase
    {
        private const string OrganisationId = "EPA0999";

        [Test]
        public async Task TryRequestFirstPrint_UpdatesCertificateAndCreatesLog_WhenCertificateIsEligible()
        {
            var certificateId = Guid.NewGuid();
            using var fixture = new TryRequestFirstPrintFixture()
                .WithEligibleCertificate(certificateId);
            var requestedAt = new DateTime(2026, 12, 23, 10, 11, 12, DateTimeKind.Utc);
            var address = CreateAddress();

            var accepted = await fixture.Repository.TryRequestFirstPrint(
                certificateId,
                CertificateSendTo.Employer,
                address,
                requestedAt,
                "Employer",
                "Test user");

            accepted.Should().BeTrue();

            var certificate = await fixture.GetCertificate(certificateId);
            certificate.Status.Should().Be(CertificateStatus.PrintRequested);
            certificate.PrintRequestedAt.Should().Be(requestedAt);
            certificate.PrintRequestedBy.Should().Be("Employer");
            certificate.ToBePrinted.Should().BeNull();
            certificate.BatchNumber.Should().BeNull();
            certificate.UpdatedBy.Should().Be("Test user");
            certificate.CertificateData.SendTo.Should().Be(CertificateSendTo.Employer);
            certificate.CertificateData.ContactName.Should().Be(address.ContactName);
            certificate.CertificateData.ContactOrganisation.Should().Be(address.ContactOrganisation);
            certificate.CertificateData.ContactAddLine1.Should().Be(address.ContactAddLine1);
            certificate.CertificateData.ContactAddLine2.Should().Be(address.ContactAddLine2);
            certificate.CertificateData.ContactAddLine3.Should().Be(address.ContactAddLine3);
            certificate.CertificateData.ContactAddLine4.Should().Be(address.ContactAddLine4);
            certificate.CertificateData.ContactPostCode.Should().Be(address.ContactPostCode);
            certificate.CertificateData.Department.Should().BeNull();

            var logs = await fixture.GetCertificateLogs(certificateId);
            logs.Should().ContainSingle(log =>
                log.Action == "PrintRequest" &&
                log.Status == CertificateStatus.PrintRequested &&
                log.Username == "Test user");
        }

        [Test]
        public async Task TryRequestFirstPrint_ReturnsFalseWithoutChangingDetails_WhenPrintWasAlreadyRequested()
        {
            var certificateId = Guid.NewGuid();
            using var fixture = new TryRequestFirstPrintFixture()
                .WithEligibleCertificate(certificateId);
            var originalRequestedAt = new DateTime(2026, 12, 23, 10, 11, 12, DateTimeKind.Utc);

            var firstAccepted = await fixture.Repository.TryRequestFirstPrint(
                certificateId,
                CertificateSendTo.Apprentice,
                CreateAddress(),
                originalRequestedAt,
                "Apprentice",
                "First user");
            var secondAccepted = await fixture.Repository.TryRequestFirstPrint(
                certificateId,
                CertificateSendTo.Employer,
                CreateAddress("Replacement"),
                originalRequestedAt.AddMinutes(1),
                "Employer",
                "Second user");

            firstAccepted.Should().BeTrue();
            secondAccepted.Should().BeFalse();

            var certificate = await fixture.GetCertificate(certificateId);
            certificate.PrintRequestedAt.Should().Be(originalRequestedAt);
            certificate.PrintRequestedBy.Should().Be("Apprentice");
            certificate.UpdatedBy.Should().Be("First user");
            certificate.CertificateData.SendTo.Should().Be(CertificateSendTo.Apprentice);
            certificate.CertificateData.ContactName.Should().Be("Contact");

            var logs = await fixture.GetCertificateLogs(certificateId);
            logs.Count(log => log.Action == "PrintRequest").Should().Be(1);
        }

        [Test]
        public void TryRequestFirstPrint_ThrowsNotFoundException_WhenCertificateDoesNotExist()
        {
            using var fixture = new TryRequestFirstPrintFixture();

            Assert.ThrowsAsync<NotFoundException>(() => fixture.Repository.TryRequestFirstPrint(
                Guid.NewGuid(),
                CertificateSendTo.Apprentice,
                CreateAddress(),
                DateTime.UtcNow,
                "Apprentice",
                "Test user"));
        }

        private static CertificatePrintAddress CreateAddress(string contactName = "Contact") => new CertificatePrintAddress
        {
            ContactName = contactName,
            ContactOrganisation = "Organisation",
            ContactAddLine1 = "Line 1",
            ContactAddLine2 = "Line 2",
            ContactAddLine3 = "Line 3",
            ContactAddLine4 = "Town",
            ContactPostCode = "AA1 1AA"
        };

        private sealed class TryRequestFirstPrintFixture : FixtureBase<TryRequestFirstPrintFixture>, IDisposable
        {
            private readonly DatabaseService _databaseService = new DatabaseService();

            public CertificateRepository Repository { get; }

            public TryRequestFirstPrintFixture()
            {
                Repository = CreateRepository();
            }

            public TryRequestFirstPrintFixture WithEligibleCertificate(Guid certificateId)
            {
                WithOrganisation("Test organisation", OrganisationId, 12345678, null);
                WithCertificate(
                    OrganisationId,
                    certificate =>
                    {
                        certificate.Id = certificateId;
                        certificate.Status = CertificateStatus.Submitted;
                    },
                    certificateData =>
                    {
                        certificateData.Department = "Original department";
                        certificateData.EpaDetails = new EpaDetails
                        {
                            LatestEpaOutcome = EpaOutcome.Pass
                        };
                    });
                _databaseService.Execute(
                    "UPDATE Certificates SET CertificateData = JSON_MODIFY(CertificateData, '$.SendTo', 'None') WHERE Id = @certificateId",
                    new { certificateId });
                return this;
            }

            public Task<Certificate> GetCertificate(Guid certificateId) =>
                CreateRepository().GetCertificate<Certificate>(certificateId);

            public Task<System.Collections.Generic.List<CertificateLog>> GetCertificateLogs(Guid certificateId) =>
                CreateRepository().GetCertificateLogsFor(certificateId);

            private CertificateRepository CreateRepository() =>
                new CertificateRepository(new AssessorUnitOfWork(_databaseService.TestContext));

            protected override void Dispose(bool disposing)
            {
                _databaseService.Execute("DELETE FROM CertificateLogs");
                base.Dispose(disposing);
            }

            public void Dispose()
            {
                Dispose(true);
                GC.SuppressFinalize(this);
            }
        }
    }
}
