-- Run ONCE, only after a few days of testing the new version.
USE UmaDb;
GO
DECLARE @sql NVARCHAR(MAX) = N'';
SELECT @sql += 'ALTER TABLE staff DROP CONSTRAINT ' + QUOTENAME(dc.name) + ';'
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('staff') AND c.name IN ('pin_failed', 'lock_count');
EXEC(@sql);
GO
ALTER TABLE staff DROP COLUMN pin_hash, pin_failed, locked_until, lock_count;
GO
