using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication1.Data;
using WebApplication1.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;
using WebApplication1.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationContext _context;
        private readonly IAuthorizationService _authService;
        private readonly UserManager<User> _userManager;

        public HomeController(ApplicationContext context, IAuthorizationService authService, UserManager<User> userManager)
        {
            _context = context;
            _authService = authService;
            _userManager = userManager;
        }


        public async Task<IActionResult> Index()
        {
            var recipes = await _context.Recipes
                .Include(r => r.User)
                .Include(r => r.RecipeVisibility)
                .ToListAsync();

            // Фильтруем рецепты в зависимости от прав доступа
            var accessibleRecipes = new List<Recipe>();

            foreach (var recipe in recipes)
            {
                var authResult = await _authService.AuthorizeAsync(User, recipe,RecipeOperations.View);
                if (authResult.Succeeded)
                {
                    accessibleRecipes.Add(recipe);
                }
            }

            return View(accessibleRecipes);
        }


        public async Task<IActionResult> GetRecipe(int id)
        {
            var currentRecipe = await _context.Recipes
                .Include(r => r.User)
                .Include(r => r.RecipeVisibility)
                .FirstOrDefaultAsync(e => e.Id == id);

            if (currentRecipe == null)
            {
                return NotFound();
            }

            var authResult = await _authService.AuthorizeAsync(User, currentRecipe, RecipeOperations.View);
            if (!authResult.Succeeded)
            {
                return Forbid();
            }

            return View(currentRecipe);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Create()
        {
            var visibilities = await _context.RecipeVisibilities.ToListAsync();
            ViewBag.Visibilities = new SelectList(visibilities, "Id", "Name");
            return View();
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRecipeViewModel model)
        {
            if (ModelState.IsValid)
            {
                var currentUser = await _userManager.GetUserAsync(User);
                if (currentUser == null)
                {
                    return RedirectToAction("Login", "Account");
                }

                var recipe = new Recipe
                {
                    Name = model.Name,
                    Description = model.Description,
                    RecipeVisibilityId = model.RecipeVisibilityId,
                    UserId = currentUser.Id
                };

                _context.Recipes.Add(recipe);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            var visibilities = await _context.RecipeVisibilities.ToListAsync();
            ViewBag.Visibilities = new SelectList(visibilities, "Id", "Name", model.RecipeVisibilityId);
            return View(model);
        }

        [HttpGet]
        [Authorize]
        public async Task<IActionResult> Edit(int id)
        {
            var recipe = await _context.Recipes
                .Include(r => r.RecipeVisibility)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (recipe == null)
            {
                return NotFound();
            }

            var authResult = await _authService.AuthorizeAsync(User, recipe, RecipeOperations.Edit);
            if (!authResult.Succeeded)
            {
                return Forbid();
            }

            var model = new CreateRecipeViewModel
            {
                Name = recipe.Name,
                Description = recipe.Description,
                RecipeVisibilityId = recipe.RecipeVisibilityId
            };

            var visibilities = await _context.RecipeVisibilities.ToListAsync();
            ViewBag.Visibilities = new SelectList(visibilities, "Id", "Name", model.RecipeVisibilityId);
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CreateRecipeViewModel model)
        {
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe == null)
            {
                return NotFound();
            }

            var authResult = await _authService.AuthorizeAsync(User, recipe, RecipeOperations.Edit);
            if (!authResult.Succeeded)
            {
                return Forbid();
            }

            if (ModelState.IsValid)
            {
                recipe.Name = model.Name;
                recipe.Description = model.Description;
                recipe.RecipeVisibilityId = model.RecipeVisibilityId;

                _context.Update(recipe);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            var visibilities = await _context.RecipeVisibilities.ToListAsync();
            ViewBag.Visibilities = new SelectList(visibilities, "Id", "Name", model.RecipeVisibilityId);
            return View(model);
        }

        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var recipe = await _context.Recipes.FindAsync(id);
            if (recipe == null)
            {
                return NotFound();
            }

            var authResult = await _authService.AuthorizeAsync(User, recipe, RecipeOperations.Delete);
            if (!authResult.Succeeded)
            {
                return Forbid();
            }

            _context.Recipes.Remove(recipe);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }



    }
}
