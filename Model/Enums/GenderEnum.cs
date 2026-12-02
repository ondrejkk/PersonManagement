using System.ComponentModel.DataAnnotations;

namespace Model.Enums
{
    public enum GenderEnum
    {
        /// <summary>
        /// Muž
        /// </summary>
        [Display(Name = "Muž")]
        Male,
        /// <summary>
        /// Žena
        /// </summary>
        [Display(Name = "Žena")]
        Female,
    }
}
