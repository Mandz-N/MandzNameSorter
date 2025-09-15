using System;
using System.Collections.Generic;
using System.Linq;

namespace Domain.Entities
{
    public sealed class Person
    {
        public IReadOnlyList<string> GivenNames { get; }
        public string LastName { get; }
        public string FullName => string.Join(' ', GivenNames.Append(LastName));

        public Person(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new ArgumentException("Name is empty.", nameof(fullName));

            var parts = fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries)
                                .Select(p => p.Trim())
                                .ToArray();

            if (parts.Length < 2)
                throw new FormatException("A name must have at least one given name and one last name.");

            LastName = parts[^1];
            GivenNames = parts.Take(parts.Length - 1).ToArray();
        }

        public override string ToString() => FullName;
    }
}
