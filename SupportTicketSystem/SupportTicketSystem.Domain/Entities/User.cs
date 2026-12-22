using SupportTicketSystem.Domain.Enums;

namespace SupportTicketSystem.Domain.Entities
{
    public class User : BaseEntity
    {
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _email = string.Empty;
        private string? _phoneNumber;
        private string _passwordHash = string.Empty;
        private UserRole _role = UserRole.Customer;

        public User() : base(Guid.NewGuid())
        {
        }

        public string FirstName
        {
            get { return _firstName; }
            set { _firstName = value; }
        }

        public string LastName
        {
            get { return _lastName; }
            set { _lastName = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string? PhoneNumber
        {
            get { return _phoneNumber; }
            set { _phoneNumber = value; }
        }

        public string PasswordHash
        {
            get { return _passwordHash; }
            set { _passwordHash = value; }
        }

        public UserRole Role
        {
            get { return _role; }
            set { _role = value; }
        }
    }
}
