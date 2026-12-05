IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID(N'[dbo].[AssessmentRecommendation]') AND name = 'ImplementationProgress')
BEGIN
	PRINT N'Adding ImplementationProgress column to [dbo].[AssessmentRecommendation]'
	ALTER TABLE [dbo].[AssessmentRecommendation] ADD [ImplementationProgress] NVARCHAR(3) NULL
END
GO