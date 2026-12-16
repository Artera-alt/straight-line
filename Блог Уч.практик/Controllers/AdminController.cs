using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Блог_Уч.практик.Data;
using Блог_Уч.практик.Models;

namespace Блог_Уч.практик.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly NewsRepository _repo;

        public AdminController(NewsRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            var articles = await _repo.GetArticlesAsync();
            return View(articles);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var categories = await _repo.GetAllCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Article article)
        {
            await _repo.AddArticleAsync(article);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var article = await _repo.GetArticleByIdAsync(id);
            if (article == null) return NotFound();

            var categories = await _repo.GetAllCategoriesAsync();
            ViewBag.Categories = new SelectList(categories, "Id", "Name", article.CategoryId);
            return View(article);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Article article)
        {
            await _repo.UpdateArticleAsync(article);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            await _repo.DeleteArticleAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
