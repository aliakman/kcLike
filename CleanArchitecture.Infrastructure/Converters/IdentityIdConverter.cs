using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using static CleanArchitecture.Domain.SeedWork.Entity;

namespace CleanArchitecture.Infrastructure.Converters;

public class IdentityIdConverter : ValueConverter<IdentityId, Guid>
{
    public IdentityIdConverter()
        : base(id => id.Value, value => new IdentityId(value))
    {
    }
}