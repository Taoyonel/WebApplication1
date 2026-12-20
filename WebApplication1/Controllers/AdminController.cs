using Microsoft.AspNetCore.Mvc;
using SkillHub.Data;
using SkillHub.Models;

namespace SkillHub.Controllers;

public class AdminController : BaseController
{
    public AdminController(SkillHubContext context) : base(context)
    {
    }

    public IActionResult Index()
    {
        UserAccount me = GetCurrentUser();
        if (me == null || me.Role != "Admin")
        {
            return RedirectToAction("Login", "Account");
        }
        return View();
    }

    [HttpPost]
    public IActionResult DeleteUser(int id)
    {
        UserAccount me = GetCurrentUser();
        if (me == null || me.Role != "Admin")
        {
            return RedirectToAction("Login", "Account");
        }

        var userToDelete = _context.UserAccounts.Find(id);
        if (userToDelete != null && userToDelete.Role != "Admin")
        {
            DataStore.RemoveUser(id);

            // 1. Remove all requests where this user is either the Provider or the Requester
            var userRequests = _context.ServiceRequests
                .Where(r => r.ProviderId == id || r.RequesterId == id)
                .ToList();
            _context.ServiceRequests.RemoveRange(userRequests);

            // 2. Remove all listings owned by this user (and any requests tied to those listings)
            var userListings = _context.Listings.Where(l => l.OwnerId == id).ToList();
            var listingIds = userListings.Select(l => l.Id).ToList();
            var listingRequests = _context.ServiceRequests
                .Where(r => listingIds.Contains(r.ListingId))
                .ToList();
            _context.ServiceRequests.RemoveRange(listingRequests);
            _context.Listings.RemoveRange(userListings);

            // 3. Finally, remove the user account from SQLite
            _context.UserAccounts.Remove(userToDelete);
            _context.SaveChanges();

            TempData["Message"] = "User removed, along with their listings and requests.";
        }
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult DeleteListing(int id)
    {
        UserAccount me = GetCurrentUser();
        if (me == null || me.Role != "Admin")
        {
            return RedirectToAction("Login", "Account");
        }

        DataStore.RemoveListing(id);

        // Remove from SQLite database
        var listing = _context.Listings.Find(id);
        if (listing != null)
        {
            var relatedRequests = _context.ServiceRequests.Where(r => r.ListingId == id).ToList();
            _context.ServiceRequests.RemoveRange(relatedRequests);

            _context.Listings.Remove(listing);
            _context.SaveChanges();
            TempData["Message"] = "Listing removed.";
        }

        return RedirectToAction("Index");
    }
}
