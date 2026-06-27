using BulgariaLandmarks.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace BulgariaLandmarks.Data;

public static class LandmarksSeed
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Природни", Description = "Планини, езера, пещери, водопади, скали и природни паркове.", Icon = "🌿", Color = "#2f855a", IsActive = true },
            new Category { Id = 2, Name = "Исторически", Description = "Места, свързани с историята, крепости, древни столици и паметници.", Icon = "🏰", Color = "#92400e", IsActive = true },
            new Category { Id = 3, Name = "Културни", Description = "Възрожденски градове, музеи, архитектурни резервати и традиции.", Icon = "🎭", Color = "#7c3aed", IsActive = true },
            new Category { Id = 4, Name = "Религиозни", Description = "Манастири, църкви, храмове и духовни центрове.", Icon = "⛪", Color = "#b45309", IsActive = true },
            new Category { Id = 5, Name = "Морски", Description = "Забележителности по Черноморието, носове, стари градове и музеи.", Icon = "🌊", Color = "#0369a1", IsActive = true }
        );

        modelBuilder.Entity<Region>().HasData(
            new Region { Id = 1, Name = "Софийска област", CenterCity = "София", Area = "Западна България", Description = "Регион с планини, храмове, музеи и важни национални символи.", IsActive = true },
            new Region { Id = 2, Name = "Пловдивска област", CenterCity = "Пловдив", Area = "Южна България", Description = "Съчетава антична история, възрожденска архитектура и родопски маршрути.", IsActive = true },
            new Region { Id = 3, Name = "Рилски регион", CenterCity = "Благоевград", Area = "Югозападна България", Description = "Известен с Рила, манастири, езера и планински преходи.", IsActive = true },
            new Region { Id = 4, Name = "Великотърновска област", CenterCity = "Велико Търново", Area = "Северна България", Description = "Старопрестолен район с крепости, архитектурни резервати и традиции.", IsActive = true },
            new Region { Id = 5, Name = "Видинска област", CenterCity = "Видин", Area = "Северозападна България", Description = "Регион с впечатляващи скали, пещери и дунавски крепости.", IsActive = true },
            new Region { Id = 6, Name = "Черноморие", CenterCity = "Бургас", Area = "Източна България", Description = "Морски градове, стари селища, носове и археологически забележителности.", IsActive = true }
        );

        modelBuilder.Entity<Landmark>().HasData(
            new Landmark
            {
                Id = 1, Name = "Рилски манастир", CategoryId = 4, RegionId = 3,
                ShortDescription = "Най-големият български манастир и символ на духовността.",
                Details = "Рилският манастир е един от най-значимите културни и религиозни паметници в България. Основан е през X век и е част от списъка на ЮНЕСКО. Мястото съчетава история, архитектура, стенописи и красива планинска природа.",
                Location = "Рила планина, близо до град Рила", WorkingHours = "08:00 - 18:00", EntranceFee = "Безплатен вход в двора", IsFreeEntry = true, IsChildFriendly = true,
                BestSeason = "Пролет, лято и есен", TransportInfo = "Най-удобно с автомобил или организиран автобусен тур от София.", Tips = "Посети музея, носи удобни обувки и отдели поне половин ден.", Latitude = 42.1333, Longitude = 23.3400, Rating = 4.9, VisitDurationHours = 4, ImageLabel = "Рила"
            },
            new Landmark
            {
                Id = 2, Name = "Седемте рилски езера", CategoryId = 1, RegionId = 3,
                ShortDescription = "Една от най-красивите природни забележителности в България.",
                Details = "Седемте рилски езера са ледникови езера, разположени високо в Рила. Те са популярни сред туристи, фотографи и любители на планината. Маршрутът предлага впечатляващи гледки и различни нива на трудност.",
                Location = "Рила планина, над Паничище", WorkingHours = "Свободен достъп", EntranceFee = "Безплатно, лифтът се заплаща", IsFreeEntry = true, IsChildFriendly = false,
                BestSeason = "Лято", TransportInfo = "С автомобил до Паничище, след това с лифт и пешеходен маршрут.", Tips = "Провери времето, носи вода и подходящи обувки.", Latitude = 42.2028, Longitude = 23.3206, Rating = 4.8, VisitDurationHours = 6, ImageLabel = "Езера"
            },
            new Landmark
            {
                Id = 3, Name = "Царевец", CategoryId = 2, RegionId = 4,
                ShortDescription = "Средновековна крепост и символ на старопрестолния град Велико Търново.",
                Details = "Крепостта Царевец е била център на Второто българско царство. Днес посетителите могат да разгледат крепостни стени, дворцов комплекс, църквата на патриаршията и панорамни гледки към града.",
                Location = "Велико Търново", WorkingHours = "09:00 - 18:00", EntranceFee = "Около 10 лв.", IsFreeEntry = false, IsChildFriendly = true,
                BestSeason = "Пролет и есен", TransportInfo = "Лесен достъп пеша от центъра на Велико Търново.", Tips = "Посети вечерното аудио-визуално шоу, ако има програма.", Latitude = 43.0839, Longitude = 25.6522, Rating = 4.7, VisitDurationHours = 3, ImageLabel = "Крепост"
            },
            new Landmark
            {
                Id = 4, Name = "Старият Пловдив", CategoryId = 3, RegionId = 2,
                ShortDescription = "Архитектурен резерват с възрожденски къщи, музеи и калдъръмени улици.",
                Details = "Старият Пловдив е едно от най-атмосферните места в България. Той съчетава антични останки, възрожденска архитектура, галерии и романтични гледки към града.",
                Location = "Пловдив, Трихълмието", WorkingHours = "Свободен достъп", EntranceFee = "Безплатно, музеите се заплащат", IsFreeEntry = true, IsChildFriendly = true,
                BestSeason = "Целогодишно", TransportInfo = "Пешеходен достъп от центъра на Пловдив.", Tips = "Носи удобни обувки за калдъръмените улици.", Latitude = 42.1500, Longitude = 24.7520, Rating = 4.8, VisitDurationHours = 4, ImageLabel = "Пловдив"
            },
            new Landmark
            {
                Id = 5, Name = "Белоградчишките скали", CategoryId = 1, RegionId = 5,
                ShortDescription = "Впечатляващи скални форми и крепост в Северозападна България.",
                Details = "Белоградчишките скали са природен феномен с причудливи форми и богата легендарна история. В района се намира и крепостта Калето, която използва естествената защита на скалите.",
                Location = "Белоградчик", WorkingHours = "09:00 - 18:00", EntranceFee = "Около 8 лв. за крепостта", IsFreeEntry = false, IsChildFriendly = true,
                BestSeason = "Пролет и есен", TransportInfo = "Най-удобно с автомобил; има автобуси до Белоградчик.", Tips = "Комбинирай с пещера Магура за еднодневна екскурзия.", Latitude = 43.6276, Longitude = 22.6836, Rating = 4.9, VisitDurationHours = 3, ImageLabel = "Скали"
            },
            new Landmark
            {
                Id = 6, Name = "Несебър", CategoryId = 5, RegionId = 6,
                ShortDescription = "Стар морски град с църкви, архитектура и обекти на ЮНЕСКО.",
                Details = "Старият Несебър е разположен на малък полуостров и е известен със своите средновековни църкви, дървени къщи и морска атмосфера. Той е част от световното културно наследство.",
                Location = "Южно Черноморие", WorkingHours = "Свободен достъп", EntranceFee = "Безплатно, музеите се заплащат", IsFreeEntry = true, IsChildFriendly = true,
                BestSeason = "Лято и ранна есен", TransportInfo = "С автомобил или автобус от Бургас, Варна и Слънчев бряг.", Tips = "Разходи се привечер, когато светлината е най-красива.", Latitude = 42.6601, Longitude = 27.7206, Rating = 4.7, VisitDurationHours = 5, ImageLabel = "Море"
            },
            new Landmark
            {
                Id = 7, Name = "Деветашка пещера", CategoryId = 1, RegionId = 4,
                ShortDescription = "Голяма карстова пещера с естествени отвори и впечатляваща светлина.",
                Details = "Деветашката пещера е сред най-разпознаваемите пещери в България. Огромната ѝ зала и естествените отвори в тавана създават уникална атмосфера. Мястото е дом и на защитени видове прилепи.",
                Location = "Край село Деветаки, Ловешко", WorkingHours = "09:00 - 18:00", EntranceFee = "Около 3 лв.", IsFreeEntry = false, IsChildFriendly = true,
                BestSeason = "Пролет и есен", TransportInfo = "Най-удобно с автомобил от Ловеч.", Tips = "Пази тишина заради прилепите и следвай обозначенията.", Latitude = 43.2343, Longitude = 24.8860, Rating = 4.6, VisitDurationHours = 2, ImageLabel = "Пещера"
            },
            new Landmark
            {
                Id = 8, Name = "Александър Невски", CategoryId = 4, RegionId = 1,
                ShortDescription = "Един от най-големите православни храмове на Балканите.",
                Details = "Храм-паметникът „Св. Александър Невски“ е емблема на София и България. Построен е в памет на загиналите за Освобождението и впечатлява с архитектура, куполи и богата вътрешна украса.",
                Location = "София, площад Александър Невски", WorkingHours = "07:00 - 19:00", EntranceFee = "Безплатно", IsFreeEntry = true, IsChildFriendly = true,
                BestSeason = "Целогодишно", TransportInfo = "Метро, градски транспорт или пеша от центъра.", Tips = "Комбинирай с посещение на Народното събрание и Софийския университет.", Latitude = 42.6958, Longitude = 23.3329, Rating = 4.8, VisitDurationHours = 1, ImageLabel = "София"
            }
        );

        modelBuilder.Entity<RoutePlan>().HasData(
            new RoutePlan { Id = 1, Title = "Рилски маршрут", RegionName = "Рилски регион", Duration = "1-2 дни", Description = "Маршрут за природа и духовност в Рила.", Stops = "Рилски манастир; Стобски пирамиди; Седемте рилски езера", SuitableFor = "Любители на планина и култура", EstimatedBudget = "80-160 лв." },
            new RoutePlan { Id = 2, Title = "Един ден около Пловдив", RegionName = "Пловдивска област", Duration = "1 ден", Description = "Кратка градска и историческа разходка.", Stops = "Старият Пловдив; Античен театър; Небет тепе; Асенова крепост", SuitableFor = "Семейства и ученици", EstimatedBudget = "30-80 лв." },
            new RoutePlan { Id = 3, Title = "Северозападна България", RegionName = "Видинска област", Duration = "2 дни", Description = "Скали, пещери и дунавска история.", Stops = "Белоградчишки скали; пещера Магура; крепост Баба Вида", SuitableFor = "Фотографи и приключенци", EstimatedBudget = "90-180 лв." },
            new RoutePlan { Id = 4, Title = "Морски старини", RegionName = "Черноморие", Duration = "1-2 дни", Description = "Морски градове с история и архитектура.", Stops = "Несебър; Созопол; нос Калиакра; Балчик", SuitableFor = "Летни пътувания", EstimatedBudget = "100-220 лв." }
        );

        modelBuilder.Entity<FavoritePlace>().HasData(
            new FavoritePlace { Id = 1, PlanNumber = "BG-0001", LandmarkId = 1, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedVisitDate = new DateTime(2026, 7, 10), Status = "Планирано", Notes = "Да се комбинира със Стобските пирамиди.", CreatedOn = new DateTime(2026, 6, 20) },
            new FavoritePlace { Id = 2, PlanNumber = "BG-0002", LandmarkId = 4, VisitorName = "Богомил Иринчев", Email = "bogomil@example.com", PlannedVisitDate = new DateTime(2026, 8, 5), Status = "Любимо", Notes = "Подходящо за снимки и разходка.", CreatedOn = new DateTime(2026, 6, 21) }
        );
    }
}
