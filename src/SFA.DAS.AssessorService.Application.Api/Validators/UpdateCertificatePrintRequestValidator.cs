using FluentValidation;
using SFA.DAS.AssessorService.Api.Types.Models.Certificates;
using SFA.DAS.AssessorService.Domain.JsonData;

namespace SFA.DAS.AssessorService.Application.Api.Validators
{
    public class UpdateCertificatePrintRequestValidator : AbstractValidator<UpdateCertificatePrintRequestCommand>
    {
        public UpdateCertificatePrintRequestValidator()
        {
            RuleFor(r => r.PrintRequestedAt).NotEmpty().WithMessage("PrintRequestedAt must not be empty");
            RuleFor(r => r.SendTo)
                .Must(s => s == CertificateSendTo.Apprentice || s == CertificateSendTo.Employer)
                .WithMessage("SendTo must be Apprentice or Employer");
            RuleFor(r => r.PrintRequestedBy).NotEmpty().WithMessage("PrintRequestedBy must not be empty");
            RuleFor(r => r.Address).NotNull().WithMessage("Address must be supplied");

            When(r => r.Address != null, () =>
            {
                RuleFor(r => r.Address.ContactName).NotEmpty().WithMessage("Address.ContactName must not be empty");
                RuleFor(r => r.Address.ContactAddLine1).NotEmpty().WithMessage("Address.ContactAddLine1 must not be empty");
                RuleFor(r => r.Address.ContactPostCode).NotEmpty().WithMessage("Address.ContactPostCode must not be empty");
            });

            When(r => r.Address != null && r.SendTo == CertificateSendTo.Employer, () =>
            {
                RuleFor(r => r.Address.ContactOrganisation).NotEmpty().WithMessage("Address.ContactOrganisation must not be empty for employer requests");
            });
        }
    }
}
