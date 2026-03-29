using Microsoft.EntityFrameworkCore;
using TestConsole1.Database;
using TestConsole1.Models;
//using Microsoft.Extensions.Hosting;

//var builder = Host.CreateDefaultBuilder();

MyDbContext dbContext = new();

var persons = dbContext.Persons.ToList();//.FirstOrDefault(p => p.Id == 1);

foreach (var person in persons)
{
    person.Update(person.Name, person.Id * 100 );
}

dbContext.SaveChanges();


//Console.WriteLine(pet1.Equals(pet2));
//Console.WriteLine(pet1 == pet2);

Console.WriteLine("Hello, World!");
