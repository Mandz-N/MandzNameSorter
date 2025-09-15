using System.Collections.Generic;
using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public sealed class InMemoryPersonRepository : IPersonRepository
    {
        public IEnumerable<Person> GetPeople() => new List<Person>
        {
            new Person("Janet Parsons"),
            new Person("Vaughn Lewis"),
            new Person("Adonis Julius Archer"),
            new Person("Shelby Nathan Yoder"),
            new Person("Marin Alvarez"),
            new Person("Hunter  Uriah   Mathew   Clarke"),
            new Person("Frankie Conner Ritter")
        };
    }
}
