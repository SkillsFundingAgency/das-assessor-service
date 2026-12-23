using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using SFA.DAS.AssessorService.Api.Types.Models.Certificates;
using SFA.DAS.AssessorService.Application.Exceptions;
using SFA.DAS.AssessorService.Data.Interfaces;
using SFA.DAS.AssessorService.Domain.Consts;
using SFA.DAS.AssessorService.Domain.Entities;

namespace SFA.DAS.AssessorService.Application.Handlers.Certificates
{
    public class UpdateCertificatePrintRequestHandler : IRequestHandler<UpdateCertificatePrintRequestCommand, Unit>
    {
        private readonly ICertificateRepository _certificateRepository;
        private readonly ILogger<UpdateCertificatePrintRequestHandler> _logger;

        public UpdateCertificatePrintRequestHandler(ICertificateRepository certificateRepository, ILogger<UpdateCertificatePrintRequestHandler> logger)
        {
            _certificateRepository = certificateRepository;
            _logger = logger;
        }

        public async Task<Unit> Handle(UpdateCertificatePrintRequestCommand request, CancellationToken cancellationToken)
        {
            var accepted = await _certificateRepository.TryRequestFirstPrint(
                request.CertificateId,
                request.SendTo,
                request.Address,
                request.PrintRequestedAt,
                request.PrintRequestedBy,
                request.Address.ContactName);

            if (!accepted)
            {
                var certificate = await _certificateRepository.GetCertificate<Certificate>(request.CertificateId);

                _logger.LogInformation("Print request for certificate {CertificateId} to {SendTo} rejected: {Reason}", request.CertificateId, request.SendTo, GetRejectionReason(certificate));
                throw new CertificatePrintConflictException();
            }

            _logger.LogInformation("Print request for certificate {CertificateId} to {SendTo} accepted", request.CertificateId, request.SendTo);

            return Unit.Value;
        }

        private static string GetRejectionReason(Certificate certificate)
        {
            if (certificate == null)
            {
                return "certificate could not be found";
            }

            if (certificate.PrintRequestedAt != null)
            {
                return $"print already requested at {certificate.PrintRequestedAt:O} by {certificate.PrintRequestedBy}";
            }

            if (!string.Equals(certificate.LatestEPAOutcome, EpaOutcome.Pass, StringComparison.InvariantCultureIgnoreCase))
            {
                return $"latest EPA outcome is {certificate.LatestEPAOutcome ?? "not set"}";
            }

            if (!string.Equals(certificate.Status, CertificateStatus.Submitted, StringComparison.InvariantCultureIgnoreCase))
            {
                return $"certificate status is {certificate.Status}";
            }

            return "certificate state changed during the request";
        }
    }
}
