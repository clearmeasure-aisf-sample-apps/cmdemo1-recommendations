using System.Collections;
using System.Reflection;
using AutoBogus;
using AutoBogus.Conventions;
using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.UnitTests.TestSupport;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests;

public static class ObjectMother
{
    private static readonly Lazy<bool> Configured = new(() =>
    {
        ConfigureBogus();
        return true;
    });

    private static void EnsureConfigured()
    {
        _ = Configured.Value;
    }

    public static TK Faker<TK>()
    {
        EnsureConfigured();
        return AutoFaker.Generate<TK>();
    }

    /// <summary>A draft work order, optionally created by <paramref name="createdBy"/>.</summary>
    public static WorkOrder DraftWorkOrder(Employee? createdBy = null) =>
        WorkOrderBuilder.Create()
            .CreatedBy(createdBy)
            .WithStatus(WorkOrderStatus.Draft)
            .Build();

    /// <summary>
    /// An accepted recommendation: a work order in the <see cref="WorkOrderStatus.Complete"/> state
    /// (accepted and finalized), optionally carrying an implementation owner.
    /// </summary>
    public static WorkOrder AcceptedRecommendation(Employee? createdBy = null, ImplementationOwner? owner = null) =>
        WorkOrderBuilder.Create()
            .CreatedBy(createdBy)
            .WithStatus(WorkOrderStatus.Complete)
            .WithImplementationOwner(owner)
            .Build();

    /// <summary>An employee with the given user name and optional display names.</summary>
    public static Employee Employee(
        string userName,
        string firstName = "Test",
        string lastName = "Employee",
        string? emailAddress = null) =>
        EmployeeBuilder.Create(userName)
            .WithFirstName(firstName)
            .WithLastName(lastName)
            .WithEmail(emailAddress ?? $"{userName}@example.test")
            .Build();

    /// <summary>An employee who can fulfill work orders.</summary>
    public static Employee Fulfiller(string userName = "fulfiller") =>
        EmployeeBuilder.Create(userName)
            .WithFirstName("Groundskeeper")
            .WithLastName("Willie")
            .WithRole("Fulfiller", canCreate: false, canFulfill: true)
            .Build();

    /// <summary>An employee who can create work orders.</summary>
    public static Employee Creator(string userName = "creator") =>
        EmployeeBuilder.Create(userName)
            .WithFirstName("Ned")
            .WithLastName("Flanders")
            .WithRole("Creator", canCreate: true, canFulfill: false)
            .Build();

    /// <summary>
    /// A separate (non-canonical) <see cref="WorkOrderStatus"/> instance built through the internal
    /// 4-arg constructor; used by tests that need a distinct instance sharing a canonical status's identity.
    /// </summary>
    public static WorkOrderStatus SeparateWorkOrderStatus(
        string code,
        string key,
        string friendlyName,
        byte sortBy) =>
        new(code, key, friendlyName, sortBy);

    /// <summary>A reusable recommendation in the given pillar with a short body.</summary>
    public static Recommendation Recommendation(
        string pillar = "Delivery",
        string title = "Prefer small, verified increments") =>
        new()
        {
            Pillar = pillar,
            Title = title,
            Body = $"Body for {title}."
        };

    /// <summary>A client account with the given name and optional email address.</summary>
    private static ClientAccount ClientAccount(
        string name = "Test",
        string? emailAddress = null) =>
        new()
        {
            Name = name,
            EmailAddress = emailAddress ?? $"{name}@example.test",
            CreatedDate = DateTime.UtcNow
        };

    /// <summary>An assessment recommendation in the given lifecycle status.</summary>
    public static AssessmentRecommendation AssessmentRecommendation(
        RecommendationStatus status,
        string pillar = "Delivery",
        string title = "Prefer small, verified increments") =>
        new()
        {
            Pillar = pillar,
            Title = title,
            Status = status
        };

    /// <summary>An accepted assessment recommendation with implementation in the Not Started state.</summary>
    public static AssessmentRecommendation AcceptedAssessmentRecommendation()
    {
        var recommendation = AssessmentRecommendation(RecommendationStatus.Accepted, "Delivery", "Test");
        recommendation.StartImplementation();
        return recommendation;
    }

    /// <summary>An assessment for a client account, optionally with a title and status.</summary>
    public static Assessment Assessment(
        ClientAccount? client = null,
        string title = "Assessment",
        AssessmentStatus status = AssessmentStatus.Draft) =>
        new()
        {
            Client = client ?? ClientAccount(),
            Title = title,
            Status = status,
            CreatedDate = DateTime.UtcNow
        };

    private static void ConfigureBogus()
    {
        AutoFaker.Configure(builder =>
        {
            builder.WithConventions()
                .WithSkip<WorkOrder>(wo => wo.Creator)
                .WithSkip<WorkOrder>(wo => wo.Assignee)
                .WithSkip<WorkOrder>(wo => wo.DueDate)
                .WithSkip<WorkOrder>(wo => wo.WaitingOnVendorSince)
                .WithSkip<WorkOrder>(wo => wo.ImplementationOwnerKind)
                .WithSkip<WorkOrder>(wo => wo.ImplementationOwnerDealReference)
                .WithSkip<Employee>(wo => wo.Roles)
                .WithSkip<Employee>(e => e.ManagerId)
                .WithSkip<Assessment>(a => a.Client)
                .WithSkip<ClientAccount>(c => c.Assessments)
                .WithOverride(new BogusOverrides());
        });
    }

    public static void AssertAllProperties(object expected, object actual)
    {
        if (expected.GetType().IsArray)
        {
            actual.ShouldBeEquivalentTo(expected);
            return;
        }

        var properties = expected.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance);
        foreach (var property in properties)
        {
            AssertComparableProperty(property, expected, actual);
        }
    }

    private static void AssertComparableProperty(PropertyInfo property, object expected, object actual)
    {
        if (IsNonStringEnumerable(property.PropertyType))
        {
            return;
        }

        var expectedValue = property.GetValue(expected, null);
        var actualValue = property.GetValue(actual, null);
        if (Equals(expectedValue, actualValue))
        {
            return;
        }

        FailMismatchedProperty(property, expectedValue, actualValue);
    }

    private static bool IsNonStringEnumerable(Type propertyType)
    {
        return typeof(IEnumerable).IsAssignableFrom(propertyType) && propertyType != typeof(string);
    }

    private static void FailMismatchedProperty(PropertyInfo property, object? expectedValue, object? actualValue)
    {
        if (property.DeclaringType == null)
        {
            return;
        }

        Assert.Fail(
            $"Property {property.DeclaringType.Name}.{property.Name} does not match. Expected: {expectedValue} but was: {actualValue}");
    }
}
