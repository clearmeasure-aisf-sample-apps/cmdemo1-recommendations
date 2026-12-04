namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>A client account that owns assessments.</summary>
public class ClientAccount : EntityBase<ClientAccount>
{
    /// <summary>Entity identifier (assigned by the database).</summary>
    public override Guid Id { get; set; }

    public const int NameMaxLength = 100;
    public const int EmailAddressMaxLength = 255;

    /// <summary>The client's display name. Required, at most <see cref="NameMaxLength"/> characters.</summary>
    public string Name { get; init; } = "";

    /// <summary>The client's email address. Optional, at most <see cref="EmailAddressMaxLength"/> characters.</summary>
    public string? EmailAddress { get; init; }

    /// <summary>The date and time the account was created.</summary>
    public DateTimeOffset CreatedDate { get; init; } = default;

    /// <summary>Assessments belonging to this client.</summary>
    public ICollection<Assessment> Assessments { get; set; } = [];
}
