using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

public class RecommendationLibrarySelectOptionsMarkupTests
{
    [Test]
    public void Build_Should_EncodeValues()
    {
        var markup = RecommendationLibrarySelectOptionsMarkup.Build(
            [new RecommendationLibraryOption("P1", "Pillar <1>")],
            includeEmptyOption: true);

        markup.ShouldContain("(none)");
        markup.ShouldContain("Pillar &lt;1&gt;");
    }
}
