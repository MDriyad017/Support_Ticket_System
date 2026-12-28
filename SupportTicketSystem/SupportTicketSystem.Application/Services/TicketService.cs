using SupportTicketSystem.Application.Dtos;
using SupportTicketSystem.Application.Interfaces;
using SupportTicketSystem.Application.Interfaces.iRepo;
using SupportTicketSystem.Application.Interfaces.iServices;
using SupportTicketSystem.Application.Mappings;
using SupportTicketSystem.Domain.Entities;

namespace SupportTicketSystem.Application.Services
{
    public class TicketService : ITicketService
    {
        public const long MaxFileSize = 5 * 1024 * 1024;
        public const int MaxAttachments = 5;

        private static readonly Dictionary<string, string> AllowedTypes = new(StringComparer.OrdinalIgnoreCase)
        {
            [".png"] = "image/png",
            [".jpg"] = "image/jpeg",
            [".jpeg"] = "image/jpeg",
            [".pdf"] = "application/pdf",
            [".txt"] = "text/plain"
        };

        private readonly ITicketRepository _ticketRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IFileStorage _fileStorage;

        public TicketService(
            ITicketRepository ticketRepository,
            ICategoryRepository categoryRepository,
            IFileStorage fileStorage)
        {
            _ticketRepository = ticketRepository;
            _categoryRepository = categoryRepository;
            _fileStorage = fileStorage;
        }

        public TicketDto? CreateTicket(Guid customerId, CreateTicketDto createTicketDto)
        {
            if (_categoryRepository.GetCategoryById(createTicketDto.CategoryId) == null)
            {
                return null;
            }

            // Status (Open) and priority (Medium) come from the entity defaults.
            var createdTicket = _ticketRepository.AddTicket(new Ticket()
            {
                CustomerId = customerId,
                CategoryId = createTicketDto.CategoryId,
                Title = createTicketDto.Title.Trim(),
                Description = createTicketDto.Description.Trim()
            });

            return createdTicket.ToDto();
        }

        public TicketDto? GetTicketById(Guid id)
        {
            return _ticketRepository.GetTicketById(id)?.ToDto();
        }

        public AttachmentDto? AddAttachment(Guid ticketId, Guid customerId, string fileName, long fileSize, Stream content)
        {
            var ticket = _ticketRepository.GetTicketById(ticketId);
            var safeName = Path.GetFileName(fileName);
            var extension = Path.GetExtension(safeName);

            if (ticket == null || ticket.CustomerId != customerId ||
                fileSize <= 0 || fileSize > MaxFileSize ||
                safeName.Length > 255 ||
                !AllowedTypes.TryGetValue(extension, out var contentType) ||
                _ticketRepository.CountAttachments(ticketId) >= MaxAttachments)
            {
                return null;
            }

            var attachment = _ticketRepository.AddAttachment(new Attachment()
            {
                TicketId = ticketId,
                UploadedById = customerId,
                FileName = safeName,
                FilePath = _fileStorage.Save(content, extension.ToLowerInvariant()),
                ContentType = contentType,
                FileSize = fileSize
            });

            return attachment.ToDto();
        }
    }
}
