using System.ComponentModel.DataAnnotations;

namespace ElectricPredictor.ViewModels
{
    public class ConsumptionInputViewModel
    {
        [Required]
        public string DataInput { get; set; } = string.Empty;
    }
}