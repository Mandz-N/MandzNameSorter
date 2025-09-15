using System.Collections.Generic;
using System.IO;
using Application.Interfaces;
using Domain.Entities;

namespace Infrastructure.Repositories
{
    public sealed class FilePersonRepository : IPersonRepository
    {
        private readonly string _path;
        public FilePersonRepository(string path) => _path = path;

        public IEnumerable<Person> GetPeople()
        {
            foreach (var line in File.ReadLines(_path))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                yield return new Person(line);
            }
        }
    }
}
