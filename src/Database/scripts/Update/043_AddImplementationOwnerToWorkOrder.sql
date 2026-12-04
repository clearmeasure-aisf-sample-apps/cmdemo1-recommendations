BEGIN TRY
	BEGIN TRANSACTION
	PRINT N'Adding ImplementationOwnerKind and ImplementationOwnerDealReference columns to [dbo].[WorkOrder]'
	ALTER TABLE [dbo].[WorkOrder] ADD [ImplementationOwnerKind] TINYINT NULL
	ALTER TABLE [dbo].[WorkOrder] ADD [ImplementationOwnerDealReference] NVARCHAR(100) NULL
	PRINT 'The database update succeeded'
	COMMIT TRANSACTION
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
		ROLLBACK TRANSACTION
	THROW
END CATCH
GO