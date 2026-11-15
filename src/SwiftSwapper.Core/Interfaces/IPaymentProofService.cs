using SwiftSwapper.Core.Entities;

namespace SwiftSwapper.Core.Interfaces
{
    public interface IPaymentProofService
    {
        Task<PaymentProof> SubmitPaymentProofAsync(
            string userKey,
            string publicOrderId,
            Stream fileStream,
            string originalFileName,
            string fileExtension,
            long fileSize,
            string? transactionReference);
    }
}