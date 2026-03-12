using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using CoreNexus.Data;
using CoreNexus.Models;

namespace CoreNexus.Controllers
{
    public class FriendsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FriendsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User);
            var friends = await _context.Friendships
                .Include(f => f.Requester).Include(f => f.Receiver)
                .Where(f => (f.RequesterId == userId || f.ReceiverId == userId) && f.IsAccepted)
                .ToListAsync();
            return View(friends);
        }

        public async Task<IActionResult> SendRequest(string receiverId)
        {
            var senderId = _userManager.GetUserId(User);
            if (senderId == receiverId) return BadRequest();

            var friendship = new Friendship { RequesterId = senderId!, ReceiverId = receiverId, IsAccepted = false };
            _context.Friendships.Add(friendship);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> AcceptRequest(int requestId)
        {
            var friendship = await _context.Friendships.FindAsync(requestId);
            if (friendship != null)
            {
                friendship.IsAccepted = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}

