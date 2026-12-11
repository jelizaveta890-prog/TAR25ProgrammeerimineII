using Microsoft.EntityFrameworkCore;
using System;
using System.Reflection.PortableExecutable;

namespace TestProject
{
    // Iga test kutsub CreateIsolatedContext(), mis loob eraldi konteksti ja unikaalse InMemory-andmebaasi nime (Guid).
    // Nii ei sõltu testid käivitamise järjekorrast ega jaga omavahel andmeid.
    public abstract class TestBase
    {
        protected ShopTARpe25Context CreateIsolatedContext()
        {
            var options = new DbContextOptionsBuilder<ShopTARpe25Context>()
                .UseInMemoryDatabase(databaseName: $"LibraryTestDb_{Guid.NewGuid()}")
                .Options;

            var context = new ShopTARpe25Context(options);
            SeedTestData(context);
            return context;
        }

        protected void SeedTestData(ShopTARpe25Context context)
        {
            // Kohanda väljanimed oma Book / Reader / Loan klasside järgi
            var bookA = new Book
            {
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                Year = 2020,
                IsAvailable = true
            };

            var bookB = new Book
            {
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                Year = 2010,
                IsAvailable = false
            };

            var bookC = new Book
            {
                Title = "Veebirakendused",
                Author = "Liis Saar",
                Year = 2020,
                IsAvailable = true
            };

            var readerA = new Reader
            {
                Name = "Kati Kask",
                Email = "kati.kask@example.test"
            };

            context.AddRange(bookA, bookB, bookC, readerA);
            context.SaveChanges();

            var activeLoan = new Loan
            {
                BookId = bookB.Id,
                ReaderId = readerA.Id,
                ReturnDate = null
            };

            context.Add(activeLoan);
            context.SaveChanges();
        }
    }
}