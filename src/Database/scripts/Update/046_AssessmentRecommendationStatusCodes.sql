-- Migrates AssessmentRecommendation.Status from TINYINT (045) to NVARCHAR(3) lifecycle codes (DRF/REC/ACC/REJ).
IF OBJECT_ID(N'dbo.AssessmentRecommendation', N'U') IS NULL
	RETURN
GO

IF COL_LENGTH(N'dbo.AssessmentRecommendation', N'LifecycleStatusCode') IS NULL
	AND EXISTS (
		SELECT 1
		FROM sys.columns AS c
		INNER JOIN sys.types AS t ON c.user_type_id = t.user_type_id
		WHERE c.object_id = OBJECT_ID(N'dbo.AssessmentRecommendation')
			AND c.name = N'Status'
			AND t.name = N'tinyint')
BEGIN
	ALTER TABLE [dbo].[AssessmentRecommendation] ADD [LifecycleStatusCode] NVARCHAR(3) NULL
END
GO

IF COL_LENGTH(N'dbo.AssessmentRecommendation', N'LifecycleStatusCode') IS NOT NULL
	AND EXISTS (
		SELECT 1
		FROM sys.columns AS c
		INNER JOIN sys.types AS t ON c.user_type_id = t.user_type_id
		WHERE c.object_id = OBJECT_ID(N'dbo.AssessmentRecommendation')
			AND c.name = N'Status'
			AND t.name = N'tinyint')
BEGIN
	UPDATE [dbo].[AssessmentRecommendation]
	SET [LifecycleStatusCode] = CASE [Status]
		WHEN 0 THEN N'DRF'
		WHEN 1 THEN N'REC'
		WHEN 2 THEN N'ACC'
		ELSE N'REJ'
	END
END
GO

IF EXISTS (
	SELECT 1
	FROM sys.default_constraints
	WHERE parent_object_id = OBJECT_ID(N'dbo.AssessmentRecommendation')
		AND name = N'DF_AssessmentRecommendation_Status')
BEGIN
	ALTER TABLE [dbo].[AssessmentRecommendation] DROP CONSTRAINT [DF_AssessmentRecommendation_Status]
END
GO

IF COL_LENGTH(N'dbo.AssessmentRecommendation', N'LifecycleStatusCode') IS NOT NULL
	AND EXISTS (
		SELECT 1
		FROM sys.columns AS c
		INNER JOIN sys.types AS t ON c.user_type_id = t.user_type_id
		WHERE c.object_id = OBJECT_ID(N'dbo.AssessmentRecommendation')
			AND c.name = N'Status'
			AND t.name = N'tinyint')
BEGIN
	ALTER TABLE [dbo].[AssessmentRecommendation] DROP COLUMN [Status]
END
GO

IF COL_LENGTH(N'dbo.AssessmentRecommendation', N'LifecycleStatusCode') IS NOT NULL
	AND COL_LENGTH(N'dbo.AssessmentRecommendation', N'Status') IS NULL
BEGIN
	EXEC sp_rename N'dbo.AssessmentRecommendation.LifecycleStatusCode', N'Status', N'COLUMN'
END
GO

IF COL_LENGTH(N'dbo.AssessmentRecommendation', N'Status') IS NOT NULL
	AND EXISTS (
		SELECT 1
		FROM sys.columns AS c
		WHERE c.object_id = OBJECT_ID(N'dbo.AssessmentRecommendation')
			AND c.name = N'Status'
			AND c.is_nullable = 1)
BEGIN
	ALTER TABLE [dbo].[AssessmentRecommendation] ALTER COLUMN [Status] NVARCHAR(3) NOT NULL
END
GO

IF NOT EXISTS (
	SELECT 1
	FROM sys.default_constraints
	WHERE parent_object_id = OBJECT_ID(N'dbo.AssessmentRecommendation')
		AND name = N'DF_AssessmentRecommendation_Status')
	AND COL_LENGTH(N'dbo.AssessmentRecommendation', N'Status') IS NOT NULL
BEGIN
	ALTER TABLE [dbo].[AssessmentRecommendation]
		ADD CONSTRAINT [DF_AssessmentRecommendation_Status] DEFAULT N'DRF' FOR [Status]
END
GO