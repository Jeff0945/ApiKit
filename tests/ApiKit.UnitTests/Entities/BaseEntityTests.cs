using ApiKit.Entities;
using Shouldly;

namespace ApiKit.UnitTests.Entities;

public sealed class BaseEntityTests
{
    [Fact]
    public void New_entity_generates_uuid_v7()
    {
        var entity = new SampleEntity();

        entity.Id.ShouldNotBe(Guid.Empty);
        entity.Id.Version.ShouldBe(7);
    }

    private sealed class SampleEntity : BaseEntity;
}