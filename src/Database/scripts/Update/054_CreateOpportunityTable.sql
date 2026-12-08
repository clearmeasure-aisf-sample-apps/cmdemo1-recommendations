IF OBJECT_ID(N'dbo.Opportunity', N'U') IS NULL
BEGIN
	PRINT N'Creating [dbo].[Opportunity]'
	CREATE TABLE [dbo].[Opportunity]
	(
		[Id]						UNIQUEIDENTIFIER	NOT NULL CONSTRAINT [DF_Opportunity_Id] DEFAULT NEWSEQUENTIALID(),
		[Name]						NVARCHAR(200)		NOT NULL,
		[ClientAccountId]			UNIQUEIDENTIFIER	NOT NULL,
		[StageItemKey]				NVARCHAR(50)		NOT NULL,
		[ClosingDate]				DATE				NOT NULL,
		[Amount]					DECIMAL(18, 2)		NULL,
		[OwnerId]					UNIQUEIDENTIFIER	NOT NULL,
		[AssignedCmProjectOwnerId]	UNIQUEIDENTIFIER	NULL,
		[Description]				NVARCHAR(4000)		NULL,
		[CreatedDate]				DATETIME2			NOT NULL CONSTRAINT [DF_Opportunity_CreatedDate] DEFAULT GETDATE(),
		CONSTRAINT [PK_Opportunity] PRIMARY KEY CLUSTERED ([Id]),
		CONSTRAINT [FK_Opportunity_ClientAccount] FOREIGN KEY ([ClientAccountId]) REFERENCES [dbo].[ClientAccount] ([Id]),
		CONSTRAINT [FK_Opportunity_Owner] FOREIGN KEY ([OwnerId]) REFERENCES [dbo].[Employee] ([Id]),
		CONSTRAINT [FK_Opportunity_AssignedCmProjectOwner] FOREIGN KEY ([AssignedCmProjectOwnerId]) REFERENCES [dbo].[Employee] ([Id])
	)
	CREATE INDEX [IX_Opportunity_ClientAccountId] ON [dbo].[Opportunity] ([ClientAccountId])
END
GO