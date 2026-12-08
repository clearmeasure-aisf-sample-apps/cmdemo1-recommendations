IF COL_LENGTH(N'dbo.ClientAccount', N'AccountStageItemKey') IS NULL
BEGIN
	PRINT N'Adding AccountStageItemKey and ClientSuccessManagerId to [dbo].[ClientAccount]'
	ALTER TABLE [dbo].[ClientAccount] ADD [AccountStageItemKey] NVARCHAR(50) NOT NULL
		CONSTRAINT [DF_ClientAccount_AccountStageItemKey] DEFAULT N'A40'
	ALTER TABLE [dbo].[ClientAccount] ADD [ClientSuccessManagerId] UNIQUEIDENTIFIER NULL
END
GO

IF COL_LENGTH(N'dbo.ClientAccount', N'AccountStageItemKey') IS NOT NULL
	AND NOT EXISTS (
		SELECT 1 FROM sys.foreign_keys WHERE name = N'FK_ClientAccount_ClientSuccessManager_Employee')
BEGIN
	ALTER TABLE [dbo].[ClientAccount] ADD CONSTRAINT [FK_ClientAccount_ClientSuccessManager_Employee]
		FOREIGN KEY ([ClientSuccessManagerId]) REFERENCES [dbo].[Employee] ([Id])
END
GO
