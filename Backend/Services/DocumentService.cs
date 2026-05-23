using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using BimasaktiRepository.Backend.Engines;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;

namespace BimasaktiRepository.Backend.Services
{
    public interface IDocumentService
    {
        Task<Document> SubmitDocumentAsync(string title, string description, IFormFile file, string submittedById);
        Task<Document?> ReviewDocumentAsync(int documentId, DocumentStatus status, string? comments, string approvedById);
        Task<IEnumerable<Document>> GetDocumentsForUserAsync(string userId, UserRole role);
        Task<Document?> GetDocumentByIdAsync(int id);
        string GetPhysicalFilePath(Document document);
    }

    public class DocumentService : IDocumentService
    {
        private readonly AppDbContext _context;
        private readonly string _assetsFolder;

        public DocumentService(AppDbContext context)
        {
            _context = context;
            _assetsFolder = Path.Combine(AppContext.BaseDirectory, "Assets");
            
            if (!Directory.Exists(_assetsFolder))
            {
                Directory.CreateDirectory(_assetsFolder);
            }
        }

        public async Task<Document> SubmitDocumentAsync(string title, string description, IFormFile file, string submittedById)
        {
            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("Uploaded file is invalid.");
            }

            var uniqueFileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(_assetsFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var document = new Document
            {
                Title = title,
                Description = description,
                FileName = file.FileName,
                FilePath = uniqueFileName,
                Status = DocumentStatus.Pending,
                SubmittedById = submittedById,
                SubmittedAt = DateTime.UtcNow
            };

            _context.Documents.Add(document);
            await _context.SaveChangesAsync();

            return document;
        }

        public async Task<Document?> ReviewDocumentAsync(int documentId, DocumentStatus status, string? comments, string approvedById)
        {
            var document = await _context.Documents
                .Include(d => d.SubmittedBy)
                .FirstOrDefaultAsync(d => d.Id == documentId);

            if (document == null)
            {
                return null;
            }

            if (status != DocumentStatus.Approved && status != DocumentStatus.Rejected)
            {
                throw new ArgumentException("Invalid review status. Must be Approved or Rejected.");
            }

            document.Status = status;
            document.Comments = comments;
            document.ApprovedById = approvedById;
            document.ReviewedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return document;
        }

        public async Task<IEnumerable<Document>> GetDocumentsForUserAsync(string userId, UserRole role)
        {
            var query = _context.Documents
                .Include(d => d.SubmittedBy)
                .Include(d => d.ApprovedBy)
                .AsQueryable();

            if (role == UserRole.Customer)
            {
                return await query.Where(d => d.Status == DocumentStatus.Approved).ToListAsync();
            }
            else if (role == UserRole.Staff)
            {
                return await query.Where(d => d.SubmittedById == userId).ToListAsync();
            }
            else if (role == UserRole.Superior)
            {
                return await query.ToListAsync();
            }

            return Array.Empty<Document>();
        }

        public async Task<Document?> GetDocumentByIdAsync(int id)
        {
            return await _context.Documents
                .Include(d => d.SubmittedBy)
                .Include(d => d.ApprovedBy)
                .FirstOrDefaultAsync(d => d.Id == id);
        }

        public string GetPhysicalFilePath(Document document)
        {
            return Path.Combine(_assetsFolder, document.FilePath);
        }
    }
}
