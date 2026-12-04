BEGIN TRY
	BEGIN TRANSACTION
	PRINT N'Converting [dbo].[AssessmentRecommendation].[Status] from TINYINT to NVARCHAR(3) lifecycle codes'

	ALTER TABLE [dbo].[AssessmentRecommendation] DROP CONSTRAINT [DF_AssessmentRecommendation_Status]

	ALTER TABLE [dbo].[AssessmentRecommendation] ADD [StatusCode] NVARCHAR(3) NOT NULL
		CONSTRAINT [DF_AssessmentRecommendation_StatusCode] DEFAULT N'DRF'

	UPDATE [dbo].[AssessmentRecommendation]
	SET [StatusCode] = CASE [Status]
		WHEN 0 THEN N'DRF'
		WHEN 1 THEN N'REC'
		WHEN 2 THEN N'ACC'
		ELSE N'REJ'
	END

	ALTER TABLE [dbo].[AssessmentRecommendation] DROP COLUMN [Status]

	EXEC sp_rename N'dbo.AssessmentRecommendation.StatusCode', N'Status', N'COLUMN'

	PRINT 'The database update succeeded'
	COMMIT TRANSACTION
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
		ROLLBACK TRANSACTION
	THROW
END CATCH
GO