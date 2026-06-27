using BulgariaLandmarks.Core.Models;
using BulgariaLandmarks.Data;
using BulgariaLandmarks.Data.Repositories;
using Microsoft.EntityFrameworkCore;

namespace BulgariaLandmarks.Tests;

public class FavoriteRepositoryTests
{
    private BulgariaLandmarksDbContext context = null!;
    private IRepository<FavoritePlace> repository = null!;

    [SetUp]
    public void Setup()
    {
        var options = new DbContextOptionsBuilder<BulgariaLandmarksDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        context = new BulgariaLandmarksDbContext(options);
        repository = new EfRepository<FavoritePlace>(context);
    }

    private static FavoritePlace NewFavorite() => new()
    {
        PlanNumber = "BG-TEST-001",
        LandmarkId = 1,
        VisitorName = "Богомил Иринчев",
        Email = "bogomil@example.com",
        PlannedVisitDate = new DateTime(2026, 7, 10),
        Status = "Планирано",
        Notes = "Тестово любимо място",
        CreatedOn = DateTime.Now
    };

    [Test]
    public async Task Create_AddsFavorite()
    {
        var item = await repository.AddAsync(NewFavorite());
        Assert.That(item.Id, Is.GreaterThan(0));
        Assert.That(await context.FavoritePlaces.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task ReadById_ReturnsFavorite()
    {
        var item = await repository.AddAsync(NewFavorite());
        var found = await repository.GetByIdAsync(item.Id);
        Assert.That(found?.PlanNumber, Is.EqualTo("BG-TEST-001"));
    }

    [Test]
    public async Task ReadAll_ReturnsAllFavorites()
    {
        await repository.AddAsync(NewFavorite());
        var second = NewFavorite();
        second.PlanNumber = "BG-TEST-002";
        await repository.AddAsync(second);

        Assert.That((await repository.GetAllAsync()).Count, Is.EqualTo(2));
    }

    [Test]
    public async Task Update_ChangesStatus()
    {
        var item = await repository.AddAsync(NewFavorite());
        item.Status = "Посетено";
        await repository.UpdateAsync(item);

        Assert.That((await repository.GetByIdAsync(item.Id))?.Status, Is.EqualTo("Посетено"));
    }

    [Test]
    public async Task Delete_RemovesFavorite()
    {
        var item = await repository.AddAsync(NewFavorite());
        await repository.DeleteAsync(item.Id);
        Assert.That(await repository.GetByIdAsync(item.Id), Is.Null);
    }

    [TearDown]
    public void Cleanup() => context.Dispose();
}
