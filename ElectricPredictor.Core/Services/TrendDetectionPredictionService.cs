using ElectricPredictor.Core.DTOs;
using ElectricPredictor.Core.Interfaces;

namespace ElectricPredictor.Core.Services
{
    public class TrendDetectionPredictionService : IPredictionService
    {
        public PredictionResultDto Calculate(List<double> values)
        {
            int increases = 0;
            int decreases = 0;
            int stable = 0;

            for (int i = 1; i < values.Count; i++)
            {
                if (values[i] > values[i - 1])
                    increases++;
                else if (values[i] < values[i - 1])
                    decreases++;
                else
                    stable++;
            }

            string trend = "Estable";

            if (increases > decreases && increases > stable)
                trend = "Alcista";
            else if (decreases > increases && decreases > stable)
                trend = "Bajista";

            return new PredictionResultDto
            {
                Increases = increases,
                Decreases = decreases,
                Stable = stable,
                Trend = trend,
                Message = $"Tendencia general: {trend}"
            };
        }
    }
}