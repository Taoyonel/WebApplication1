using Microsoft.AspNetCore.Mvc;
using SkillHub.Data;
using SkillHub.Models;

namespace SkillHub.Controllers;

public class ListingsController : BaseController
{
    public ListingsController(SkillHubContext context) : base(context)
    {
    }

    // READ: browse, search, and filter
    public IActionResult Index(string search, string category, string type)
    {
        var query = _context.Listings.Where(l => l.IsActive);

        if (!string.IsNullOrWhiteSpace(category))
        {
            query = query.Where(l => l.Category == category);
        }
        if (!string.IsNullOrWhiteSpace(type))
        {
            query = query.Where(l => l.Type == type);
        }

        List<Listing> results = query.ToList();

        if (!string.IsNullOrWhiteSpace(search))
        {
            string words = search.ToLower();
            results = results.Where(listing =>
            {
                UserAccount owner = _context.UserAccounts.Find(listing.OwnerId);
                return listing.Title.ToLower().Contains(words)
                    || listing.Description.ToLower().Contains(words)
                    || listing.Category.ToLower().Contains(words)
                    || (owner != null && owner.FullName.ToLower().Contains(words));
            }).ToList();
        }

        ViewBag.Search = search;
        ViewBag.Category = category;
        return View(results);
    }

    public IActionResult Details(int id)
    {
        Listing listing = _context.Listings.Find(id);
        if (listing == null)
        {
            return RedirectToAction("Index");
        }
        return View(listing);
    }

    // READ: my own listings
    public IActionResult Mine()
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }
        if (me.Role != "Professional")
        {
            return RedirectToAction("Index", "Home");
        }

        List<Listing> mine = _context.Listings
            .Where(l => l.OwnerId == me.Id)
            .ToList();

        return View(mine);
    }

    // CREATE
    [HttpGet]
    public IActionResult Create()
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }
        if (me.Role != "Professional")
        {
            TempData["Message"] = "Only professional accounts can post listings.";
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    [HttpPost]
    public IActionResult Create(string title, string description, string category, string type, decimal rate)
    {
        UserAccount me = GetCurrentUser();
        if (me == null || me.Role != "Professional")
        {
            return RedirectToAction("Index", "Home");
        }
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description) || rate < 1 || rate > 9999)
        {
            TempData["Message"] = "Please fill in the title, description, and a rate between 1 and 9999.";
            return View();
        }

        Listing newListing = new Listing
        {
            OwnerId = me.Id,
            Title = title.Trim(),
            Description = description.Trim(),
            Category = category,
            Type = type,
            HourlyRate = rate,
            Rating = 0,
            IsActive = true
        };

        _context.Listings.Add(newListing);
        _context.SaveChanges();

        TempData["Message"] = "Listing published.";
        return RedirectToAction("Mine");
    }

    // UPDATE
    [HttpGet]
    public IActionResult Edit(int id)
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }
        Listing listing = _context.Listings.Find(id);
        if (listing == null || listing.OwnerId != me.Id)
        {
            return RedirectToAction("Mine");
        }
        return View(listing);
    }

    [HttpPost]
    public IActionResult Edit(int id, string title, string description, string category, string type, decimal rate)
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }
        Listing listing = _context.Listings.Find(id);
        if (listing == null || listing.OwnerId != me.Id)
        {
            return RedirectToAction("Mine");
        }
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(description) || rate < 1 || rate > 9999)
        {
            TempData["Message"] = "Please fill in the title, description, and a rate between 1 and 9999.";
            return Redirect("/Listings/Edit/" + id);
        }

        listing.Title = title.Trim();
        listing.Description = description.Trim();
        listing.Category = category;
        listing.Type = type;
        listing.HourlyRate = rate;

        _context.Listings.Update(listing);
        _context.SaveChanges();

        TempData["Message"] = "Listing updated.";
        return RedirectToAction("Mine");
    }

    // ACTIVATE / DEACTIVATE
    [HttpPost]
    public IActionResult Toggle(int id)
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }
        Listing listing = _context.Listings.Find(id);
        if (listing != null && listing.OwnerId == me.Id)
        {
            listing.IsActive = !listing.IsActive;
            _context.Listings.Update(listing);
            _context.SaveChanges();
        }
        return RedirectToAction("Mine");
    }

    // DELETE
    [HttpPost]
    public IActionResult Delete(int id)
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }
        Listing listing = _context.Listings.Find(id);
        if (listing != null && listing.OwnerId == me.Id)
        {
            // Remove any ServiceRequests tied to this listing first (prevents foreign key errors)
            var relatedRequests = _context.ServiceRequests.Where(r => r.ListingId == id).ToList();
            _context.ServiceRequests.RemoveRange(relatedRequests);

            _context.Listings.Remove(listing);
            _context.SaveChanges();

            TempData["Message"] = "Listing deleted.";
        }
        return RedirectToAction("Mine");
    }

    [HttpPost]
    public IActionResult Rate(int id, int stars)
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }
        if (me.Role != "Regular")
        {
            TempData["Message"] = "Only regular users can rate listings.";
            return RedirectToAction("Details", new { id = id });
        }
        if (stars < 1 || stars > 5)
        {
            TempData["Message"] = "Please select a rating between 1 and 5 stars.";
            return RedirectToAction("Details", new { id = id });
        }

        Listing listing = _context.Listings.Find(id);
        if (listing == null)
        {
            return RedirectToAction("Index");
        }

        // Verify this user has a Completed request for this listing
        var completedRequest = _context.ServiceRequests
            .FirstOrDefault(r => r.ListingId == id && r.RequesterId == me.Id && r.Status == "Completed");

        if (completedRequest == null)
        {
            TempData["Message"] = "You can only rate a service or tutor after your request is completed.";
            return RedirectToAction("Details", new { id = id });
        }

        
        completedRequest.Rating = stars;
        _context.ServiceRequests.Update(completedRequest);
        _context.SaveChanges();

        
        var ratedRequests = _context.ServiceRequests
            .Where(r => r.ListingId == id && r.Rating > 0)
            .ToList();

        listing.Rating = Math.Round(ratedRequests.Average(r => r.Rating), 1);
        _context.Listings.Update(listing);
        _context.SaveChanges();

        TempData["Message"] = "Thank you for rating this listing!";
        return RedirectToAction("Details", new { id = id });
    }

}
