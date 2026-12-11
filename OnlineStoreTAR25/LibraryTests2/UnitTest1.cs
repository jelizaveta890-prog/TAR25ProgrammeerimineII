using Microsoft.EntityFrameworkCore;
using ShopTARpe25.Core.Domain;
using ShopTARpe25.Core.ServiceInterface;
using ShopTARpe25.Data;
using Xunit;

namespace LibraryTests2
{
    public class LibraryTests : TestBase
    {
        // X1: Raamatu lisamine — uus raamat salvestub ja selle IsAvailable on true.
        [Fact]
        public async Task X1_AddBookAsync_SavesNewBookWithIsAvailableTrue()
        {
            // Arrange
            var service = Svc<IBookServices>();

            // Act
            var created = await service.AddBookAsync("Algoritmid ja andmestruktuurid", "Peeter Põld", 2022);
            var fromService = await service.GetByIdAsync(created.Id);

            // Assert
            Assert.NotNull(created);
            Assert.True(created.IsAvailable);
            Assert.NotNull(fromService);
            Assert.Equal("Algoritmid ja andmestruktuurid", fromService.Title);
            Assert.True(fromService.IsAvailable);
        }

        // X2: Päring ilmumisaasta järgi — aastaga 2020 leitakse A ja C, kuid mitte B.
        [Fact]
        public async Task X2_GetByYearAsync_2020_ReturnsBookAAndBookC_ExcludesBookB()
        {
            // Arrange
            var service = Svc<IBookServices>();

            // Act
            var books2020 = await service.GetByYearAsync(2020);

            // Assert
            Assert.Equal(2, books2020.Count);
            Assert.Contains(books2020, b => b.Title == "Tarkvara testimine");
            Assert.Contains(books2020, b => b.Title == "Veebirakendused");
            Assert.DoesNotContain(books2020, b => b.Title == "Andmebaaside alused");
        }

        // X3: Päring pealkirja järgi — „Andmebaaside alused“ tagastab õige raamatu;
        // puuduva pealkirja korral saadakse meetodi kokkulepitud tühi/puuduv tulemus.
        [Fact]
        public async Task X3_GetByTitleAsync_ReturnsMatchingBook_AndNullWhenMissing()
        {
            // Arrange
            var service = Svc<IBookServices>();

            // Act
            var found = await service.GetByTitleAsync("Andmebaaside alused");
            var missing = await service.GetByTitleAsync("Puuduv pealkiri");

            // Assert
            Assert.NotNull(found);
            Assert.Equal("Andmebaaside alused", found.Title);
            Assert.Equal(2010, found.PublishedYear);
            Assert.Null(missing);
        }

        // X4: Aktiivsed laenutused — leitakse laenutus, mille ReturnDate puudub;
        // tagastatud laenutus ei kuulu aktiivsete hulka.
        // Märkus: BookServices-is puudub eraldi GetActiveLoansAsync() meetod; testime olemasolevat loogikat.
        [Fact]
        public async Task X4_ActiveLoans_FindsNullReturnDate_ExcludesReturnedLoan()
        {
            // Arrange
            var context = Svc<ShopTARpe25Context>();
            var service = Svc<IBookServices>();
            var bookA = await context.Books.FirstAsync(b => b.Title == "Tarkvara testimine");
            var readerA = await context.Readers.FirstAsync(r => r.Email == "kati.kask@example.test");

            context.Loans.Add(new Loan
            {
                Id = Guid.NewGuid(),
                BookId = bookA.Id,
                ReaderId = readerA.Id,
                LoanDate = DateTime.Now.AddDays(-5),
                ReturnDate = DateTime.Now.AddDays(-2)
            });
            await context.SaveChangesAsync();

            // Act
            var readerLoans = await service.GetLoansByReaderAsync(readerA.Id);
            var activeLoans = readerLoans.Where(l => l.ReturnDate == null).ToList();

            // Assert
            Assert.Equal(2, readerLoans.Count);
            Assert.Single(activeLoans);
            Assert.Null(activeLoans[0].ReturnDate);
            Assert.DoesNotContain(activeLoans, l => l.BookId == bookA.Id);
        }

        // X5: Pealkirja muutmine — pärast meetodi käivitamist on raamatu uus pealkiri säilinud.
        [Fact]
        public async Task X5_UpdateTitleAsync_PersistsNewTitle()
        {
            // Arrange
            var service = Svc<IBookServices>();
            var bookA = await service.GetByTitleAsync("Tarkvara testimine");
            Assert.NotNull(bookA);
            const string newTitle = "Tarkvara testimine (2. trükk)";

            // Act
            var updated = await service.UpdateTitleAsync(bookA.Id, newTitle);
            var afterUpdate = await service.GetByIdAsync(bookA.Id);

            // Assert
            Assert.True(updated);
            Assert.NotNull(afterUpdate);
            Assert.Equal(newTitle, afterUpdate.Title);
        }

        // X6: Tagastamine — ReturnDate määratakse ja raamatu IsAvailable muutub true-ks.
        [Fact]
        public async Task X6_ReturnBookAsync_SetsReturnDateAndMakesBookAvailable()
        {
            // Arrange
            var context = Svc<ShopTARpe25Context>();
            var service = Svc<IBookServices>();
            var bookB = await service.GetByTitleAsync("Andmebaaside alused");
            Assert.NotNull(bookB);
            Assert.False(bookB.IsAvailable);

            // Act
            var returned = await service.ReturnBookAsync(bookB.Id);
            var updatedBookB = await service.GetByIdAsync(bookB.Id);
            var loanAfter = await context.Loans.FirstAsync(l => l.BookId == bookB.Id);

            // Assert
            Assert.True(returned);
            Assert.NotNull(updatedBookB);
            Assert.True(updatedBookB.IsAvailable);
            Assert.NotNull(loanAfter.ReturnDate);
        }

        // X7: Lugeja lisamine — lugeja salvestub ja on päringuga leitav.
        [Fact]
        public async Task X7_AddReaderAsync_SavesReaderAndFindsViaGetReadersAsync()
        {
            // Arrange
            var service = Svc<IBookServices>();

            // Act
            var created = await service.AddReaderAsync("Mati Maasikas", "mati.maasikas@example.test");
            var readers = await service.GetReadersAsync();

            // Assert
            Assert.NotNull(created);
            Assert.Contains(readers, r => r.Id == created.Id && r.Email == "mati.maasikas@example.test");
        }

        // X8: Kustutamine — aktiivse laenutusega raamatut ei kustutata;
        // seoseta raamatut saab kustutada rakenduse reegli järgi.
        [Fact]
        public async Task X8_DeleteBookAsync_RejectsActiveLoanBook_DeletesUnlinkedBook()
        {
            // Arrange
            var service = Svc<IBookServices>();
            var bookB = await service.GetByTitleAsync("Andmebaaside alused"); // aktiivse laenutusega
            var bookA = await service.GetByTitleAsync("Tarkvara testimine");     // aktiivse laenutuseta
            Assert.NotNull(bookB);
            Assert.NotNull(bookA);

            // Act & Assert — aktiivse laenutusega raamatut ei kustutata
            var deleteBookBResult = await service.DeleteBookAsync(bookB.Id);
            var stillExistsB = await service.GetByIdAsync(bookB.Id);
            Assert.Equal(DeleteBookResult.HasActiveLoan, deleteBookBResult);
            Assert.NotNull(stillExistsB);

            // Act & Assert — seoseta raamat kustutatakse
            var deleteBookAResult = await service.DeleteBookAsync(bookA.Id);
            var deletedBookA = await service.GetByIdAsync(bookA.Id);
            Assert.Equal(DeleteBookResult.Deleted, deleteBookAResult);
            Assert.Null(deletedBookA);
        }
    }
}