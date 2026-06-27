using BulgariaLandmarks.Core.Models;
using BulgariaLandmarks.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace BulgariaLandmarks.Web.Controllers;

public class LandmarksController(BulgariaLandmarksDbContext db) : Controller
{
    public async Task<IActionResult> Index()
    {
        var landmarks = await db.Landmarks
            .Include(x => x.Category)
            .Include(x => x.Region)
            .OrderBy(x => x.Name)
            .ToListAsync();

        return View(landmarks);
    }

    public async Task<IActionResult> Details(int id)
    {
        var landmark = await db.Landmarks
            .Include(x => x.Category)
            .Include(x => x.Region)
            .FirstOrDefaultAsync(x => x.Id == id);

        return landmark is null ? NotFound() : View(landmark);
    }

    public async Task<IActionResult> Create()
    {
        await LoadSelectLists();
        return View(new Landmark { Rating = 4.5, VisitDurationHours = 2, IsChildFriendly = true });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Landmark landmark)
    {
        if (!ModelState.IsValid)
        {
            await LoadSelectLists();
            return View(landmark);
        }

        db.Landmarks.Add(landmark);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var landmark = await db.Landmarks.FindAsync(id);
        if (landmark is null) return NotFound();

        await LoadSelectLists();
        return View(landmark);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Landmark landmark)
    {
        if (id != landmark.Id) return NotFound();
        if (!ModelState.IsValid)
        {
            await LoadSelectLists();
            return View(landmark);
        }

        db.Landmarks.Update(landmark);
        await db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var landmark = await db.Landmarks
            .Include(x => x.Category)
            .Include(x => x.Region)
            .FirstOrDefaultAsync(x => x.Id == id);

        return landmark is null ? NotFound() : View(landmark);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var landmark = await db.Landmarks.FindAsync(id);
        if (landmark is not null)
        {
            db.Landmarks.Remove(landmark);
            await db.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    private async Task LoadSelectLists()
    {
        ViewBag.Categories = new SelectList(await db.Categories.OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
        ViewBag.Regions = new SelectList(await db.Regions.OrderBy(x => x.Name).ToListAsync(), "Id", "Name");
    }
}
