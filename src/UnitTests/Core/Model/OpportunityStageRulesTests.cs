using ClearMeasure.Bootcamp.Core.Model;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

[TestFixture]
public class OpportunityStageRulesTests
{
    [Test]
    public void Should_ReturnTrue_When_ClosedWonSemantics()
    {
        OpportunityStageRules.IsClosedWonStage(ReferenceListItemSemantics.ClosedWonOpportunityStage)
            .ShouldBeTrue();
    }

    [Test]
    public void Should_ReturnTrue_When_ClosedWonGreenSemantics()
    {
        var semantics = ReferenceListItemSemantics.ClosedWonOpportunityStage
                        | ReferenceListItemSemantics.ClosedWonGreenOpportunityStage;
        OpportunityStageRules.IsClosedWonStage(semantics).ShouldBeTrue();
    }

    [Test]
    public void Should_ReturnFalse_When_NegotiationSemantics()
    {
        OpportunityStageRules.IsClosedWonStage(ReferenceListItemSemantics.None).ShouldBeFalse();
    }
}

