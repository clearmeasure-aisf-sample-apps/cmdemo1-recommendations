IF OBJECT_ID(N'dbo.AssessmentRecommendation', N'U') IS NULL
	RETURN
GO

IF COL_LENGTH(N'dbo.AssessmentRecommendation', N'LastProgressedDate') IS NULL
BEGIN
	PRINT N'Adding LastProgressedDate to [dbo].[AssessmentRecommendation]'
	ALTER TABLE [dbo].[AssessmentRecommendation]
		ADD [LastProgressedDate] DATETIME2 NULL
END
GO