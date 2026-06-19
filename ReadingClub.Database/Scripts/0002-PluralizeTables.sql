-- Pluralize table names for consistency
-- Rename Book to Books
EXEC sp_rename 'dbo.Book', 'Books';

-- Rename Reader to Readers
EXEC sp_rename 'dbo.Reader', 'Readers';

GO
