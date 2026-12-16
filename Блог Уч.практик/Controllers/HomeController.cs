using Microsoft.AspNetCore.Mvc;
using Блог_Уч.практик.Data;
using Блог_Уч.практик.Models;

namespace Блог_Уч.практик.Controllers
{
    public class HomeController : Controller
    {
        private readonly NewsRepository _repo;

        public HomeController(NewsRepository repo)
        {
            _repo = repo;
        }

        public async Task<IActionResult> Index(string? category, string? search)
        {
            if (!string.IsNullOrEmpty(category))
            {
                var catName = await _repo.GetCategoryNameBySlugAsync(category);
                ViewData["PageHeading"] = catName ?? "Рубрика";
            }
            else if (!string.IsNullOrWhiteSpace(search))
            {
                ViewData["PageHeading"] = $"Результаты поиска: «{search}»";
            }
            else
            {
                ViewData["PageHeading"] = "Картина дня";
            }

            ViewData["SearchQuery"] = search;
            var articles = await _repo.GetArticlesAsync(category, search);
            return View(articles);
        }

        public async Task<IActionResult> Details(int id)
        {
            var article = await _repo.GetArticleByIdAsync(id);
            if (article == null) return NotFound();

            return View(article);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddComment(int articleId, string authorName, string text)
        {
            if (!string.IsNullOrWhiteSpace(authorName) && !string.IsNullOrWhiteSpace(text))
            {
                await _repo.AddCommentAsync(new Comment
                {
                    ArticleId = articleId,
                    AuthorName = authorName.Trim(),
                    Text = text.Trim()
                });
            }
            return RedirectToAction(nameof(Details), new { id = articleId });
        }

        public IActionResult Privacy() => View();
    }
}
