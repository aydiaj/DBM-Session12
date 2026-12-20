using EF10_InventoryModels;
using Microsoft.EntityFrameworkCore;

namespace EF10_InventoryDBLibrary;

// Prepared practice data. Match stable business keys; SQL Server generates IDs.
public static class Session12SeedData
{
    private sealed record Title(string Code, string Name, string? Category,
        int Quantity, bool IsOnSale, decimal? PurchasePrice, decimal? CurrentValue,
        string? Shelf, string? Note, string[] Genres);

    private static readonly string[] CategoryNames = ["S12 - Films", "S12 - Books", "S12 - Games", "S12 - Music", "S12 - Unused category"];
    private static readonly string[] GenreNames = ["S12 - Science Fiction", "S12 - Adventure", "S12 - Drama", "S12 - Mystery", "S12 - Family", "S12 - Puzzle", "S12 - Music", "S12 - Unused genre"];
    private static readonly Title[] Titles =
    [
        new("S12-F01", "S12 - Solaris", "S12 - Films", 4, true, 8m, 12m, "F-A1", "Classic science fiction", ["S12 - Science Fiction", "S12 - Drama"]),
        new("S12-F02", "S12 - The Iron Giant", "S12 - Films", 2, false, 9m, 15m, "F-A2", "Family edition", ["S12 - Science Fiction", "S12 - Family", "S12 - Adventure"]),
        new("S12-F03", "S12 - Ocean’s Eleven", "S12 - Films", 5, true, 6m, 10m, "F-B1", "DVD", ["S12 - Mystery"]),
        new("S12-F04", "S12 - The Secret Garden", "S12 - Films", 1, false, 5m, 9m, null, null, ["S12 - Family", "S12 - Drama"]),
        new("S12-F05", "S12 - Arrival", "S12 - Films", 3, true, 11m, 18m, "F-A3", "Three genre links", ["S12 - Science Fiction", "S12 - Drama", "S12 - Mystery"]),
        new("S12-F06", "S12 - Moon", "S12 - Films", 0, false, 7m, 12m, null, null, []),
        new("S12-B01", "S12 - Dune", "S12 - Books", 7, true, 10m, 16m, "B-A1", "Paperback", ["S12 - Science Fiction", "S12 - Adventure"]),
        new("S12-B02", "S12 - The Hobbit", "S12 - Books", 3, false, 9m, 14m, "B-A2", "Illustrated edition", ["S12 - Adventure", "S12 - Family"]),
        new("S12-B03", "S12 - The Martian", "S12 - Books", 2, true, 8m, 13m, "B-A3", "Paperback", ["S12 - Science Fiction", "S12 - Adventure"]),
        new("S12-B04", "S12 - The Diary of a Young Girl", "S12 - Books", 1, false, 6m, 12m, null, null, ["S12 - Drama"]),
        new("S12-G01", "S12 - Portal 2", "S12 - Games", 5, true, 10m, 20m, "G-A1", "PC edition", ["S12 - Puzzle", "S12 - Science Fiction"]),
        new("S12-G02", "S12 - Journey", "S12 - Games", 2, false, 12m, 18m, "G-A2", "Console edition", ["S12 - Adventure", "S12 - Puzzle"]),
        new("S12-G03", "S12 - Stardew Valley", "S12 - Games", 6, false, 8m, 15m, null, null, ["S12 - Family"]),
        new("S12-M01", "S12 - Kind of Blue", "S12 - Music", 3, false, 7m, 13m, "M-A1", "Audio CD", ["S12 - Music"]),
        new("S12-M02", "S12 - Film Scores Collection", "S12 - Music", 0, true, 5m, 8m, null, null, ["S12 - Music", "S12 - Drama"]),
        new("S12-U01", "S12 - Mystery Donation", null, 1, false, null, null, null, null, []),
    ];

    // Seeding can run after a downgrade. Skip if the full schema is absent.
    private const string SchemaCheck = """
        SELECT CASE WHEN OBJECT_ID(N'dbo.Items', N'U') IS NOT NULL
          AND OBJECT_ID(N'dbo.Categories', N'U') IS NOT NULL
          AND OBJECT_ID(N'dbo.ItemDetails', N'U') IS NOT NULL
          AND OBJECT_ID(N'dbo.Genres', N'U') IS NOT NULL
          AND OBJECT_ID(N'dbo.ItemGenres', N'U') IS NOT NULL
        THEN 1 ELSE 0 END AS [Value]
        """;

    private static IQueryable<Item> ExistingItems(InventoryDbContext db)
    {
        var codes = Titles.Select(t => t.Code).ToArray();
        var names = Titles.Select(t => t.Name).ToArray();
        return db.Items.Where(i => codes.Contains(i.CatalogCode) || names.Contains(i.Name))
            .Include(i => i.Detail)
            .Include(i => i.ItemGenres).ThenInclude(link => link.Genre);
    }

    // PMC tooling calls the synchronous hook.
    public static void Seed(InventoryDbContext db)
    {
        if (db.Database.SqlQueryRaw<int>(SchemaCheck).Single() != 1) return;
        var categories = db.Categories.Where(c => CategoryNames.Contains(c.Name)).ToList();
        var genres = db.Genres.Where(g => GenreNames.Contains(g.Name)).ToList();
        var items = ExistingItems(db).ToList();
        AddMissing(db, categories, genres, items);
        db.SaveChanges();
    }

    public static async Task SeedAsync(InventoryDbContext db, CancellationToken ct)
    {
        if (await db.Database.SqlQueryRaw<int>(SchemaCheck).SingleAsync(ct) != 1) return;
        var categories = await db.Categories.Where(c => CategoryNames.Contains(c.Name)).ToListAsync(ct);
        var genres = await db.Genres.Where(g => GenreNames.Contains(g.Name)).ToListAsync(ct);
        var items = await ExistingItems(db).ToListAsync(ct);
        AddMissing(db, categories, genres, items);
        await db.SaveChangesAsync(ct);
    }

    private static void AddMissing(InventoryDbContext db,
        List<Category> categories, List<Genre> genres, List<Item> items)
    {
        var comparer = StringComparer.OrdinalIgnoreCase;
        var byCategory = categories.ToDictionary(c => c.Name, comparer);
        var byGenre = genres.ToDictionary(g => g.Name, comparer);
        var byCode = items.ToDictionary(i => i.CatalogCode, comparer);
        var byName = items.ToDictionary(i => i.Name, comparer);

        // Refuse a code/name collision; never overwrite an existing title.
        foreach (var t in Titles)
        {
            if ((byCode.TryGetValue(t.Code, out var a) && !comparer.Equals(a.Name, t.Name)) ||
                (byName.TryGetValue(t.Name, out var b) && !comparer.Equals(b.CatalogCode, t.Code)))
                throw new InvalidOperationException($"Seed code/name collision: {t.Code}");
        }

        foreach (var name in CategoryNames)
            if (!byCategory.ContainsKey(name))
            {
                var category = new Category { Name = name };
                db.Categories.Add(category);
                byCategory.Add(name, category);
            }

        foreach (var name in GenreNames)
            if (!byGenre.ContainsKey(name))
            {
                var genre = new Genre { Name = name };
                db.Genres.Add(genre);
                byGenre.Add(name, genre);
            }

        foreach (var t in Titles)
        {
            if (!byCode.TryGetValue(t.Code, out var item))
            {
                item = new Item
                {
                    CatalogCode = t.Code, Name = t.Name,
                    Category = t.Category is null ? null : byCategory[t.Category],
                    Quantity = t.Quantity, IsOnSale = t.IsOnSale,
                    PurchasedDate = t.PurchasePrice is null ? null : new DateTime(2026, 11, 15),
                    PurchasePrice = t.PurchasePrice, CurrentValue = t.CurrentValue,
                    Description = "Session 12 practice"
                };
                db.Items.Add(item);
                byCode.Add(t.Code, item);
            }

            if (t.Shelf is not null && item.Detail is null)
                db.ItemDetails.Add(new ItemDetail { Item = item, ShelfLocation = t.Shelf, Note = t.Note });

            for (int n = 0; n < t.Genres.Length; n++)
            {
                string name = t.Genres[n];
                if (!item.ItemGenres.Any(link => comparer.Equals(link.Genre.Name, name)))
                    db.ItemGenres.Add(new ItemGenre
                    {
                        Item = item, Genre = byGenre[name],
                        AssignedAtUtc = new DateTime(2026, 12, n + 1, 10, 0, 0, DateTimeKind.Utc)
                    });
            }
        }
        // SaveChanges above persists the graph; generated keys flow to dependents.
        // Existing scalar values and unrelated records are not overwritten.
    }
}
