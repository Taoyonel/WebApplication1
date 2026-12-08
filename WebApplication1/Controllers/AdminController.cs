using Microsoft.AspNetCore.Mvc;
using SkillHub.Data;
using SkillHub.Models;

namespace SkillHub.Controllers;

public class AdminController : BaseController
{
    private readonly SkillHubContext _context;

    public AdminController(SkillHubContext context)
    {
        _context = context;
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

        UserAccount user = DataStore.FindUserById(id);
        if (user != null && user.Role != "Admin")
        {
            // Remove from in-memory data store
            DataStore.RemoveUser(id);

            // Remove from database
            // First, remove all ServiceRequests where this user is the ProviderId
            var requestsAsProvider = _context.ServiceRequests.Where(r => r.ProviderId == id).ToList();
            foreach (var request in requestsAsProvider)
            {
                _context.ServiceRequests.Remove(request);
            }
            _context.SaveChanges();

            // Now remove the user from the database
            var userToDelete = _context.UserAccounts.Find(id);
            if (userToDelete != null)
            {
                _context.UserAccounts.Remove(userToDelete);
                _context.SaveChanges();
            }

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
        TempData["Message"] = "Listing removed.";
        return RedirectToAction("Index");
    }
}