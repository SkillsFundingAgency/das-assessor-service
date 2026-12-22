using Moq;
using NUnit.Framework;
using SFA.DAS.AssessorService.Web.Infrastructure;

namespace SFA.DAS.AssessorService.Web.UnitTests.Infrastructure
{
    [TestFixture]
    public class SortDirectionSessionTests
    {
        [TestCase("Asc", "Asc")]
        [TestCase("Desc", "Desc")]
        [TestCase("asc", "Asc")]
        [TestCase("DESC", "Desc")]
        [TestCase(null, "Asc")]
        [TestCase("", "Asc")]
        [TestCase(" ", "Asc")]
        [TestCase("Invalid", "Asc")]
        [TestCase("<script>test</script>", "Asc")]
        public void SortDirections_AreNormalized_WhenStoredOrRetrieved(
            string input, string expected)
        {
            var sessionService = new Mock<ISessionService>();

            sessionService
                .Setup(x => x.Get("CertificateHistorySortDirection"))
                .Returns(input);

            sessionService
                .Setup(x => x.Get("ApprovedSortDirection"))
                .Returns(input);

            sessionService
                .Setup(x => x.Get("InDevelopmentSortDirection"))
                .Returns(input);

            sessionService
                .Setup(x => x.Get("ProposedSortDirection"))
                .Returns(input);

            var certificateHistorySession =
                new CertificateHistorySession(sessionService.Object);

            var oppFinderSession =
                new OppFinderSession(sessionService.Object);

            certificateHistorySession.CertificateHistorySortDirection = input;
            oppFinderSession.ApprovedSortDirection = input;
            oppFinderSession.InDevelopmentSortDirection = input;
            oppFinderSession.ProposedSortDirection = input;

            sessionService.Verify(x => x.Set("CertificateHistorySortDirection", expected), Times.Once);
            sessionService.Verify(x => x.Set("ApprovedSortDirection", expected), Times.Once);
            sessionService.Verify(x => x.Set("InDevelopmentSortDirection", expected), Times.Once);
            sessionService.Verify(x => x.Set("ProposedSortDirection", expected), Times.Once);

            Assert.Multiple(() =>
            {
                Assert.That(certificateHistorySession.CertificateHistorySortDirection, Is.EqualTo(expected));
                Assert.That(oppFinderSession.ApprovedSortDirection, Is.EqualTo(expected));
                Assert.That(oppFinderSession.InDevelopmentSortDirection, Is.EqualTo(expected));
                Assert.That(oppFinderSession.ProposedSortDirection, Is.EqualTo(expected));
            });
        }
    }
}