namespace DoctorService.Domain.Entities
{
    public class Doctor
    {
        public Guid Id { get; private set; }
        public string FullName { get; private set; }
        public string Specialization { get; private set; }
        public string Email { get; private set; }
        public string Phone { get; private set; }

        protected Doctor() { }

        public Doctor(string fullName, string specialization, string email, string phone)
        {
            Id = Guid.NewGuid();
            SetName(fullName);
            SetSpecialization(specialization);
            SetEmail(email);
            SetPhone(phone);
        }

        public void SetName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Full name can't be empty");

            FullName = name;
        }

        public void SetSpecialization(string specialization)
        {
            if (string.IsNullOrWhiteSpace(specialization))
                throw new ArgumentException("Specialization can't be empty");

            Specialization = specialization;
        }

        public void SetEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new ArgumentException("Invalid email address.");

            Email = email;
        }

        public void SetPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone) || phone.Length < 10)
                throw new ArgumentException("Phone number must be at least 10 digits.");

            Phone = phone;
        }
    }
}
