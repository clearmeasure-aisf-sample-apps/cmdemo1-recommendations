namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>A sales opportunity (deal) that may origin an assessment.</summary>
public class Opportunity : EntityBase<Opportunity>
{
    /// <summary>Entity identifier (assigned by the database).</summary>
    public override Guid Id { get; set; }

    public const int NameMaxLength = 200;
    public const int DescriptionMaxLength = 4000;

    /// <summary>Deal name. Required.</summary>
    public string Name { get; init; } = "";

    /// <summary>Linked client account. Required.</summary>
    public Guid ClientAccountId { get; init; }

    /// <summary>Stage code from <see cref="ReferenceListKeys.OpportunityStage"/>.</summary>
    public string StageItemKey { get; init; } = "";

    /// <summary>Expected or actual close date.</summary>
    public DateOnly ClosingDate { get; init; }

    /// <summary>Deal amount, when known.</summary>
    public decimal? Amount { get; init; }

    /// <summary>Deal owner (employee).</summary>
    public Guid OwnerId { get; init; }

    /// <summary>Optional assigned CM project owner.</summary>
    public Guid? AssignedCmProjectOwnerId { get; init; }

    /// <summary>Optional long description.</summary>
    public string? Description { get; init; }

    /// <summary>When the row was created.</summary>
    public DateTime CreatedDate { get; init; }
}
