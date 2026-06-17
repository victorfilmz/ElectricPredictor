using ElectricPredictor.Core.DTOs;
using ElectricPredictor.Core.Interfaces;

namespace ElectricPredictor.Core.Services
{
    public class SmaPredictionService : IPredictionService
    {
        public PredictionResultDto Calculate(List<double> values)
        {
            var lastThree = values.TakeLast(3).ToList();

            double average = lastThree.Average();
            double latest = values.Last();

            string trend = "Estable";

            if (average > latest)
                trend = "Alcista";
            else if (average < latest)
                trend = "Bajista";

            return new PredictionResultDto
            {
                Average = average,
                PredictedValue = average,
                Trend = trend,
                Message = $"Consumo estimado próximo mes: {average:F2}"
            };
        }
    }
}