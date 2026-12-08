IF OBJECT_ID(N'dbo.ReferenceListItem', N'U') IS NULL
BEGIN
	PRINT N'Creating [dbo].[ReferenceListItem]'
	CREATE TABLE [dbo].[ReferenceListItem]
	(
		[ListKey]		NVARCHAR(50)	NOT NULL,
		[ItemKey]		NVARCHAR(50)	NOT NULL,
		[DisplayLabel]	NVARCHAR(200)	NOT NULL,
		[SortOrder]		INT				NOT NULL,
		[Semantics]		INT				NOT NULL CONSTRAINT [DF_ReferenceListItem_Semantics] DEFAULT 0,
		CONSTRAINT [PK_ReferenceListItem] PRIMARY KEY ([ListKey], [ItemKey])
	)
END
GO

DECLARE @rows TABLE (
	[ListKey] NVARCHAR(50) NOT NULL,
	[ItemKey] NVARCHAR(50) NOT NULL,
	[DisplayLabel] NVARCHAR(200) NOT NULL,
	[SortOrder] INT NOT NULL,
	[Semantics] INT NOT NULL);

INSERT INTO @rows ([ListKey], [ItemKey], [DisplayLabel], [SortOrder], [Semantics]) VALUES
	(N'Pillar', N'P1', N'Pillar 1', 1, 0),
	(N'Pillar', N'P2', N'Pillar 2', 2, 0),
	(N'Pillar', N'P3', N'Pillar 3', 3, 0),
	(N'Pillar', N'P4', N'Pillar 4', 4, 0),
	(N'Pillar', N'P5', N'Pillar 5', 5, 0),
	(N'Priority', N'High', N'High', 1, 0),
	(N'Priority', N'Medium', N'Medium', 2, 0),
	(N'Priority', N'Low', N'Low', 3, 0),
	(N'RecommendationStage', N'Draft', N'Draft', 1, 0),
	(N'RecommendationStage', N'Recommended', N'Recommended', 2, 0),
	(N'RecommendationStage', N'Accepted', N'Accepted', 3, 0),
	(N'RecommendationStage', N'InProgress', N'In Progress', 4, 0),
	(N'RecommendationStage', N'Blocked', N'Blocked', 5, 0),
	(N'RecommendationStage', N'Completed', N'Completed', 6, 0),
	(N'RecommendationStage', N'Rejected', N'Rejected', 7, 0),
	(N'RecommendationStage', N'Abandoned', N'Abandoned', 8, 0),
	(N'AssessmentStatus', N'Planned', N'Planned', 1, 0),
	(N'AssessmentStatus', N'InProgress', N'In Progress', 2, 0),
	(N'AssessmentStatus', N'Delivered', N'Delivered', 3, 0),
	(N'AssessmentType', N'Initial', N'Initial', 1, 0),
	(N'AssessmentType', N'Reassessment', N'Reassessment', 2, 0),
	(N'AssessmentType', N'Other', N'Other', 3, 0),
	(N'ImplementationOwner', N'ClientInHouse', N'Client In-House', 1, 0),
	(N'ImplementationOwner', N'ClearMeasure', N'Clear Measure', 2, 0),
	(N'RecommendationHealth', N'Green', N'Green', 1, 0),
	(N'RecommendationHealth', N'Amber', N'Amber', 2, 0),
	(N'RecommendationHealth', N'Red', N'Red', 3, 0),
	(N'AccountStage', N'A20', N'A20-Sales Pre-Qualified', 1, 0),
	(N'AccountStage', N'A30', N'A30-Sales Qualified', 2, 0),
	(N'AccountStage', N'A40', N'A40-Client', 3, 1),
	(N'AccountStage', N'A50', N'A50-Former Client', 4, 0),
	(N'AccountStage', N'A80', N'A80-Partners', 5, 0),
	(N'OpportunityStage', N'ProposalPriceQuote', N'Proposal/Price Quote', 1, 8),
	(N'OpportunityStage', N'NegotiationReview', N'Negotiation/Review', 2, 0),
	(N'OpportunityStage', N'ClosedWon', N'Closed Won', 3, 2),
	(N'OpportunityStage', N'ClosedWonGreen', N'Closed Won (Green)', 4, 6);

INSERT INTO [dbo].[ReferenceListItem] ([ListKey], [ItemKey], [DisplayLabel], [SortOrder], [Semantics])
SELECT r.[ListKey], r.[ItemKey], r.[DisplayLabel], r.[SortOrder], r.[Semantics]
FROM @rows AS r
WHERE NOT EXISTS (
	SELECT 1
	FROM [dbo].[ReferenceListItem] AS existing
	WHERE existing.[ListKey] = r.[ListKey] AND existing.[ItemKey] = r.[ItemKey]);
GO