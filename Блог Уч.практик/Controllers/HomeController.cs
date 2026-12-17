using Microsoft.AspNetCore.Mvc;
using Блог_Уч.практик.Data;
using Блог_Уч.практик.Models;

namespace Блог_Уч.практик.Controllers
{
    public class HomeController : Controller
    {
        private readonly ArticleRepository _articleRepo;
        private readonly CategoryRepository _categoryRepo;
        private readonly CommentRepository _commentRepo;

        public HomeController(
            ArticleRepository articleRepo,
            CategoryRepository categoryRepo,
            CommentRepository commentRepo)
        {
            _articleRepo = articleRepo;
            _categoryRepo = categoryRepo;
            _commentRepo = commentRepo;
        }

        public async Task<IActionResult> Index(string? category, string? search)
        {
            var articles = await _articleRepo.GetArticlesAsync(category, search);
            ViewBag.Categories = await _categoryRepo.GetAllCategoriesAsync();

            if (!string.IsNullOrEmpty(category))
                ViewData["Title"] = await _categoryRepo.GetCategoryNameBySlugAsync(category) ?? "Новости";
            else
                ViewData["Title"] = "Картина дня";

            return View(articles);
        }

        public async Task<IActionResult> Details(int id)
        {
            var article = await _articleRepo.GetArticleByIdAsync(id);
            if (article == null) return NotFound();

            ViewBag.Categories = await _categoryRepo.GetAllCategoriesAsync();
            return View(article);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(Comment comment)
        {
            if (ModelState.IsValid)
            {
                await _commentRepo.AddCommentAsync(comment);
            }
            return RedirectToAction(nameof(Details), new { id = comment.ArticleId });
        }
    }
}