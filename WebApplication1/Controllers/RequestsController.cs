using Microsoft.AspNetCore.Mvc;
using SkillHub.Data;
using SkillHub.Models;

namespace SkillHub.Controllers;

public class RequestsController : BaseController
{
    public RequestsController(SkillHubContext context) : base(context)
    {
    }

    [HttpGet]
    public IActionResult Create(int listingId)
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }
        Listing listing = _context.Listings.Find(listingId);
        if (listing == null || listing.IsActive == false)
        {
            return RedirectToAction("Index", "Listings");
        }
        if (listing.OwnerId == me.Id || me.Role == "Admin")
        {
            TempData["Message"] = "You cannot request this listing.";
            return RedirectToAction("Index", "Listings");
        }
        return View(listing);
    }

    [HttpPost]
    public IActionResult Create(int listingId, string message)
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }
        Listing listing = _context.Listings.Find(listingId);
        if (listing == null || listing.IsActive == false || listing.OwnerId == me.Id || me.Role == "Admin")
        {
            return RedirectToAction("Index", "Listings");
        }
        if (string.IsNullOrWhiteSpace(message))
        {
            TempData["Message"] = "Please write a short message.";
            return Redirect("/Requests/Create?listingId=" + listingId);
        }

        // Check SQLite for an existing Pending request from this user
        bool hasPending = _context.ServiceRequests.Any(r =>
            r.ListingId == listingId &&
            r.RequesterId == me.Id &&
            r.Status == "Pending");

        if (hasPending)
        {
            TempData["Message"] = "You already have a pending request for this listing.";
            return RedirectToAction("Sent");
        }

        ServiceRequest newRequest = new ServiceRequest
        {
            ListingId = listingId,
            RequesterId = me.Id,
            ProviderId = listing.OwnerId,
            Message = message.Trim(),
            Status = "Pending",
            DateSent = DateTime.Now,
            Rating = 0
        };

        _context.ServiceRequests.Add(newRequest);
        _context.SaveChanges();

        TempData["Message"] = "Request sent!";
        return RedirectToAction("Sent");
    }

    // requests I sent
    public IActionResult Sent()
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }

        List<ServiceRequest> list = _context.ServiceRequests
            .Where(r => r.RequesterId == me.Id)
            .OrderByDescending(r => r.DateSent)
            .ToList();

        return View(list);
    }

    // requests sent to my listings
    public IActionResult Received()
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Get all listing IDs owned by this user
        var myListingIds = _context.Listings
            .Where(l => l.OwnerId == me.Id)
            .Select(l => l.Id)
            .ToList();

        List<ServiceRequest> list = _context.ServiceRequests
            .Where(r => myListingIds.Contains(r.ListingId))
            .OrderByDescending(r => r.DateSent)
            .ToList();

        return View(list);
    }

    [HttpPost]
    public IActionResult ChangeStatus(int id, string newStatus)
    {
        UserAccount me = GetCurrentUser();
        if (me == null)
        {
            return RedirectToAction("Login", "Account");
        }

        ServiceRequest request = _context.ServiceRequests.Find(id);
        if (request == null)
        {
            return RedirectToAction("Sent");
        }

        Listing listing = _context.Listings.Find(request.ListingId);
        if (listing == null)
        {
            return RedirectToAction("Sent");
        }

        bool isOwner = listing.OwnerId == me.Id;
        bool isRequester = request.RequesterId == me.Id;

        if (isOwner && request.Status == "Pending" && (newStatus == "Accepted" || newStatus == "Declined"))
        {
            request.Status = newStatus;
        }
        else if (isOwner && request.Status == "Accepted" && newStatus == "Completed")
        {
            request.Status = newStatus;
        }
        else if (isRequester && request.Status == "Pending" && newStatus == "Cancelled")
        {
            request.Status = newStatus;
        }
        else
        {
            TempData["Message"] = "That change is not allowed.";
            return isOwner ? RedirectToAction("Received") : RedirectToAction("Sent");
        }

        _context.ServiceRequests.Update(request);
        _context.SaveChanges();

        if (isOwner)
        {
            return RedirectToAction("Received");
        }
        return RedirectToAction("Sent");
    }
}
