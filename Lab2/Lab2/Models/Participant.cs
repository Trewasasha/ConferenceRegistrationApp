using System;

namespace Lab2.Models
{
    public class Participant
    {
        public string LastName { get; set; }
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public DateTime BirthDate { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Organization { get; set; }
        public string Position { get; set; }
        public bool ConsentToDataProcessing { get; set; }
        public DateTime RegistrationDate { get; set; }

        public string FullName => $"{LastName} {FirstName} {MiddleName}";

        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - BirthDate.Year;
                if (BirthDate.Date > today.AddYears(-age)) age--;
                return age;
            }
        }
    }
}
