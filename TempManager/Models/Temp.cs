using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
namespace TempManager.Models

{
    public class Temp
    {
        public int Id { get; set; }

        [Required]
        [Remote(action: "CheckDate", controller: "Validation")]
        public DateTime? Date { get; set; }

        [Required]
        [Range(-200, 200, ErrorMessage = "Temperature must be between -200 and 200 degrees.")]
        public double? Low { get; set; }

        [Required]
        [Range(-200, 200, ErrorMessage = "Temperature must be between -200 and 200 degrees.")]
        public double? High { get; set; }
    }
}
