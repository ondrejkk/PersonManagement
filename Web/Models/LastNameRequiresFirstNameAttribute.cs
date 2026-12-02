using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = false)]
    public class LastNameRequiresFirstNameAttribute : ValidationAttribute, IClientModelValidator
    {
        private readonly string _firstNameProperty;

        public LastNameRequiresFirstNameAttribute(string firstNameProperty)
        {
            _firstNameProperty = firstNameProperty;
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var lastName = value as string;

            var firstNameProperty = validationContext.ObjectType.GetProperty(_firstNameProperty);
            if (firstNameProperty == null)
            {
                return new ValidationResult($"Property '{_firstNameProperty}' nebyla nalezena.");
            }

            var firstNameValue = firstNameProperty.GetValue(validationContext.ObjectInstance) as string;

            if (string.IsNullOrWhiteSpace(firstNameValue))
            {
                return new ValidationResult(ErrorMessage ?? "Nelze zadat příjmení bez vyplnění jména.");
            }

            return ValidationResult.Success;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-lastnamerequiresfirstname", ErrorMessage ?? "Nelze zadat příjmení bez jména.");

            // id elementu musí odpovídat tomu, co vygeneruje Razor (většinou PascalCase)
            string firstNameId = context.ModelMetadata.ContainerType
                ?.GetProperty(_firstNameProperty)
                ?.Name;

            if (!string.IsNullOrEmpty(firstNameId))
            {
                MergeAttribute(context.Attributes, "data-val-lastnamerequiresfirstname-firstname", "#" + firstNameId);
            }
        }


        private bool MergeAttribute(IDictionary<string, string> attributes, string key, string value)
        {
            if (attributes.ContainsKey(key))
            {
                return false;
            }

            attributes.Add(key, value);
            return true;
        }
    }
}
