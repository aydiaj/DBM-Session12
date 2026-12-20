# Session 12 — Start here (PMC)

A. Continue Session 11 (recommended)
1. Keep your connection, design-time factory, entities and migration history. Finish the ItemDetail, Genre and ItemGenre mappings first. Build, check Get-Migration, and apply existing pending migrations to your training database.
2. Copy Session12SeedData.cs into EF10_InventoryDBLibrary, not Migrations. Copy Application.cs and Program.cs from the Console files ZIP into EF10_InventoryManager; keep other files and settings.
3. Step 02: create a small HasData demo and generate the migration; then enable UseSeeding and UseAsyncSeeding on InventoryDbContext. Run Update-Database again.
4. Step 03: add skip navigations with UsingEntity<ItemGenre> to reuse the same join. Do not create a second join table.

B. Fresh isolated checkpoint
Open EF10InventoryManager.sln. Contains the complete Session 11 model (five tables) but no migration history, skip navs or seeding hook.
Set YOUR_SERVER in EF10_InventoryManager/appsettings.json; keep database name DBM_CodeFirst_MediaInventory_S12_Practice. Use a new database, never one with unrelated migration history.
Set EF10_InventoryManager as Startup Project; select EF10_InventoryDBLibrary as PMC Default project. Install tools if missing:
    Install-Package Microsoft.EntityFrameworkCore.Tools -Version 10.0.14 -ProjectName EF10_InventoryManager
Build and use PMC:
    Add-Migration InitializeSession11Complete
    Script-Migration -From 0 -To InitializeSession11Complete -Output Baseline.sql
Review the script, then:
    Update-Database
    Get-Migration
This baseline is only for a fresh isolated database; continuing students keep existing migrations. The prepared seed helper and Console files are already in the checkpoint. Complete Step 02 onward.
In either path, Program.cs logs executed SQL commands. Build and run Ctrl+F5. Keep lazy loading disabled during the normal lab.

Optional extension (15 minutes): after options 1–7 and Step 03, implement ManageAssociationAsync for options 8–9. The experiment uses a guarded rollback transaction; keep the original count. If you already completed the previous starter, add only the new menu entries/cases/using/catch and method rather than replacing your working Application.cs.
