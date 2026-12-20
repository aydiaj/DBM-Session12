-- Read-only verification; choose your practice database.
SELECT DB_NAME() AS CurrentDatabase;
SELECT Id, Name FROM dbo.Categories WHERE Id = -120001 OR Name = N'SeedDemo - Archive';
SELECT
 (SELECT COUNT(*) FROM dbo.Items WHERE CatalogCode LIKE N'S12-%') AS Items,
 (SELECT COUNT(*) FROM dbo.Categories WHERE Name LIKE N'S12 - %') AS Categories,
 (SELECT COUNT(*) FROM dbo.Genres WHERE Name LIKE N'S12 - %') AS Genres,
 (SELECT COUNT(*) FROM dbo.ItemDetails d JOIN dbo.Items i ON i.Id=d.ItemId
     WHERE i.CatalogCode LIKE N'S12-%') AS Details,
 (SELECT COUNT(*) FROM dbo.ItemGenres ig JOIN dbo.Items i ON i.Id=ig.ItemId
     JOIN dbo.Genres g ON g.Id=ig.GenreId
     WHERE i.CatalogCode LIKE N'S12-%' AND g.Name LIKE N'S12 - %') AS Links;
SELECT i.CatalogCode, i.Name, c.Name AS CategoryName, d.ShelfLocation,
 (SELECT COUNT(*) FROM dbo.ItemGenres ig WHERE ig.ItemId=i.Id) AS GenreCount
FROM dbo.Items i LEFT JOIN dbo.Categories c ON i.CategoryId=c.Id
LEFT JOIN dbo.ItemDetails d ON d.ItemId=i.Id
WHERE i.CatalogCode LIKE N'S12-%' ORDER BY i.CatalogCode;
SELECT c.Name, COUNT(i.Id) AS ItemCount
FROM dbo.Categories c LEFT JOIN dbo.Items i ON c.Id=i.CategoryId AND i.CatalogCode LIKE N'S12-%'
WHERE c.Name LIKE N'S12 - %' GROUP BY c.Name ORDER BY c.Name;
SELECT g.Name, COUNT(i.Id) AS ItemCount
FROM dbo.Genres g LEFT JOIN dbo.ItemGenres ig ON g.Id=ig.GenreId
LEFT JOIN dbo.Items i ON i.Id=ig.ItemId AND i.CatalogCode LIKE N'S12-%'
WHERE g.Name LIKE N'S12 - %' GROUP BY g.Name ORDER BY g.Name;
