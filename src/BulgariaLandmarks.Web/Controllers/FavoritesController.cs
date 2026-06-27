using BulgariaLandmarks.Core.Models;
using BulgariaLandmarks.Data;
using BulgariaLandmarks.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BulgariaLandmarks.Web.Controllers;

public class FavoritesController(BulgariaLandmarksDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var favorites = await db.FavoritePlaces
            .Include(x => x.Landmark)
            .ThenInclude(x => x.Region)
            .OrderBy(x => x.PlannedVisitDate)
            .ToListAsync();

        return View(favorites);
    }

    public async Task<IActionResult> Details(int id)
    {
        var favorite = await db.FavoritePlaces
            .Include(x => x.Landmark)
            .ThenInclude(x => x.Category)
            .Include(x => x.Landmark)
            .ThenInclude(x => x.Region)
            .FirstOrDefaultAsync(x => x.Id == id);

        return favorite is null ? NotFound() : View(favorite);
    }

    public async Task<IActionResult> Add(int landmarkId)
    {
        var landmark = await db.Landmarks.Include(x => x.Category).Include(x => x.Region).FirstOrDefaultAsync(x => x.Id == landmarkId);
        if (landmark is null) return NotFound();

        return View("Book", new FavoriteRequestViewModel { LandmarkId = landmark.Id, Landmark = landmark });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add(FavoriteRequestViewModel request)
    {
        var landmark = await db.Landmarks.Include(x => x.Category).Include(x => x.Region).FirstOrDefaultAsync(x => x.Id == request.LandmarkId);
        if (landmark is null) return NotFound();

        if (!ModelState.IsValid)
        {
            request.Landmark = landmark;
            return View("Book", request);
        }

        var favorite = new FavoritePlace
        {
            PlanNumber = $"BG-{DateTime.Now:HHmmss}",
            LandmarkId = request.LandmarkId,
            VisitorName = request.VisitorName,
            Email = request.Email,
            PlannedVisitDate = request.PlannedVisitDate,
            Notes = request.Notes,
            Status = "Планирано",
            CreatedOn = DateTime.Now
        };

        db.FavoritePlaces.Add(favorite);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Confirmation), new { id = favorite.Id });
    }

    public async Task<IActionResult> Confirmation(int id)
    {
        var favorite = await db.FavoritePlaces
            .Include(x => x.Landmark)
            .ThenInclude(x => x.Region)
            .FirstOrDefaultAsync(x => x.Id == id);

        return favorite is null ? NotFound() : View(favorite);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelectLists();
        return View(new FavoritePlace { PlannedVisitDate = DateTime.Today.AddDays(7), Status = "Планирано" });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FavoritePlace favoritePlace)
    {
        if (string.IsNullOrWhiteSpace(favoritePlace.PlanNumber)) favoritePlace.PlanNumber = $"BG-{DateTime.Now:HHmmss}";
        if (!ModelState.IsValid)
        {
            await LoadSelectLists();
            return View(favoritePlace);
        }

        db.FavoritePlaces.Add(favoritePlace);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var favorite = await db.FavoritePlaces.Include(x => x.Landmark).FirstOrDefaultAsync(x => x.Id == id);
        return favorite is null ? NotFound() : View(favorite);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var favorite = await db.FavoritePlaces.FindAsync(id);
        if (favorite is not null)
        {
            db.FavoritePlaces.Remove(favorite);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelectLists()
    {
        ViewBag.Landmarks = new SelectList(await db.Landmarks.OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
    }
}
