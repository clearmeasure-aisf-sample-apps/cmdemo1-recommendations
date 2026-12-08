using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Model.RecommendationLibrary;
using Shouldly;

namespace ClearMeasure.Bootcamp.UnitTests.Core.Model;

public class RecommendationLibraryEditMapperTests
{
    [Test]
    public void CreateNew_Should_DefaultPillarFromOptions()
    {
        var model = RecommendationLibraryEditMapper.CreateNew(
            [new RecommendationLibraryOption("P2", "Pillar 2")]);

        model.Pillar.ShouldBe("P2");
        model.Active.ShouldBeTrue();
    }

    [Test]
    public void MapExisting_Should_ReturnNull_When_Missing()
    {
        RecommendationLibraryEditMapper.MapExisting(null).ShouldBeNull();
    }

    [Test]
    public void MapExisting_Should_MapFields()
    {
        var id = Guid.NewGuid();
        var model = RecommendationLibraryEditMapper.MapExisting(new Recommendation
        {
            Id = id,
            LibraryId = "P1-001",
            Pillar = "P1",
            Title = "T",
            Body = "B",
            DefaultPriority = "High",
            Active = false,
        });

        model.ShouldNotBeNull();
        model.LibraryId.ShouldBe("P1-001");
        model.DefaultPriority.ShouldBe("High");
        model.Active.ShouldBeFalse();
    }
}
