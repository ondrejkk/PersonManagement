using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using System.ComponentModel.DataAnnotations;

namespace Web.Models
{
    public class ValidDateAttribute : ValidationAttribute, IClientModelValidator
    {
        public string DaySelector { get; }
        public string MonthSelector { get; }
        public string YearSelector { get; }

        public ValidDateAttribute(string daySelector, string monthSelector, string yearSelector)
        {
            DaySelector = daySelector;
            MonthSelector = monthSelector;
            YearSelector = yearSelector;
            ErrorMessage = "Zadejte prosím platné datum narození.";
        }

        public override bool IsValid(object value)
        {
            // Server-side validace, pokud chceš
            return true;
        }

        public void AddValidation(ClientModelValidationContext context)
        {
            MergeAttribute(context.Attributes, "data-val", "true");
            MergeAttribute(context.Attributes, "data-val-validdate", ErrorMessage);
            MergeAttribute(context.Attributes, "data-val-validdate-dayselector", DaySelector);
            MergeAttribute(context.Attributes, "data-val-validdate-monthselector", MonthSelector);
            MergeAttribute(context.Attributes, "data-val-validdate-yearselector", YearSelector);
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
