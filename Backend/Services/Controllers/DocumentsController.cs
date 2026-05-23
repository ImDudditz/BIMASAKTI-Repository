using System;
using System.IO;
using System.Security.Claims;
using System.Threading.Tasks;
using BimasaktiRepository.Backend.Engines;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BimasaktiRepository.Backend.Services.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DocumentsController : ControllerBase
    {
        private readonly IDocumentService _documentService;
        private readonly IDocumentProcessorEngine _documentProcessor;

        public DocumentsController(IDocumentService documentService, IDocumentProcessorEngine documentProcessor)
        {
            _documentService = documentService;
            _documentProcessor = documentProcessor;
        }

        private string GetCurrentUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (claim == null)
            {
                throw new InvalidOperationException("User ID is missing in current claims.");
            }
            return claim.Value;
        }

        private UserRole GetCurrentUserRole()
        {
            var claim = User.FindFirst(ClaimTypes.Role);
            if (claim == null || !Enum.TryParse<UserRole>(claim.Value, out var role))
            {
                throw new InvalidOperationException("User role is missing or invalid in current claims.");
            }
            return role;
        }

        [HttpPost("submit")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> Submit([FromForm] string title, [FromForm] string description, IFormFile file)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                return BadRequest(new { message = "Title is required." });
            }

            if (file == null || file.Length == 0)
            {
                return BadRequest(new { message = "A valid file is required." });
            }

            try
            {
                var userId = GetCurrentUserId();
                var doc = await _documentService.SubmitDocumentAsync(title, description, file, userId);
                return CreatedAtAction(nameof(GetById), new { id = doc.Id }, new
                {
                    id = doc.Id,
                    title = doc.Title,
                    description = doc.Description,
                    fileName = doc.FileName,
                    status = doc.Status.ToString(),
                    submittedAt = doc.SubmittedAt
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error uploading document: {ex.Message}" });
            }
        }

        public class GenerateDto
        {
            public string Title { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public DocumentType Type { get; set; }
            public string Content { get; set; } = string.Empty;
        }

        [HttpPost("generate")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> Generate([FromBody] GenerateDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Title) || string.IsNullOrWhiteSpace(dto.Content))
            {
                return BadRequest(new { message = "Title and content are required." });
            }

            try
            {
                var fileExtension = dto.Type switch
                {
                    DocumentType.Word => ".docx",
                    DocumentType.Excel => ".xlsx",
                    DocumentType.PowerPoint => ".pptx",
                    DocumentType.Pdf => ".pdf",
                    _ => ".txt"
                };

                var fileName = $"{dto.Title.Replace(" ", "_")}{fileExtension}";
                var bytes = _documentProcessor.CreateDocument(dto.Type, dto.Title, dto.Content);

                using (var stream = new MemoryStream(bytes))
                {
                    var formFile = new FormFile(stream, 0, bytes.Length, "file", fileName)
                    {
                        Headers = new HeaderDictionary(),
                        ContentType = dto.Type switch
                        {
                            DocumentType.Word => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
                            DocumentType.Excel => "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                            DocumentType.PowerPoint => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
                            DocumentType.Pdf => "application/pdf",
                            _ => "text/plain"
                        }
                    };

                    var userId = GetCurrentUserId();
                    var doc = await _documentService.SubmitDocumentAsync(dto.Title, dto.Description, formFile, userId);

                    return CreatedAtAction(nameof(GetById), new { id = doc.Id }, new
                    {
                        id = doc.Id,
                        title = doc.Title,
                        description = doc.Description,
                        fileName = doc.FileName,
                        status = doc.Status.ToString(),
                        submittedAt = doc.SubmittedAt
                    });
                }
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error generating document: {ex.Message}" });
            }
        }

        public class ReviewDto
        {
            public DocumentStatus Status { get; set; }
            public string? Comments { get; set; }
        }

        [HttpPost("{id}/review")]
        [Authorize(Roles = "Superior")]
        public async Task<IActionResult> Review(int id, [FromBody] ReviewDto dto)
        {
            var userId = GetCurrentUserId();
            var doc = await _documentService.ReviewDocumentAsync(id, dto.Status, dto.Comments, userId);
            
            if (doc == null)
            {
                return NotFound(new { message = "Document not found." });
            }

            return Ok(new
            {
                id = doc.Id,
                title = doc.Title,
                status = doc.Status.ToString(),
                comments = doc.Comments,
                reviewedAt = doc.ReviewedAt
            });
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var userId = GetCurrentUserId();
            var role = GetCurrentUserRole();
            
            var docs = await _documentService.GetDocumentsForUserAsync(userId, role);
            return Ok(docs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var doc = await _documentService.GetDocumentByIdAsync(id);
            if (doc == null)
            {
                return NotFound(new { message = "Document not found." });
            }

            var userId = GetCurrentUserId();
            var role = GetCurrentUserRole();

            // Authorization guards
            if (role == UserRole.Customer && doc.Status != DocumentStatus.Approved)
            {
                return Forbid();
            }
            if (role == UserRole.Staff && doc.SubmittedById != userId)
            {
                return Forbid();
            }

            return Ok(doc);
        }

        [HttpGet("{id}/metadata")]
        public async Task<IActionResult> GetMetadata(int id)
        {
            var doc = await _documentService.GetDocumentByIdAsync(id);
            if (doc == null)
            {
                return NotFound(new { message = "Document not found." });
            }

            var userId = GetCurrentUserId();
            var role = GetCurrentUserRole();

            // Check permissions
            if (role == UserRole.Customer && doc.Status != DocumentStatus.Approved)
            {
                return Forbid();
            }
            if (role == UserRole.Staff && doc.SubmittedById != userId)
            {
                return Forbid();
            }

            var physicalPath = _documentService.GetPhysicalFilePath(doc);
            if (!System.IO.File.Exists(physicalPath))
            {
                return NotFound(new { message = "Physical file not found on the server." });
            }

            try
            {
                var meta = _documentProcessor.ExtractMetadata(physicalPath);
                return Ok(meta);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error reading document metadata: {ex.Message}" });
            }
        }

        public class UpdateContentDto
        {
            public string Content { get; set; } = string.Empty;
        }

        [HttpPut("{id}/update-content")]
        [Authorize(Roles = "Staff")]
        public async Task<IActionResult> UpdateContent(int id, [FromBody] UpdateContentDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.Content))
            {
                return BadRequest(new { message = "Content cannot be empty." });
            }

            var doc = await _documentService.GetDocumentByIdAsync(id);
            if (doc == null)
            {
                return NotFound(new { message = "Document not found." });
            }

            var userId = GetCurrentUserId();
            if (doc.SubmittedById != userId)
            {
                return Forbid();
            }

            if (doc.Status == DocumentStatus.Approved)
            {
                return BadRequest(new { message = "Cannot update content of an approved document." });
            }

            var physicalPath = _documentService.GetPhysicalFilePath(doc);
            if (!System.IO.File.Exists(physicalPath))
            {
                return NotFound(new { message = "Physical file not found on the server." });
            }

            try
            {
                _documentProcessor.UpdateDocument(physicalPath, dto.Content);

                // Reset status to Pending so that Superiors must re-review any modified contents!
                await _documentService.ReviewDocumentAsync(doc.Id, DocumentStatus.Pending, "Content updated by Staff.", userId);

                return Ok(new { message = "Document content updated successfully, returned to Pending review." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = $"Error updating document content: {ex.Message}" });
            }
        }

        [HttpGet("{id}/download")]
        public async Task<IActionResult> Download(int id)
        {
            var doc = await _documentService.GetDocumentByIdAsync(id);
            if (doc == null)
            {
                return NotFound(new { message = "Document not found." });
            }

            var userId = GetCurrentUserId();
            var role = GetCurrentUserRole();

            // Check permissions
            if (role == UserRole.Customer && doc.Status != DocumentStatus.Approved)
            {
                return Forbid();
            }
            if (role == UserRole.Staff && doc.SubmittedById != userId)
            {
                return Forbid();
            }

            var physicalPath = _documentService.GetPhysicalFilePath(doc);
            if (!System.IO.File.Exists(physicalPath))
            {
                return NotFound(new { message = "Physical file not found on the server." });
            }

            var contentType = "application/octet-stream";
            return PhysicalFile(physicalPath, contentType, doc.FileName);
        }
    }
}
