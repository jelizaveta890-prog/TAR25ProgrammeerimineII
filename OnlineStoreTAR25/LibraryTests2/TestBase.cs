using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using ShopTARpe25.ApplicationServices.Services;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;

namespace LibraryTests2
{
    // Iga testiklassi eksemplar loob oma ServiceProvideri ja unikaalse InMemory-andmebaasi nime (Guid).
    // Nii ei sõltu testid käivitamise järjekorrast ja iga test töötab isoleeritud andmetega.
    public abstract class TestBase : IDisposable
    {
        protected IServiceProvider ServiceProvider { get; }
        private readonly string _databaseName;

        protected TestBase()
        {
            _databaseName = $"LibraryTestDb_{Guid.NewGuid()}";

            var services = new ServiceCollection();
            SetupServices(services);
            ServiceProvider = services.BuildServiceProvider();
           
            // Täidab mälusisese andmebaasi algandmetega
            using var scope = ServiceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ShopTARpe25Context>();
            SeedTestData(context);
        }

        public virtual void SetupServices(IServiceCollection services)
        {
            services.AddScoped<IBookServices, BookServices>();

            services.AddDbContext<ShopTARpe25Context>(options =>
            {
                options.UseInMemoryDatabase(_databaseName);
                options.ConfigureWarnings(w => w.Ignore(InMemoryEventId.TransactionIgnoredWarning));
            });
        }

        // Lisab igasse testi algandmed: 3 raamatut, 1 lugeja ja 1 aktiivse laenutuse
        protected virtual void SeedTestData(ShopTARpe25Context context)
        {
            var bookA = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Tarkvara testimine",
                Author = "Mari Tamm",
                PublishedYear = 2020,
                IsAvailable = true
            };

            var bookB = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Andmebaaside alused",
                Author = "Jaan Kask",
                PublishedYear = 2010,
                IsAvailable = false
            };

            var bookC = new Book
            {
                Id = Guid.NewGuid(),
                Title = "Veebirakendused",
                Author = "Liis Saar",
                PublishedYear = 2020,
                IsAvailable = true
            };

            var readerA = new Reader
            {
                Id = Guid.NewGuid(),
                FullName = "Kati Kask",
                Email = "kati.kask@example.test"
            };

            context.Books.AddRange(bookA, bookB, bookC);
            context.Readers.Add(readerA);
            context.SaveChanges();

            // Seob raamatu B lugejaga A aktiivseks laenutuseks (ReturnDate = null)
            var activeLoan = new Loan
            {
                Id = Guid.NewGuid(),
                BookId = bookB.Id,
                ReaderId = readerA.Id,
                LoanDate = DateTime.Now.AddDays(-1),
                ReturnDate = null
            };

            context.Loans.Add(activeLoan);
            context.SaveChanges();
        }

        // Abimeetod teenuse või konteksti kättesaamiseks testides
        protected T Svc<T>() where T : notnull
        {
            return ServiceProvider.GetRequiredService<T>();
        }

        // Vabastab ressursid pärast testi lõppu
        public void Dispose()
        {
            if (ServiceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }
    }
}