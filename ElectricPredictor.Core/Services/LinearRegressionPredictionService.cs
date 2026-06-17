using ElectricPredictor.Core.DTOs;
using ElectricPredictor.Core.Interfaces;
using ElectricPredictor.Core.Services;

namespace ElectricPredictor.Core.Interfaces
{
    public class LinearRegressionPredictionService : IPredictionService
    {
        public PredictionResultDto Calculate(List<double> values)
        {
            int n = values.Count;

            List<int> x = Enumerable.Range(1, n).ToList();

            double sumX = x.Sum();
            double sumY = values.Sum();
            double sumXY = x.Zip(values, (a, b) => a * b).Sum();
            double sumX2 = x.Sum(v => v * v);

            double m = ((n * sumXY) - (sumX * sumY)) /
                       ((n * sumX2) - (sumX * sumX));

            double b = (sumY - (m * sumX)) / n;

            double prediction = (m * 13) + b;

            string trend = "Estable";

            if (m > 0)
                trend = "Alcista";
            else if (m < 0)
                trend = "Bajista";

            return new PredictionResultDto
            {
                PredictedValue = prediction,
                Slope = m,
                Trend = trend,
                Message = $"Predicción futura: {prediction:F2}"
            };
        }
    }
}