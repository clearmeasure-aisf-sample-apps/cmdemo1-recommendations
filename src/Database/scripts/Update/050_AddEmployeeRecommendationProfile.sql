BEGIN TRANSACTION
GO
PRINT N'Adding recommendation profile columns to [dbo].[Employee]'
GO
ALTER TABLE [dbo].[Employee] ADD [Profile] TINYINT NOT NULL CONSTRAINT [DF_Employee_Profile] DEFAULT 1
GO
ALTER TABLE [dbo].[Employee] ADD [ManagerId] UNIQUEIDENTIFIER NULL
GO
ALTER TABLE [dbo].[Employee] ADD [Active] BIT NOT NULL CONSTRAINT [DF_Employee_Active] DEFAULT 1
GO
ALTER TABLE [dbo].[Employee] ADD CONSTRAINT [FK_Employee_Employee_ManagerId] FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[Employee] ([Id])
GO
IF @@ERROR<>0 AND @@TRANCOUNT>0 ROLLBACK TRANSACTION
GO
PRINT 'The database update succeeded'
COMMIT TRANSACTION
GO
