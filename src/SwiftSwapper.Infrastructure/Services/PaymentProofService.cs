
using Microsoft.EntityFrameworkCore;
using SwiftSwapper.Core.Entities;
using SwiftSwapper.Core.Interfaces;
using SwiftSwapper.Infrastructure.Data;

namespace SwiftSwapper.Infrastructure.Services
{
    public class PaymentProofService : IPaymentProofService
    {
        private readonly ApplicationDbContext _context;
        private readonly IFileStorageService _fileStorage;

        private const long MaxFileSize = 10 * 1024 * 1024;

        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ".jpg",
                ".jpeg",
                ".png",
                ".pdf"
            };

        public PaymentProofService(
            ApplicationDbContext context,
            IFileStorageService fileStorage)
        {
            _context = context;
            _fileStorage = fileStorage;
        }

        public async Task<PaymentProof> SubmitPaymentProofAsync(
            string userKey,
            string publicOrderId,
            Stream fileStream,
            string originalFileName,
            string fileExtension,
            long fileSize,
            string? transactionReference)
        {
            if (string.IsNullOrWhiteSpace(userKey))
                throw new InvalidOperationException("User identity is required.");

            if (fileStream == null || !fileStream.CanRead)
                throw new InvalidOperationException("A readable file is required.");

            fileExtension = fileExtension.ToLowerInvariant();

            if (!AllowedExtensions.Contains(fileExtension))
                throw new InvalidOperationException("Unsupported file type.");

            if (fileSize <= 0 || fileSize > MaxFileSize)
                throw new InvalidOperationException(
                    "File size must be between 1 byte and 10 MB.");

            var order = await _context.Orders
                .FirstOrDefaultAsync(o =>
                    o.PublicOrderId == publicOrderId &&
                    o.UserKey == userKey);

            if (order == null)
                throw new InvalidOperationException("Order not found.");

            if (order.Status != "Pending")
                throw new InvalidOperationException(
                    "Payment proof can only be submitted for pending orders.");

            var existingProof = await _context.PaymentProofs
                .AnyAsync(p =>
                    p.OrderKey == order.OrderKey &&
                    (p.ReviewStatus == "Pending" ||
                     p.ReviewStatus == "Approved"));

            if (existingProof)
                throw new InvalidOperationException(
                    "A pending or approved payment proof already exists for this order.");

            var storageReference = await _fileStorage.SaveFileAsync(
                fileStream,
                fileExtension);

            try
            {
                await using var transaction =
                    await _context.Database.BeginTransactionAsync();

                var storedFile = new StoredFile
                {
                    OriginalFileName = Path.GetFileName(originalFileName),
                    StorageReference = storageReference,
                    FileType = fileExtension,
                    FileSize = fileSize,
                    UploadedBy = userKey,
                    UploadedAt = DateTime.UtcNow
                };

                _context.StoredFiles.Add(storedFile);
                await _context.SaveChangesAsync();

                var paymentProof = new PaymentProof
                {
                    OrderKey = order.OrderKey,
                    StoredFileId = storedFile.StoredFileId,
                    TransactionReference = transactionReference?.Trim(),
                    SubmittedAt = DateTime.UtcNow,
                    ReviewStatus = "Pending"
                };

                _context.PaymentProofs.Add(paymentProof);

                await _context.SaveChangesAsync();
                await transaction.CommitAsync();

                return paymentProof;
            }
            catch
            {
                await _fileStorage.DeleteFileAsync(storageReference);
                throw;
            }
        }
    }
}
