using System;
using System.Collections.Generic;
using System.Linq;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services
{
    public sealed class PersonSorter : IPersonSorter
    {
        public IEnumerable<Person> Sort(IEnumerable<Person> people)
            => people
                .OrderBy(p => p.LastName, StringComparer.OrdinalIgnoreCase)
                .ThenBy(p => string.Join('\u0001', p.GivenNames), StringComparer.OrdinalIgnoreCase);
    }
}
