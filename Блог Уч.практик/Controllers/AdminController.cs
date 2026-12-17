using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Блог_Уч.практик.Data;
using Блог_Уч.практик.Models;

namespace Блог_Уч.практик.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly ArticleRepository _articleRepo;
        private readonly CategoryRepository _categoryRepo;

        public AdminController(
            ArticleRepository articleRepo,
            CategoryRepository categoryRepo)
        {
            _articleRepo = articleRepo;
            _categoryRepo = categoryRepo;
        }

        public async Task<IActionResult> Index()
        {
            var articles = await _articleRepo.GetArticlesAsync();
            return View(articles);
        }

        public async Task<IActionResult> Create()
        {
            ViewBag.Categories = await _categoryRepo.GetAllCategoriesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Article article)
        {
            if (ModelState.IsValid)
            {
                await _articleRepo.AddArticleAsync(article);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = await _categoryRepo.GetAllCategoriesAsync();
            return View(article);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var article = await _articleRepo.GetArticleByIdAsync(id);
            if (article == null) return NotFound();

            ViewBag.Categories = await _categoryRepo.GetAllCategoriesAsync();
            return View(article);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Article article)
        {
            if (ModelState.IsValid)
            {
                await _articleRepo.UpdateArticleAsync(article);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Categories = await _categoryRepo.GetAllCategoriesAsync();
            return View(article);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _articleRepo.DeleteArticleAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}