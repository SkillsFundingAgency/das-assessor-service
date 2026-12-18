using System;
using FluentValidation.Results;
using NUnit.Framework;
using SFA.DAS.AssessorService.Api.Types.Models.Certificates;
using SFA.DAS.AssessorService.Application.Api.Validators;
using SFA.DAS.AssessorService.Domain.JsonData;

namespace SFA.DAS.AssessorService.Application.Api.UnitTests.Validators.Certificates
{
    public class When_UpdateCertificatePrintRequestValidator
    {
        private UpdateCertificatePrintRequestValidator _validator;

        [SetUp]
        public void Arrange()
        {
            _validator = new UpdateCertificatePrintRequestValidator();
        }

        [Test]
        public void Validator_Should_Pass_For_Valid_Request()
        {
            // Arrange
            var cmd = new UpdateCertificatePrintRequestCommand
            {
                CertificateId = Guid.NewGuid(),
                Address = new CertificatePrintAddress
                {
                    ContactName = "Name",
                    ContactAddLine1 = "Line1",
                    ContactPostCode = "PC"
                },
                PrintRequestedAt = DateTime.UtcNow,
                PrintRequestedBy = "Apprentice"
            };

            // Act
            ValidationResult result = _validator.Validate(cmd);

            // Assert
            Assert.IsTrue(result.IsValid, "Validator should accept a complete print request payload");
        }

        [Test]
        public void Validator_Should_Fail_When_Address_Missing()
        {
            // Arrange
            var cmd = new UpdateCertificatePrintRequestCommand
            {
                CertificateId = Guid.NewGuid(),
                PrintRequestedAt = DateTime.UtcNow,
                PrintRequestedBy = "Apprentice"
            };

            // Act
            ValidationResult result = _validator.Validate(cmd);

            // Assert
            Assert.IsFalse(result.IsValid, "Validator should fail when Address is not provided");
            Assert.IsTrue(result.Errors.Exists(e => e.PropertyName == "Address"));
        }

        [Test]
        public void Validator_Should_Fail_When_ContactName_Missing()
        {
            // Arrange
            var cmd = new UpdateCertificatePrintRequestCommand
            {
                CertificateId = Guid.NewGuid(),
                Address = new CertificatePrintAddress
                {
                    ContactAddLine1 = "Line1",
                    ContactPostCode = "PC"
                },
                PrintRequestedAt = DateTime.UtcNow,
                PrintRequestedBy = "Apprentice"
            };

            // Act
            ValidationResult result = _validator.Validate(cmd);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Exists(e => e.PropertyName == "Address.ContactName"));
        }

        [Test]
        public void Validator_Should_Fail_When_ContactPostCode_Missing()
        {
            // Arrange
            var cmd = new UpdateCertificatePrintRequestCommand
            {
                CertificateId = Guid.NewGuid(),
                Address = new CertificatePrintAddress
                {
                    ContactName = "Name",
                    ContactAddLine1 = "Line1"
                },
                PrintRequestedAt = DateTime.UtcNow,
                PrintRequestedBy = "Apprentice"
            };

            // Act
            ValidationResult result = _validator.Validate(cmd);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Exists(e => e.PropertyName == "Address.ContactPostCode"));
        }

        [Test]
        public void Validator_Should_Pass_And_Default_SendTo_To_Apprentice_When_SendTo_Omitted()
        {
            var cmd = new UpdateCertificatePrintRequestCommand
            {
                Address = new CertificatePrintAddress { ContactName = "Name", ContactAddLine1 = "Line1", ContactPostCode = "PC" },
                PrintRequestedAt = DateTime.UtcNow,
                PrintRequestedBy = "Apprentice"
            };

            Assert.AreEqual(CertificateSendTo.Apprentice, cmd.SendTo);
            Assert.IsTrue(_validator.Validate(cmd).IsValid);
        }

        [Test]
        public void Validator_Should_Pass_For_Valid_Employer_Request()
        {
            var cmd = new UpdateCertificatePrintRequestCommand
            {
                SendTo = CertificateSendTo.Employer,
                Address = new CertificatePrintAddress { ContactName = "Name", ContactOrganisation = "Org", ContactAddLine1 = "Line1", ContactPostCode = "PC" },
                PrintRequestedAt = DateTime.UtcNow,
                PrintRequestedBy = "Employer"
            };

            Assert.IsTrue(_validator.Validate(cmd).IsValid);
        }

        [Test]
        public void Validator_Should_Fail_When_Employer_Organisation_Missing()
        {
            var cmd = new UpdateCertificatePrintRequestCommand
            {
                SendTo = CertificateSendTo.Employer,
                Address = new CertificatePrintAddress { ContactName = "Name", ContactAddLine1 = "Line1", ContactPostCode = "PC" },
                PrintRequestedAt = DateTime.UtcNow,
                PrintRequestedBy = "Employer"
            };

            var result = _validator.Validate(cmd);

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Exists(e => e.PropertyName == "Address.ContactOrganisation"));
        }

        [Test]
        public void Validator_Should_Fail_When_ContactAddLine1_Missing()
        {
            var cmd = new UpdateCertificatePrintRequestCommand
            {
                Address = new CertificatePrintAddress { ContactName = "Name", ContactPostCode = "PC" },
                PrintRequestedAt = DateTime.UtcNow,
                PrintRequestedBy = "Apprentice"
            };

            var result = _validator.Validate(cmd);

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Exists(e => e.PropertyName == "Address.ContactAddLine1"));
        }

        [Test]
        public void Validator_Should_Fail_When_SendTo_Is_None()
        {
            var cmd = new UpdateCertificatePrintRequestCommand
            {
                SendTo = CertificateSendTo.None,
                Address = new CertificatePrintAddress { ContactName = "Name", ContactAddLine1 = "Line1", ContactPostCode = "PC" },
                PrintRequestedAt = DateTime.UtcNow,
                PrintRequestedBy = "Apprentice"
            };

            Assert.IsFalse(_validator.Validate(cmd).IsValid);
        }

        [Test]
        public void Validator_Should_Fail_When_PrintRequestedAt_Missing()
        {
            var cmd = new UpdateCertificatePrintRequestCommand
            {
                Address = new CertificatePrintAddress { ContactName = "Name", ContactAddLine1 = "Line1", ContactPostCode = "PC" },
                PrintRequestedBy = "Apprentice"
            };

            var result = _validator.Validate(cmd);

            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Exists(e => e.PropertyName == "PrintRequestedAt"));
        }

        [Test]
        public void Validator_Should_Fail_When_PrintRequestedBy_Missing()
        {
            // Arrange
            var cmd = new UpdateCertificatePrintRequestCommand
            {
                CertificateId = Guid.NewGuid(),
                Address = new CertificatePrintAddress
                {
                    ContactName = "Name",
                    ContactAddLine1 = "Line1",
                    ContactPostCode = "PC"
                },
                PrintRequestedAt = DateTime.UtcNow
            };

            // Act
            ValidationResult result = _validator.Validate(cmd);

            // Assert
            Assert.IsFalse(result.IsValid);
            Assert.IsTrue(result.Errors.Exists(e => e.PropertyName == "PrintRequestedBy"));
        }

    }
}
