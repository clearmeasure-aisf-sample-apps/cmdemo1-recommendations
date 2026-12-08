IF OBJECT_ID(N'dbo.Employee', N'U') IS NULL
	RETURN
GO

IF COL_LENGTH(N'dbo.Employee', N'Profile') IS NULL
BEGIN
	PRINT N'Adding [Profile] to [dbo].[Employee]'
	ALTER TABLE [dbo].[Employee] ADD [Profile] TINYINT NOT NULL CONSTRAINT [DF_Employee_Profile] DEFAULT 1
END
GO

IF COL_LENGTH(N'dbo.Employee', N'ManagerId') IS NULL
BEGIN
	PRINT N'Adding [ManagerId] to [dbo].[Employee]'
	ALTER TABLE [dbo].[Employee] ADD [ManagerId] UNIQUEIDENTIFIER NULL
END
GO

IF COL_LENGTH(N'dbo.Employee', N'Active') IS NULL
BEGIN
	PRINT N'Adding [Active] to [dbo].[Employee]'
	ALTER TABLE [dbo].[Employee] ADD [Active] BIT NOT NULL CONSTRAINT [DF_Employee_Active] DEFAULT 1
END
GO

IF NOT EXISTS (
	SELECT 1
	FROM sys.foreign_keys
	WHERE name = N'FK_Employee_Employee_ManagerId'
		AND parent_object_id = OBJECT_ID(N'dbo.Employee'))
BEGIN
	PRINT N'Adding FK_Employee_Employee_ManagerId'
	ALTER TABLE [dbo].[Employee] ADD CONSTRAINT [FK_Employee_Employee_ManagerId] FOREIGN KEY ([ManagerId]) REFERENCES [dbo].[Employee] ([Id])
END
GO