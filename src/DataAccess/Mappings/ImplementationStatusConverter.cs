using ClearMeasure.Bootcamp.Core.Model;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace ClearMeasure.Bootcamp.DataAccess.Mappings;

/// <summary>Persists <see cref="ImplementationStatus"/> as its three-character <see cref="ImplementationStatus.Code"/>.</summary>
public class ImplementationStatusConverter() : ValueConverter<ImplementationStatus?, string?>(
    status => status == null ? null : status.Code,
    code => code == null ? null : ImplementationStatus.FromCode(code));
