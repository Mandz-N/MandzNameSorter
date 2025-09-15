using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IPersonSorter
    {
        IEnumerable<Person> Sort(IEnumerable<Person> people);
    }
}
