CREATE TABLE [dbo].[Product]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    [ProductName] NVARCHAR(255) NOT NULL,
    [CreatedBy] NVARCHAR(100) NOT NULL,
    [CreatedOn] DATETIME2 NOT NULL,
    [ModifiedBy] NVARCHAR(100) NULL,
    [ModifiedOn] DATETIME2 NULL
);

CREATE UNIQUE INDEX [IX_Product_ProductName]
    ON [dbo].[Product] ([ProductName]);

CREATE TABLE [dbo].[Item]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    [ProductId] INT NOT NULL,
    [Quantity] INT NOT NULL,
    CONSTRAINT [FK_Item_Product_ProductId]
        FOREIGN KEY ([ProductId]) REFERENCES [dbo].[Product]([Id])
        ON DELETE CASCADE
);

CREATE INDEX [IX_Item_ProductId]
    ON [dbo].[Item] ([ProductId]);

CREATE TABLE [dbo].[RefreshToken]
(
    [Id] INT NOT NULL PRIMARY KEY IDENTITY (1,1),
    [UserName] NVARCHAR(100) NOT NULL,
    [TokenHash] NVARCHAR(128) NOT NULL,
    [ExpiresOn] DATETIME2 NOT NULL,
    [CreatedOn] DATETIME2 NOT NULL,
    [RevokedOn] DATETIME2 NULL,
    [ReplacedByTokenHash] NVARCHAR(128) NULL
);

CREATE UNIQUE INDEX [IX_RefreshToken_TokenHash]
    ON [dbo].[RefreshToken] ([TokenHash]);
