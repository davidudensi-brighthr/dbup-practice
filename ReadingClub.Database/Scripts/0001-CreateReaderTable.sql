-- Create Reader table for Reading Club application
CREATE TABLE [dbo].[Reader] (
    [Id] INT IDENTITY(1,1) NOT NULL,
    [FirstName] NVARCHAR(50) NOT NULL,
    [LastName] NVARCHAR(50) NOT NULL,
    [Email] NVARCHAR(100) NOT NULL,
    [MembershipDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [IsActive] BIT NOT NULL DEFAULT 1,
    [FavoriteGenre] NVARCHAR(50) NULL,
    [PhoneNumber] NVARCHAR(20) NULL,
    [CreatedDate] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    [UpdatedDate] DATETIME2 NULL,
    CONSTRAINT [PK_Reader] PRIMARY KEY CLUSTERED ([Id] ASC)
);

-- Create unique index on Email
CREATE UNIQUE NONCLUSTERED INDEX [IX_Reader_Email] ON [dbo].[Reader] ([Email]);

-- Create index on LastName for searching
CREATE NONCLUSTERED INDEX [IX_Reader_LastName] ON [dbo].[Reader] ([LastName]);

-- Insert some sample data
INSERT INTO [dbo].[Reader] ([FirstName], [LastName], [Email], [FavoriteGenre], [PhoneNumber])
VALUES 
    ('John', 'Smith', 'john.smith@email.com', 'Fiction', '555-0101'),
    ('Emma', 'Johnson', 'emma.johnson@email.com', 'Mystery', '555-0102'),
    ('Michael', 'Williams', 'michael.williams@email.com', 'Science Fiction', '555-0103'),
    ('Sarah', 'Brown', 'sarah.brown@email.com', 'Romance', '555-0104');

GO
