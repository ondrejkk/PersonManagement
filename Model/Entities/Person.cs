using System.ComponentModel.DataAnnotations.Schema;
using Model.Enums;

namespace Model.Entities
{
    [Table("person")]
    public class Person
    {
        public int Id { get; set; }

        public string? FirstName { get; set; }

        public string? LastName { get; set; }

        [NotMapped]
        public int? Age
        {
            get
            {
                if (!DateOfBirth.HasValue)
                    return null;

                var today = DateTime.Today;
                var dob = DateOfBirth.Value.ToDateTime(TimeOnly.MinValue);

                var age = today.Year - dob.Year;

                if (dob.Date > today.AddYears(-age)) age--;

                return age;
            }
        }

        public GenderEnum Gender { get; set; }

        public DateOnly? DateOfBirth { get; set; }

        public string? DocumentId { get; set; }

        public int? AddressId { get; set; }

        public Address Address { get; set; }
    }
}
