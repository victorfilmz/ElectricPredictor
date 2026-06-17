using ElectricPredictor.Core.DTOs;

namespace ElectricPredictor.Core.Interfaces
{
    public interface IPredictionService
    {
        PredictionResultDto Calculate(List<double> values);
    }
}