BEGIN TRANSACTION;
DECLARE @var sysname;
SELECT @var = [d].[name]
FROM [sys].[default_constraints] [d]
INNER JOIN [sys].[columns] [c] ON [d].[parent_column_id] = [c].[column_id] AND [d].[parent_object_id] = [c].[object_id]
WHERE ([d].[parent_object_id] = OBJECT_ID(N'[Customers]') AND [c].[name] = N'Location');
IF @var IS NOT NULL EXEC(N'ALTER TABLE [Customers] DROP CONSTRAINT [' + @var + '];');
ALTER TABLE [Customers] DROP COLUMN [Location];

EXEC sp_rename N'[Workers].[Location]', N'Address', 'COLUMN';

EXEC sp_rename N'[Jobs].[Location]', N'Address', 'COLUMN';

ALTER TABLE [Users] ADD [address] nvarchar(max) NULL;

CREATE TABLE [Locations] (
    [Id] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [LocationName] nvarchar(200) NOT NULL,
    [Latitude] decimal(18,6) NOT NULL,
    [Longitude] decimal(18,6) NOT NULL,
    [Address] nvarchar(500) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_Locations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Locations_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);

CREATE TABLE [Notifications] (
    [NotificationId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [JobId] int NULL,
    [JobApplicationId] int NULL,
    [Title] nvarchar(200) NOT NULL,
    [Message] nvarchar(500) NOT NULL,
    [Type] int NOT NULL,
    [IsRead] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ReadAt] datetime2 NULL,
    [ActionData] nvarchar(max) NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY ([NotificationId]),
    CONSTRAINT [FK_Notifications_JobApplications_JobApplicationId] FOREIGN KEY ([JobApplicationId]) REFERENCES [JobApplications] ([ApplicationId]),
    CONSTRAINT [FK_Notifications_Jobs_JobId] FOREIGN KEY ([JobId]) REFERENCES [Jobs] ([JobId]),
    CONSTRAINT [FK_Notifications_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);

CREATE TABLE [PortfolioImage] (
    [PortfolioImageId] int NOT NULL IDENTITY,
    [WorkerId] int NOT NULL,
    [ImageUrl] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_PortfolioImage] PRIMARY KEY ([PortfolioImageId]),
    CONSTRAINT [FK_PortfolioImage_Workers_WorkerId] FOREIGN KEY ([WorkerId]) REFERENCES [Workers] ([WorkerId]) ON DELETE CASCADE
);

CREATE INDEX [IX_Locations_Latitude_Longitude] ON [Locations] ([Latitude], [Longitude]);

CREATE UNIQUE INDEX [IX_Locations_UserId] ON [Locations] ([UserId]);

CREATE INDEX [IX_Notifications_JobApplicationId] ON [Notifications] ([JobApplicationId]);

CREATE INDEX [IX_Notifications_JobId] ON [Notifications] ([JobId]);

CREATE INDEX [IX_Notifications_UserId] ON [Notifications] ([UserId]);

CREATE INDEX [IX_PortfolioImage_WorkerId] ON [PortfolioImage] ([WorkerId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20251114131732_LocationTableAndModelUpdates', N'9.0.9');

COMMIT;
GO

