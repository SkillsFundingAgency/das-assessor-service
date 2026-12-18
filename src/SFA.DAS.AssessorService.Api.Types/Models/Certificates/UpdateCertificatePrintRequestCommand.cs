using System;
using System.Text.Json.Serialization;
using MediatR;
using SFA.DAS.AssessorService.Domain.JsonData;

namespace SFA.DAS.AssessorService.Api.Types.Models.Certificates
{
    public class UpdateCertificatePrintRequestCommand : IRequest<Unit>
    {
        [JsonIgnore]
        public Guid CertificateId { get; set; }

        public CertificatePrintAddress Address { get; set; }

        public DateTime PrintRequestedAt { get; set; }

        public string PrintRequestedBy { get; set; }

        public CertificateSendTo SendTo { get; set; } = CertificateSendTo.Apprentice;
    }
}

