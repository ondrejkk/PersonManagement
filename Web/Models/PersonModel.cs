using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model.Enums;
using Resources;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using ValidationContext = System.ComponentModel.DataAnnotations.ValidationContext;
using ValidationResult = System.ComponentModel.DataAnnotations.ValidationResult;

namespace Web.Models
{
    public class PersonModel : IValidatableObject
    {
        [Display(Name = "Id")]
        public int Id { get; set; }

        [Display(Name = nameof(PersonRes.FirstName), ResourceType = typeof(PersonRes))]
        [Required(ErrorMessage = "Zadejte jméno")]
        public string? Jmeno { get; set; }

        [Display(Name = nameof(PersonRes.LastName), ResourceType = typeof(PersonRes))]
        [Required(ErrorMessage = "Zadejte příjmení")]
        public string? Prijmeni { get; set; }

        [Display(Name = nameof(PersonRes.Age), ResourceType = typeof(PersonRes))]
        public int? Vek { get; set; }

        [Display(Name = nameof(PersonRes.Gender), ResourceType = typeof(PersonRes))]
        public GenderEnum Pohlavi { get; set; } = GenderEnum.Male;

        [Display(Name = nameof(PersonRes.DateOfBirth), ResourceType = typeof(PersonRes))]
        public DateOnly? DatumNarozeni { get; set; }

        [Display(Name = nameof(PersonRes.DocumentID), ResourceType = typeof(PersonRes))]
        [Required(ErrorMessage = "Zadejte číslo občanského průkazu")]
        public string? CisloOP { get; set; }

        public int Radek { get; set; }

        public int? Den { get; set; }
        public int? Mesic { get; set; }
        public int? Rok { get; set; }

        public List<SelectListItem>? PohlaviMoznosti { get; set; }

        public AddressModel? Adresa { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (CisloOP == null)
                yield return new ValidationResult("Zadejte číslo občanského průkazu", new[] { nameof(CisloOP) });

            if (Den == null || Mesic == null || Rok == null)
                yield return new ValidationResult("Zadejte prosím celé datum narození", new[] { "DatumNarozeni", "Den", "Mesic", "Rok" });

            //if (Pohlavi == null)
            //    yield return new ValidationResult("Zadejte prosím pohlaví", new[] { nameof(Pohlavi) });

        }
    }
}
