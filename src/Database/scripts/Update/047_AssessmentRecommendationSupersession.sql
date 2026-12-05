BEGIN TRY
	BEGIN TRANSACTION
	PRINT N'Adding supersession columns to [dbo].[AssessmentRecommendation]'
	ALTER TABLE [dbo].[AssessmentRecommendation]
		ADD [Current] BIT NOT NULL CONSTRAINT [DF_AssessmentRecommendation_Current] DEFAULT 1,
			[SupersededById] UNIQUEIDENTIFIER NULL

	ALTER TABLE [dbo].[AssessmentRecommendation]
		ADD CONSTRAINT [FK_AssessmentRecommendation_SupersededBy]
		FOREIGN KEY ([SupersededById]) REFERENCES [dbo].[AssessmentRecommendation] ([Id])

	PRINT 'The database update succeeded'
	COMMIT TRANSACTION
END TRY
BEGIN CATCH
	IF @@TRANCOUNT > 0
		ROLLBACK TRANSACTION
	THROW
END CATCH
GO