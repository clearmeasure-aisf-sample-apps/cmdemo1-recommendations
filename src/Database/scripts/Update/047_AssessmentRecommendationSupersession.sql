IF OBJECT_ID(N'dbo.AssessmentRecommendation', N'U') IS NULL
	RETURN
GO

IF COL_LENGTH(N'dbo.AssessmentRecommendation', N'Current') IS NULL
BEGIN
	PRINT N'Adding [Current] to [dbo].[AssessmentRecommendation]'
	ALTER TABLE [dbo].[AssessmentRecommendation]
		ADD [Current] BIT NOT NULL CONSTRAINT [DF_AssessmentRecommendation_Current] DEFAULT 1
END
GO

IF COL_LENGTH(N'dbo.AssessmentRecommendation', N'SupersededById') IS NULL
BEGIN
	PRINT N'Adding [SupersededById] to [dbo].[AssessmentRecommendation]'
	ALTER TABLE [dbo].[AssessmentRecommendation]
		ADD [SupersededById] UNIQUEIDENTIFIER NULL
END
GO

IF NOT EXISTS (
	SELECT 1
	FROM sys.foreign_keys
	WHERE name = N'FK_AssessmentRecommendation_SupersededBy'
		AND parent_object_id = OBJECT_ID(N'dbo.AssessmentRecommendation'))
BEGIN
	PRINT N'Adding FK_AssessmentRecommendation_SupersededBy'
	ALTER TABLE [dbo].[AssessmentRecommendation]
		ADD CONSTRAINT [FK_AssessmentRecommendation_SupersededBy]
		FOREIGN KEY ([SupersededById]) REFERENCES [dbo].[AssessmentRecommendation] ([Id])
END
GO