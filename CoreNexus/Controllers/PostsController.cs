using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CoreNexus.Data;
using CoreNexus.Models;
using Microsoft.AspNetCore.Authorization;

namespace CoreNexus.Controllers
{
    [Authorize]
    public class PostsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PostsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);

            var friendIds = await _context.Friendships
                .Where(f => f.IsAccepted && (f.RequesterId == userId || f.ReceiverId == userId))
                .Select(f => f.RequesterId == userId ? f.ReceiverId : f.RequesterId)
                .ToListAsync();

            var posts = await _context.Posts
                .Include(p => p.Author)
                .Where(p => p.Visibility == PostVisibility.Public ||
                            p.AuthorId == userId ||
                            (p.Visibility == PostVisibility.ForFriends && friendIds.Contains(p.AuthorId)))
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();

            return View(posts);
        }

        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(Post post)
        {
            post.AuthorId = _userManager.GetUserId(User)!;
            _context.Add(post);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        [Authorize(Roles = "Admin,Moderator")]
        public async Task<IActionResult> Edit(int id)
        {
            var post = await _context.Posts.FindAsync(id);
            if (post == null) return NotFound();
            return View(post);
        }
    }
}
