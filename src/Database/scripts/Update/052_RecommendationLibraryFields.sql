IF COL_LENGTH(N'dbo.Recommendation', N'LibraryId') IS NULL
BEGIN
	PRINT N'Adding library columns to [dbo].[Recommendation]'
	ALTER TABLE [dbo].[Recommendation] ADD [LibraryId] NVARCHAR(20) NULL
	ALTER TABLE [dbo].[Recommendation] ADD [DefaultPriority] NVARCHAR(20) NULL
	ALTER TABLE [dbo].[Recommendation] ADD [Active] BIT NOT NULL CONSTRAINT [DF_Recommendation_Active] DEFAULT 1
	ALTER TABLE [dbo].[Recommendation] ADD [RecordOwnerId] UNIQUEIDENTIFIER NULL
END
GO

IF COL_LENGTH(N'dbo.Recommendation', N'LibraryId') IS NOT NULL
	AND NOT EXISTS (SELECT 1 FROM [dbo].[Recommendation] WHERE [LibraryId] IS NOT NULL)
BEGIN
	;WITH numbered AS (
		SELECT [Id],
			ROW_NUMBER() OVER (PARTITION BY [Pillar] ORDER BY [Title]) AS rn
		FROM [dbo].[Recommendation]
	)
	UPDATE r
	SET [LibraryId] = CONCAT(N'LEG-', LEFT(REPLACE(CAST(n.[Id] AS NVARCHAR(36)), N'-', N''), 8))
	FROM [dbo].[Recommendation] r
	INNER JOIN numbered n ON n.[Id] = r.[Id]
	WHERE r.[LibraryId] IS NULL
END
GO

IF COL_LENGTH(N'dbo.Recommendation', N'RecordOwnerId') IS NOT NULL
BEGIN
	UPDATE r
	SET [RecordOwnerId] = (SELECT TOP 1 e.[Id] FROM [dbo].[Employee] e ORDER BY e.[UserName])
	FROM [dbo].[Recommendation] r
	WHERE r.[RecordOwnerId] IS NULL
		AND EXISTS (SELECT 1 FROM [dbo].[Employee])
END
GO

IF COL_LENGTH(N'dbo.Recommendation', N'LibraryId') IS NOT NULL
	AND EXISTS (SELECT 1 FROM [dbo].[Recommendation] WHERE [LibraryId] IS NULL)
BEGIN
	RAISERROR(N'Recommendation.LibraryId backfill incomplete.', 16, 1)
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = N'UX_Recommendation_LibraryId' AND object_id = OBJECT_ID(N'dbo.Recommendation'))
BEGIN
	ALTER TABLE [dbo].[Recommendation] ALTER COLUMN [LibraryId] NVARCHAR(20) NOT NULL
	CREATE UNIQUE NONCLUSTERED INDEX [UX_Recommendation_LibraryId] ON [dbo].[Recommendation] ([LibraryId])
END
GO

IF COL_LENGTH(N'dbo.Recommendation', N'RecordOwnerId') IS NOT NULL
	AND NOT EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_Recommendation_RecordOwner')
BEGIN
	ALTER TABLE [dbo].[Recommendation] ALTER COLUMN [RecordOwnerId] UNIQUEIDENTIFIER NOT NULL
	ALTER TABLE [dbo].[Recommendation]
		ADD CONSTRAINT [FK_Recommendation_RecordOwner] FOREIGN KEY ([RecordOwnerId]) REFERENCES [dbo].[Employee] ([Id])
END
GO
