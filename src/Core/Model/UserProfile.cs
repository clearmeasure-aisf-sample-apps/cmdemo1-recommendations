namespace ClearMeasure.Bootcamp.Core.Model;

/// <summary>
/// Recommendation-app profile that controls what a signed-in user may do (spec section 2.1).
/// </summary>
public enum UserProfile : byte
{
    Administrator = 0,
    Standard = 1,
    Sales = 2,
    ProjectManagers = 3,
    NonSales = 4,
}
