-- Create Book table for Reading Club application
CREATE TABLE [dbo].[Book] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [Title] NVARCHAR(200) NOT NULL,
    [Author] NVARCHAR(100) NOT NULL,
    [ISBN] NVARCHAR(20) NULL,
    [PublishedYear] INT NULL,
    [Genre] NVARCHAR(50) NULL,
    [PageCount] INT NULL,
    [Description] NVARCHAR(MAX) NULL,
    [CreatedDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 NULL,
    CONSTRAINT [PK_Book] PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- Create index on Title for searching
CREATE NONCLUSTERED INDEX [IX_Book_Title] ON [dbo].[Book] ([Title]);

-- Create index on Author for filtering
CREATE NONCLUSTERED INDEX [IX_Book_Author] ON [dbo].[Book] ([Author]);

-- Insert some sample data
INSERT INTO [dbo].[Book] ([Title], [Author], [ISBN], [PublishedYear], [Genre], [PageCount], [Description])
VALUES 
    ('The Great Gatsby', 'F. Scott Fitzgerald', '978-0-7432-7356-5', 1925, 'Fiction', 180, 'A story of the fabulously wealthy Jay Gatsby and his love for the beautiful Daisy Buchanan.'),
    ('To Kill a Mockingbird', 'Harper Lee', '978-0-06-112008-4', 1960, 'Fiction', 324, 'A gripping tale of racial injustice and childhood innocence in the American South.'),
    ('1984', 'George Orwell', '978-0-452-28423-4', 1949, 'Science Fiction', 328, 'A dystopian social science fiction novel and cautionary tale.');

GO
