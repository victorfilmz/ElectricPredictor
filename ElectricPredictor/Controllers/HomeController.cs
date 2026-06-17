using ElectricPredictor.Core.Interfaces;
using ElectricPredictor.Core.Services;
using ElectricPredictor.Core.Singleton;
using ElectricPredictor.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace ElectricPredictor.Controllers
{
    public class HomeController : Controller
    {
        private readonly PredictionModeSingleton _mode;

        public HomeController(PredictionModeSingleton mode)
        {
            _mode = mode;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Index(ConsumptionInputViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var lines = vm.DataInput
                .Split('\n', StringSplitOptions.RemoveEmptyEntries);

            if (lines.Length != 12)
            {
                ModelState.AddModelError("", "Debe ingresar exactamente 12 registros");
                return View(vm);
            }

            List<double> values = new();

            foreach (var line in lines)
            {
                var parts = line.Split(',');

                if (parts.Length != 2)
                {
                    ModelState.AddModelError("", "Formato inválido");
                    return View(vm);
                }

                if (!double.TryParse(parts[1], out double value))
                {
                    ModelState.AddModelError("", "Consumo inválido");
                    return View(vm);
                }

                values.Add(value);
            }

            IPredictionService service = _mode.CurrentMode switch
            {
                "Regression" => new LinearRegressionPredictionService(),
                "Variation" => new PercentageVariationPredictionService(),
                "Trend" => new TrendDetectionPredictionService(),
                _ => new SmaPredictionService()
            };

            var result = service.Calculate(values);

            ViewBag.Result = result;
            ViewBag.Mode = _mode.CurrentMode;

            return View(vm);
        }
    }
}