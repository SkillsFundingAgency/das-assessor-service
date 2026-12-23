using System;

namespace SFA.DAS.AssessorService.Application.Exceptions
{
    public sealed class CertificatePrintConflictException : Exception
    {
        public CertificatePrintConflictException() : base("Certificate is no longer eligible for a first print") { }
        public CertificatePrintConflictException(string message) : base(message) { }
    }
}
