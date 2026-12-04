using ClearMeasure.Bootcamp.Core.Model;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ClearMeasure.Bootcamp.DataAccess.Mappings;

/// <summary>Persists <see cref="RecommendationStatus"/> as its three-character <see cref="RecommendationStatus.Code"/>.</summary>
public class RecommendationStatusConverter() : ValueConverter<RecommendationStatus, string>(
    status => status.Code,
    code => RecommendationStatus.FromCode(code));
