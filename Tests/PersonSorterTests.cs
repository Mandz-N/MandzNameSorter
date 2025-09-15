using Application.Services;
using Domain.Entities;
using FluentAssertions;
using Xunit;

public sealed class PersonSorterTests
{
    [Fact]
    public void Sorts_By_LastName_Then_GivenNames_CaseInsensitive()
    {
        var people = new[]
        {
            new Person("Alice Carol Doe"),
            new Person("alice bob doe"),
            new Person("Alice Bob Doe"),
            new Person("Bob Doe"),
            new Person("Zed Alpha")
        };

        var sorted = new PersonSorter().Sort(people).Select(p => p.FullName).ToList();

        sorted.Should().Equal(new[]
        {
            "Zed Alpha",
            "Alice Bob Doe",
            "alice bob doe",
            "Alice Carol Doe",
            "Bob Doe"
        });
    }
}
