using ElectricPredictor.Core.DTOs;
using ElectricPredictor.Core.Interfaces;

namespace ElectricPredictor.Core.Services
{
    public class PercentageVariationPredictionService : IPredictionService
    {
        public PredictionResultDto Calculate(List<double> values)
        {
            List<double> variations = new();
            List<string> results = new();

            results.Add("Mes 1 → n/a");

            for (int i = 1; i < values.Count; i++)
            {
                if (values[i - 1] == 0)
                {
                    results.Add($"Mes {i + 1} → No calculable");
                    continue;
                }

                double variation = ((values[i] - values[i - 1]) / values[i - 1]) * 100;

                variations.Add(variation);

                results.Add($"Mes {i + 1} → {variation:F2}%");
            }

            double average = variations.Average();

            string trend = "Estable";

            if (average > 1)
                trend = "Aumentando";
            else if (average < -1)
                trend = "Disminuyendo";

            return new PredictionResultDto
            {
                AverageVariation = average,
                MonthlyVariations = results,
                Trend = trend,
                Message = $"Promedio variación: {average:F2}%"
            };
        }
    }
}