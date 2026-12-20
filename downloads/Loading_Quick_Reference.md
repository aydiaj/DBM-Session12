# Loading related data

| Method | When | Syntax |
|---|---|---|
| Eager | Parent query executes | Include, ThenInclude |
| Explicit | Explicit later request | Entry(entity).Reference(...).LoadAsync() or Collection(...).LoadAsync() |
| Lazy | Access of unloaded navigation (when configured) | item.Category |
| Projection | Query selected fields/counts | Select |

Reference is a single object; collection is zero-to-many. Item.Category and Item.Detail are references; Category.Items, Item.ItemGenres, Genre.ItemGenres, Item.Genres and Genre.Items are collections. UsingEntity reuses the join, which holds AssignedAtUtc.
Use fresh contexts to compare strategies. Relationship fixup connects tracked objects without fetching new data; use same context only for deliberate fixup demo. Keep lazy proxies off in the required lab.
HasData: model-managed data, fixed keys and generated migration operations. UseSeeding and UseAsyncSeeding: callbacks run during initialization/migration, even without pending migrations. Implement both because tooling invokes sync. No manually authored migration SQL is needed.

## Optional: manage associations (write, not loading)
- Explicit join: add/remove ItemGenre, using its composite key.
- Skip navigation: load and edit tracked Item.Genres with Add / Remove; EF manages the same join row.
- SaveChangesAsync sends INSERT or DELETE for ItemGenres; both endpoints remain. Check missing parents and duplicate pairs. The guided extension rolls the transaction back to preserve the original seed data.
