using C48_MVCProjectG02.Repositories.Interfaces;
using C48_MVCProjectG02.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;

namespace C48_MVCProjectG02.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public IActionResult IndexTest()
        {
            return View();
        }

        public async Task<IActionResult> Index()
        {
            var plans = await _planRepository.GetAllAsync();
            var viewModels = plans.Select(plan => new PlanViewModel
            {
                Id = plan.Id,
                Name = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price,
                IsActive = plan.IsActive
            }).ToList();

            return View(viewModels);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            if (id <= 0)
                return BadRequest();

            var plan = await _planRepository.GetByIdAsync(id);
            if (plan is null)
                return NotFound();

            ViewData["Title"] = "Edit Plan";

            var model = new UpdatePlanViewModel
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdatePlanViewModel model)
        {
            if (id <= 0)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Edit Plan";
                return View(model);
            }

            var plan = await _planRepository.GetByIdAsync(id);
            if (plan is null)
                return NotFound();

            // Copy only allowed fields to prevent overposting
            plan.Description = model.Description;
            plan.DurationDays = model.DurationDays;
            plan.Price = model.Price;
            plan.UpdatedAt = DateTime.UtcNow;

            _planRepository.Update(plan);
            var saved = await _planRepository.SaveChangesAsync();

            if (saved > 0)
                TempData["SuccessMessage"] = "Plan updated successfully.";
            else
                TempData["ErrorMessage"] = "Failed to update plan.";

            return RedirectToAction(nameof(Index));
        }
    }
}
