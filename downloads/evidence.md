# Session 12 evidence
- HasData-generated InsertData and demo category; unchanged S12 counts after two Update-Database runs.
- Option 2: FK and IsLoaded results in a fresh context.
- Options 3/4: SQL, null/empty cases; direct and explicit join paths including assignment timestamps.
- Option 5: SQL and values before/after loading Reference and Collection.
- Option 6: fixup count 1 before and 6 after full loading.
- Explain N+1 and a strategy to avoid extra requests.
- Option 7: all genres including unused category of genre, counts, no-genre titles and SQL.
- Submit full solution excluding bin/obj/.vs and evidence screenshots.

Optional Manage Associations extension (options 8 and 9): show SQL INSERT and DELETE for the explicit and skip-navigation paths; show the generated AssignedAtUtc, Link still exists=False and both parent checks=True. Show duplicate and missing-parent guards, and compare option 1 counts before and after rollback. On the unchanged seed data, 26 links remain.
