using Domain.Entities;
using FluentAssertions;
using Xunit;

public sealed class PersonTests
{
    [Fact]
    public void Person_Parses_GivenNames_And_LastName_With_Normalization()
    {
        var p = new Person("Hunter  Uriah   Mathew   Clarke ");
        p.LastName.Should().Be("Clarke");
        p.GivenNames.Should().Equal("Hunter", "Uriah", "Mathew");
        p.FullName.Should().Be("Hunter Uriah Mathew Clarke");
    }

    [Theory]
    [InlineData("Single")]
    [InlineData(" ")]
    public void Person_Throws_On_Invalid(string line)
    {
        var act = () => new Person(line);
        act.Should().Throw<Exception>();
    }
}
