BEGIN TRY
	BEGIN TRANSACTION
	PRINT N'Creating [dbo].[Recommendation]'
	CREATE TABLE [dbo].[Recommendation]
	(
		[Id]		UNIQUEIDENTIFIER	NOT NULL,
		[Pillar]	NVARCHAR(50)		NOT NULL,
		[Title]	NVARCHAR(200)		NOT NULL,
		[Body]	NVARCHAR(4000)		NULL,
		CONSTRAINT [PK_Recommendation] PRIMARY KEY CLUSTERED ([Id])
	)
	CREATE NONCLUSTERED INDEX [IX_Recommendation_Pillar] ON [dbo].[Recommendation] ([Pillar])
	PRINT 'The database update succeeded'
	COMMIT TRANSACTION
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
		ROLLBACK TRANSACTION
	THROW
END CATCH
GO
