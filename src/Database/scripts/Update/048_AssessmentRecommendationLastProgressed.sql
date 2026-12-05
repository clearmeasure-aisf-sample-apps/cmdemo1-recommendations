BEGIN TRY
	BEGIN TRANSACTION
	PRINT N'Adding LastProgressedDate to [dbo].[AssessmentRecommendation]'
	ALTER TABLE [dbo].[AssessmentRecommendation]
		ADD [LastProgressedDate] DATETIME2 NULL

	PRINT 'The database update succeeded'
	COMMIT TRANSACTION
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
		ROLLBACK TRANSACTION
	THROW
END CATCH
GO