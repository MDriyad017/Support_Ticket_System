namespace SupportTicketSystem.Domain.Entities
{
    public class Attachment : BaseEntity
    {
        private Guid _ticketId;
        private Guid _uploadedById;
        private string _fileName = string.Empty;
        private string _filePath = string.Empty;
        private string _contentType = string.Empty;
        private long _fileSize;

        public Attachment() : base(Guid.NewGuid())
        {
        }

        public Guid TicketId
        {
            get { return _ticketId; }
            set { _ticketId = value; }
        }

        public Guid UploadedById
        {
            get { return _uploadedById; }
            set { _uploadedById = value; }
        }

        public string FileName
        {
            get { return _fileName; }
            set { _fileName = value; }
        }

        public string FilePath
        {
            get { return _filePath; }
            set { _filePath = value; }
        }

        public string ContentType
        {
            get { return _contentType; }
            set { _contentType = value; }
        }

        public long FileSize
        {
            get { return _fileSize; }
            set { _fileSize = value; }
        }

        // Navigation Properties
        public Ticket Ticket { get; set; } = null!;
        public User UploadedBy { get; set; } = null!;
    }
}
