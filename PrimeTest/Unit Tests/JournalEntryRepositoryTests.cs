using Microsoft.EntityFrameworkCore;
using PrimeAPI.Application.Service;
using PrimeAPI.Infrasfructure;
using PrimeAPI.Infrastructure.Repositories;

namespace PrimeTest.UnitTests
{
    public class JournalEntryRepositoryTests
    {
        [Fact]
        public async Task SubmitAsync_RejectsInvalidDraftWithoutChangingStatusOrWritingAudit()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            await using var context = new AppDbContext(options);
            var entry = new JournalEntry
            {
                EntryNumber = "JV-2026-0000001",
                Date = DateTime.UtcNow,
                Description = "Unbalanced entry",
                Lines =
                [
                    new JournalEntryLine { AccountId = 1, Debit = 100m },
                    new JournalEntryLine { AccountId = 2, Credit = 75m }
                ]
            };
            context.JournalEntries.Add(entry);
            await context.SaveChangesAsync();

            var repository = new JournalEntryRepository(context);
            var service = new JournalEntryService(repository);

            await Assert.ThrowsAsync<ArgumentException>(() => service.SubmitAsync(entry.Id));

            var savedEntry = await context.JournalEntries
                .AsNoTracking()
                .SingleAsync(saved => saved.Id == entry.Id);
            Assert.Equal(JournalVoucherStatus.Draft, savedEntry.Status);
            Assert.Empty(await context.JournalVoucherAudits.ToListAsync());
        }
    }
}
