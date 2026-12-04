BEGIN TRY
	BEGIN TRANSACTION
	PRINT N'Creating [dbo].[ClientAccount]'
	CREATE TABLE [dbo].[ClientAccount]
	(
		[Id]			UNIQUEIDENTIFIER	NOT NULL,
		[Name]			NVARCHAR(100)		NOT NULL,
		[EmailAddress]	NVARCHAR(255)		NULL,
		[CreatedDate]	DATETIME2			NOT NULL CONSTRAINT [DF_ClientAccount_CreatedDate] DEFAULT GETDATE(),
		CONSTRAINT [PK_ClientAccount] PRIMARY KEY CLUSTERED ([Id])
	)

	PRINT N'Creating [dbo].[Assessment]'
	CREATE TABLE [dbo].[Assessment]
	(
		[Id]			UNIQUEIDENTIFIER	NOT NULL,
		[ClientId]	UNIQUEIDENTIFIER	NOT NULL,
		[Title]		NVARCHAR(200)		NOT NULL,
		[Description]	NVARCHAR(4000)		NULL,
		[Status]		TINYINT			NOT NULL CONSTRAINT [DF_Assessment_Status] DEFAULT 0,
		[CreatedDate]	DATETIME2			NOT NULL CONSTRAINT [DF_Assessment_CreatedDate] DEFAULT GETDATE(),
		[UpdatedDate]	DATETIME2			NULL,
		CONSTRAINT [PK_Assessment] PRIMARY KEY CLUSTERED ([Id]),
		CONSTRAINT [FK_Assessment_ClientAccount] FOREIGN KEY ([ClientId]) REFERENCES [dbo].[ClientAccount] ([Id]) ON DELETE CASCADE
	)

	PRINT 'The database update succeeded'
	COMMIT TRANSACTION
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
		ROLLBACK TRANSACTION
	THROW
END CATCH
GO
