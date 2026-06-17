namespace ElectricPredictor.Core.DTOs
{
    public class PredictionResultDto
    {
        public double PredictedValue { get; set; }

        public double Average { get; set; }

        public double Slope { get; set; }

        public double AverageVariation { get; set; }

        public List<string> MonthlyVariations { get; set; } = new();

        public int Increases { get; set; }

        public int Decreases { get; set; }

        public int Stable { get; set; }

        public string Trend { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;
    }
}