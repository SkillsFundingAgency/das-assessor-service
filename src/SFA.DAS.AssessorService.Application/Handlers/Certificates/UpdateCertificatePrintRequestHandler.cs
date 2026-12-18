using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Microsoft.Extensions.Logging;
using SFA.DAS.AssessorService.Api.Types.Models.Certificates;
using SFA.DAS.AssessorService.Application.Exceptions;
using SFA.DAS.AssessorService.Data.Interfaces;
using SFA.DAS.AssessorService.Domain.Consts;
using SFA.DAS.AssessorService.Domain.Exceptions;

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
                _logger.LogInformation("Print request for certificate {CertificateId} to {SendTo} rejected; certificate is no longer eligible for a first print", request.CertificateId, request.SendTo);
                throw new CertificatePrintConflictException();
            }

            _logger.LogInformation("Print request for certificate {CertificateId} to {SendTo} accepted", request.CertificateId, request.SendTo);

            return Unit.Value;
        }
    }
}
