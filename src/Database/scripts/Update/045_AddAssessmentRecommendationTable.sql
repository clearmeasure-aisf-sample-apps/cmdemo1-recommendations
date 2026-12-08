IF OBJECT_ID(N'dbo.AssessmentRecommendation', N'U') IS NULL
BEGIN
	PRINT N'Creating [dbo].[AssessmentRecommendation]'
	CREATE TABLE [dbo].[AssessmentRecommendation]
	(
		[Id]			UNIQUEIDENTIFIER	NOT NULL,
		[Pillar]		NVARCHAR(50)		NOT NULL,
		[Title]		NVARCHAR(200)		NOT NULL,
		[Body]		NVARCHAR(4000)		NULL,
		[AssessmentId]	UNIQUEIDENTIFIER	NOT NULL,
		[LibraryRecommendationId]	UNIQUEIDENTIFIER	NULL,
		[Status]		TINYINT			NOT NULL CONSTRAINT [DF_AssessmentRecommendation_Status] DEFAULT 0,
		CONSTRAINT [PK_AssessmentRecommendation] PRIMARY KEY CLUSTERED ([Id]),
		CONSTRAINT [FK_AssessmentRecommendation_Assessment] FOREIGN KEY ([AssessmentId]) REFERENCES [dbo].[Assessment] ([Id]) ON DELETE CASCADE,
		CONSTRAINT [FK_AssessmentRecommendation_Recommendation] FOREIGN KEY ([LibraryRecommendationId]) REFERENCES [dbo].[Recommendation] ([Id]) ON DELETE SET NULL
	)

	CREATE NONCLUSTERED INDEX [IX_AssessmentRecommendation_AssessmentId] ON [dbo].[AssessmentRecommendation] ([AssessmentId])
END
GO