using System.Collections.Generic;
using Domain.Entities;

namespace Application.Interfaces
{
    public interface IPersonRepository
    {
        IEnumerable<Person> GetPeople();
    }
}
