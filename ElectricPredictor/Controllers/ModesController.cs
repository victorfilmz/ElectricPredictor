using ElectricPredictor.Core;
using ElectricPredictor.Core.Singleton;
using Microsoft.AspNetCore.Mvc;

namespace ElectricPredictor.Controllers
{
    public class ModesController : Controller
    {
        private readonly PredictionModeSingleton _mode;

        public ModesController(PredictionModeSingleton mode)
        {
            _mode = mode;
        }

        public IActionResult Index()
        {
            ViewBag.CurrentMode = _mode.CurrentMode;
            return View();
        }

        [HttpPost]
        public IActionResult Save(string mode)
        {
            _mode.CurrentMode = mode;

            return RedirectToAction("Index");
        }
    }
}