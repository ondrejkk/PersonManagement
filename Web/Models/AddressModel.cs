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
    public class AddressModel
    {
        [Display(Name = "Id")]
        public int Id { get; set; }

        public string? Adresa { get; set; }
        public string? Ulice { get; set; }
        public string? Mesto { get; set; }
        public string? PSC { get; set; }
        public string? Zeme { get; set; }

        public double? Latitude { get; set; }
        public double? Longitude { get; set; }

        public string? Nazev { get; set; }
    }
}
