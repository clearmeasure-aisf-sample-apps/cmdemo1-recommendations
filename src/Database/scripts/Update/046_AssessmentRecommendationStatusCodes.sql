-- Migrates AssessmentRecommendation.Status from TINYINT (045) to NVARCHAR(3) lifecycle codes (DRF/REC/ACC/REJ).
-- Idempotent when Status is already NVARCHAR(3).
IF OBJECT_ID(N'dbo.AssessmentRecommendation', N'U') IS NULL
	RETURN
GO

DECLARE @statusType sysname;
SELECT @statusType = t.name
FROM sys.columns AS c
INNER JOIN sys.types AS t ON c.user_type_id = t.user_type_id
WHERE c.object_id = OBJECT_ID(N'dbo.AssessmentRecommendation')
	AND c.name = N'Status';

IF @statusType = N'nvarchar'
BEGIN
	PRINT N'AssessmentRecommendation.Status already uses NVARCHAR lifecycle codes'
END
ELSE IF @statusType = N'tinyint'
BEGIN
	IF EXISTS (SELECT 1 FROM sys.default_constraints WHERE name = N'DF_AssessmentRecommendation_Status')
		ALTER TABLE [dbo].[AssessmentRecommendation] DROP CONSTRAINT [DF_AssessmentRecommendation_Status];

	ALTER TABLE [dbo].[AssessmentRecommendation] ADD [LifecycleStatusCode] NVARCHAR(3) NULL;

	UPDATE [dbo].[AssessmentRecommendation]
	SET [LifecycleStatusCode] = CASE [Status]
		WHEN 0 THEN N'DRF'
		WHEN 1 THEN N'REC'
		WHEN 2 THEN N'ACC'
		ELSE N'REJ'
	END;

	ALTER TABLE [dbo].[AssessmentRecommendation] DROP COLUMN [Status];

	EXEC sp_rename N'dbo.AssessmentRecommendation.LifecycleStatusCode', N'Status', N'COLUMN';

	ALTER TABLE [dbo].[AssessmentRecommendation] ALTER COLUMN [Status] NVARCHAR(3) NOT NULL;

	ALTER TABLE [dbo].[AssessmentRecommendation]
		ADD CONSTRAINT [DF_AssessmentRecommendation_Status] DEFAULT N'DRF' FOR [Status];
END
ELSE
BEGIN
	RAISERROR(N'Unexpected AssessmentRecommendation.Status type: %s', 16, 1, @statusType);
END
GO