using Microsoft.AspNetCore.Mvc;
using SkillHub.Data;
using SkillHub.Models;

namespace SkillHub.Controllers;

public class AccountController : BaseController
{
    public AccountController(SkillHubContext context) : base(context)
    {
    }

    // ---------- REGISTER ----------
    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Register(string fullName, string email, string password, string confirmPassword, string accountType)
    {
        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            TempData["Message"] = "Please fill in all fields.";
            return View();
        }
        if (password != confirmPassword)
        {
            TempData["Message"] = "Passwords do not match.";
            return View();
        }

        string cleanEmail = email.Trim();
        if (_context.UserAccounts.Any(u => u.Email == cleanEmail))
        {
            TempData["Message"] = "That email is already registered.";
            return View();
        }

        string role = accountType == "Professional" ? "Professional" : "Regular";
        UserAccount newUser = new UserAccount
        {
            FullName = fullName.Trim(),
            Email = cleanEmail,
            Password = password,
            Role = role,
            Location = "",
            Bio = ""
        };

        // Persist to database
        _context.UserAccounts.Add(newUser);
        _context.SaveChanges();

        TempData["Message"] = "Account created! You can now log in.";
        return RedirectToAction("Login");
    }

    // ---------- LOGIN / LOGOUT ----------
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public IActionResult Login(string email, string password)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            TempData["Message"] = "Please enter your email and password.";
            return View();
        }

        UserAccount user = _context.UserAccounts.FirstOrDefault(u => u.Email == email.Trim());
        if (user == null || user.Password != password)
        {
            TempData["Message"] = "Wrong email or password.";
            return View();
        }

        HttpContext.Session.SetString("UserId", user.Id.ToString());

        if (user.Role == "Admin")
        {
            return RedirectToAction("Index", "Admin");
        }
        return RedirectToAction("Index", "Home");
    }

    [HttpPost]
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }

    // ---------- PROFILE ----------
    [HttpGet]
    public IActionResult Profile()
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login");
        }
        return View(me);
    }

    [HttpPost]
    public IActionResult Profile(string fullName, string location, string bio)
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login");
        }
        if (string.IsNullOrWhiteSpace(fullName))
        {
            TempData["Message"] = "Full name is required.";
            return RedirectToAction("Profile");
        }

        me.FullName = fullName.Trim();
        me.Location = location == null ? "" : location.Trim();
        me.Bio = bio == null ? "" : bio.Trim();

        // Persist profile changes to database
        _context.UserAccounts.Update(me);
        _context.SaveChanges();

        TempData["Message"] = "Profile updated.";
        return RedirectToAction("Profile");
    }

    [HttpPost]
    public IActionResult DeleteAccount()
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login");
        }
        if (me.Role == "Admin")
        {
            TempData["Message"] = "The admin account cannot be deleted.";
            return RedirectToAction("Profile");
        }

        DataStore.RemoveUser(me.Id);

        // 1. Remove all ServiceRequests where this user is either Provider or Requester
        var userRequests = _context.ServiceRequests
            .Where(r => r.ProviderId == me.Id || r.RequesterId == me.Id)
            .ToList();
        _context.ServiceRequests.RemoveRange(userRequests);

        // 2. Remove all Listings owned by this user (and any requests tied to those listings)
        var userListings = _context.Listings.Where(l => l.OwnerId == me.Id).ToList();
        var listingIds = userListings.Select(l => l.Id).ToList();
        var listingRequests = _context.ServiceRequests
            .Where(r => listingIds.Contains(r.ListingId))
            .ToList();
        _context.ServiceRequests.RemoveRange(listingRequests);
        _context.Listings.RemoveRange(userListings);

        // 3. Remove the user account from SQLite
        var userToDelete = _context.UserAccounts.Find(me.Id);
        if (userToDelete != null)
        {
            _context.UserAccounts.Remove(userToDelete);
        }
        _context.SaveChanges();

        HttpContext.Session.Clear();
        TempData["Message"] = "Your account was deleted.";
        return RedirectToAction("Index", "Home");
    }
}
