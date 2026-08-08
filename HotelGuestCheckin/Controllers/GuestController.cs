using Microsoft.AspNetCore.Mvc;
using HotelGuestCheckin.Models.Entities;
using HotelGuestCheckin.Models.Repositories;

public class GuestController : Controller
{
    public IActionResult Index(string search)
    {
        var guests = GuestRepository.Guests;

        if (!string.IsNullOrEmpty(search))
        {
            guests = guests.Where(g =>
                g.GuestNumber.Contains(search) ||
                g.FirstName.Contains(search) ||
                g.LastName.Contains(search) ||
                g.RoomNumber.ToString().Contains(search)
            ).ToList();
        }

        return View(guests);
    }

    public IActionResult Create() => View("~/Views/CRUD/Create.cshtml");

    [HttpPost]
    public IActionResult Create(Guest guest)
    {
        if (ModelState.IsValid)
        {
            GuestRepository.Guests.Add(guest);
            return RedirectToAction("Index");
        }
        return View(guest);
    }

    public IActionResult Details(string id)
    {
        var guest = GuestRepository.Guests.FirstOrDefault(g => g.Id == id);
        return View("~/Views/Hotel/Details.cshtml", guest);
    }

    public IActionResult Edit(string id)
    {
        var guest = GuestRepository.Guests.FirstOrDefault(g => g.Id == id);
        return View("~/Views/CRUD/Edit.cshtml", guest);
    }

    [HttpPost]
    public IActionResult Edit(Guest guest)
    {
        var existing = GuestRepository.Guests.FirstOrDefault(g => g.Id == guest.Id);
        if (existing != null)
        {
            existing.FirstName = guest.FirstName;
            existing.LastName = guest.LastName;
            existing.RoomNumber = guest.RoomNumber;
            existing.NumberOfGuests = guest.NumberOfGuests;
            existing.Notes = guest.Notes;
        }
        return RedirectToAction("Index");
    }

    public IActionResult CheckOut(string id)
    {
        var guest = GuestRepository.Guests.FirstOrDefault(g => g.Id == id);
        if (guest == null)
        {
            return NotFound();
        }

       
        return View("~/Views/Hotel/CheckOut.cshtml", guest); 
    }

    [HttpPost]
    public IActionResult CheckOut(Guest guest)
    {
        var existing = GuestRepository.Guests.FirstOrDefault(g => g.Id == guest.Id);
        if (existing != null)
        {
            existing.Status = "Checked Out";
            existing.ActualCheckOutDateTime = DateTime.Now;
        }

        return RedirectToAction("Index");
    }

}
