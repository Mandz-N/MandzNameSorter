using System;
using System.IO;
using System.Linq;
using Application.Interfaces;
using Application.Services;
using Infrastructure.Repositories;

namespace Presentation
{
    internal static class Program
    {
        public static int Main(string[] args)
        {
            if (args.Length != 1)
            {
                Console.Error.WriteLine("Usage: gradlink-sorter <path-to-unsorted-names-list.txt>");
                return 1;
            }

            var inputPath = args[0];
            if (!File.Exists(inputPath))
            {
                Console.Error.WriteLine($"File not found: {inputPath}");
                return 2;
            }

            IPersonRepository repo = new FilePersonRepository(inputPath);
            IPersonSorter sorter = new PersonSorter();

            var sorted = sorter.Sort(repo.GetPeople()).ToList();

            foreach (var person in sorted)
                Console.WriteLine(person.FullName);

            var outputPath = Path.Combine(Directory.GetCurrentDirectory(), "sorted-names-list.txt");
            File.WriteAllLines(outputPath, sorted.Select(p => p.FullName));

            return 0;
        }
    }
}
