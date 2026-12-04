using ClearMeasure.Bootcamp.Core.Model;
using ClearMeasure.Bootcamp.Core.Queries;
using ClearMeasure.Bootcamp.DataAccess.Handlers;
using ClearMeasure.Bootcamp.DataAccess.Mappings;
using ClearMeasure.Bootcamp.IntegrationTests.TestSupport;
using Shouldly;

namespace ClearMeasure.Bootcamp.IntegrationTests.DataAccess.Handlers;

/// <summary>
/// The database is shared with other tests, so each test tags recommendation titles and asserts only on its
/// own rows.
/// </summary>
[TestFixture]
public class RecommendationHandlerTests
{
    private string _tag = "";

    [SetUp]
    public void SetUp()
    {
        _tag = TestData.Tag();
    }

    [Test]
    public async Task ShouldCreateRecommendation_AndPersistAllFieldsTrimmed()
    {
        var title = $"Prefer small increments {_tag}";
        var result = await Handler()
            .Handle(new CreateRecommendationCommand(" Delivery ", $"  {title}  ", "Details here."));

        result.Succeeded.ShouldBeTrue(result.Message);
        result.Id.ShouldNotBeNull();
        var recommendation = (await OwnRecommendations()).ShouldHaveSingleItem();
        recommendation.Id.ShouldBe(result.Id.Value);
        recommendation.Pillar.ShouldBe("Delivery");
        recommendation.Title.ShouldBe(title);
        recommendation.Body.ShouldBe("Details here.");
    }

    [Test]
    public async Task ShouldListByPillar_WhenPillarGiven()
    {
        await Handler().Handle(new CreateRecommendationCommand("Delivery", $"First {_tag}", null));
        await Handler().Handle(new CreateRecommendationCommand("delivery", $"Second {_tag}", null));
        await Handler().Handle(new CreateRecommendationCommand("Architecture", $"Third {_tag}", null));

        var delivery = (await Handler().Handle(new RecommendationsQuery("DELIVERY")))
            .Where(r => Owns(r)).ToArray();
        var all = (await Handler().Handle(new RecommendationsQuery())).Where(r => Owns(r)).ToArray();

        delivery.Select(r => r.Title).ShouldBe([$"First {_tag}", $"Second {_tag}"]);
        all.Select(r => r.Pillar).ShouldAllBe(p => p.Equals("Delivery", StringComparison.OrdinalIgnoreCase) ||
                                                  p.Equals("Architecture", StringComparison.OrdinalIgnoreCase));
        all.Length.ShouldBe(3);
    }

    [Test]
    public async Task ShouldFailWithoutWriting_WhenTitleOrPillarIsBlank()
    {
        var blankTitle = await Handler().Handle(new CreateRecommendationCommand("Delivery", " ", null));
        var blankPillar = await Handler().Handle(new CreateRecommendationCommand("", $"Nope {_tag}", null));

        blankTitle.Succeeded.ShouldBeFalse();
        blankTitle.Message.ShouldContain("'Title' must not be empty.");
        blankPillar.Succeeded.ShouldBeFalse();
        blankPillar.Message.ShouldContain("'Pillar' must not be empty.");
        (await OwnRecommendations()).ShouldBeEmpty();
    }

    [Test]
    public async Task ShouldFail_WhenTitleDuplicatesInSamePillarIgnoringCase()
    {
        var title = $"Duplicate {_tag}";
        (await Handler().Handle(new CreateRecommendationCommand("Delivery", title, null))).Succeeded.ShouldBeTrue();

        var result = await Handler().Handle(new CreateRecommendationCommand("delivery", title.ToUpperInvariant(), null));

        result.Succeeded.ShouldBeFalse();
        result.Id.ShouldBeNull();
        result.Message.ShouldContain("already exists");
        (await OwnRecommendations()).Length.ShouldBe(1);
    }

    [Test]
    public async Task ShouldUpdateRecommendation_ChangesPillarTitleAndBody()
    {
        var created = await Handler().Handle(new CreateRecommendationCommand("Delivery", $"Before {_tag}", null));
        var updated = await Handler().Handle(new UpdateRecommendationCommand(
            created.Id!.Value, "Architecture", $"After {_tag}", "New body."));

        updated.Succeeded.ShouldBeTrue(updated.Message);
        var recommendation = (await OwnRecommendations()).ShouldHaveSingleItem();
        recommendation.Pillar.ShouldBe("Architecture");
        recommendation.Title.ShouldBe($"After {_tag}");
        recommendation.Body.ShouldBe("New body.");
    }

    [Test]
    public async Task ShouldFailUpdate_WhenIdDoesNotExist()
    {
        var result = await Handler().Handle(new UpdateRecommendationCommand(
            Guid.NewGuid(), "Delivery", $"Missing {_tag}", null));

        result.Succeeded.ShouldBeFalse();
        result.Message.ShouldContain("not found");
    }

    [Test]
    public async Task ShouldDeleteRecommendation_RemovesRowAndFailsOnSecondDelete()
    {
        var created = await Handler().Handle(new CreateRecommendationCommand("Delivery", $"Gone {_tag}", null));
        var deleted = await Handler().Handle(new DeleteRecommendationCommand(created.Id!.Value));

        deleted.Succeeded.ShouldBeTrue(deleted.Message);
        (await OwnRecommendations()).ShouldBeEmpty();
        (await Handler().Handle(new DeleteRecommendationCommand(created.Id!.Value))).Succeeded.ShouldBeFalse();
    }

    private static RecommendationHandler Handler() => new(TestHost.GetRequiredService<DataContext>());

    private bool Owns(Recommendation recommendation) =>
        recommendation.Title.EndsWith(_tag, StringComparison.Ordinal);

    private async Task<Recommendation[]> OwnRecommendations()
    {
        var recommendations = await Handler().Handle(new RecommendationsQuery());
        return recommendations.Where(r => Owns(r)).ToArray();
    }
}
