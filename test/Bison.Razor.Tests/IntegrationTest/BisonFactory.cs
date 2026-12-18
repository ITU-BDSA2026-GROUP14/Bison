using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Bison.Core.Models;
using Bison.Infrastructure.Data;

public class BisonFactory : WebApplicationFactory<Program>
{
    private string DbPath { get; } = Path.Combine(Path.GetTempPath(), "bison-razor-integration-test.db");

    public BisonFactory()
    {
        File.Delete(DbPath);

        var options = new DbContextOptionsBuilder<BisonDBContext>()
            .UseSqlite($"Data Source={DbPath}")
            .Options;

        using (var context = new BisonDBContext(options))
        {
            // Let EF Core create the tables from the model, then insert known test data.
            context.Database.EnsureCreated();

            var epoch = new DateTime(1970, 1, 1, 0, 0, 0);
            var taxon = new Taxon { TaxonId = 1, dwc_TaxonID = "test-taxon", VernacularName = "Hejre" };

            var petra = new Author { Id = "1", UserName = "Petra", Email = "petra@gmail.com" };
            var anton = new Author { Id = "2", UserName = "Anton", Email = "anton@gmail.com" };
            var sigurd = new Author { Id = "3", UserName = "Sigurd", Email = "sigurd@gmail.com" };

            var heron = new Observation { PostId = 1, Author = petra, Taxon = taxon, Text = "A heron", TimeStamp = epoch };
            var bear = new Observation { PostId = 2, Author = anton, Taxon = taxon, Text = "A bear", TimeStamp = epoch };
            var pigeon = new Observation { PostId = 3, Author = anton, Taxon = taxon, Text = "A pigeon", TimeStamp = epoch };

            var heronComment = new Comment { PostId = 4, Author = anton, Observation = heron, Text = "Great spot on the heron!", TimeStamp = epoch };
            var bearComment = new Comment { PostId = 5, Author = sigurd, Observation = bear, Text = "Nice bear photo", TimeStamp = epoch };
            var bearProposal = new Proposal { PostId = 6, Author = sigurd, Observation = bear, Taxon = taxon, Text = "Brown bear", TimeStamp = new DateTime(2023, 8, 1, 7, 0, 0) };

            context.Taxons.Add(taxon);
            context.Authors.AddRange(petra, anton, sigurd);
            context.Posts.AddRange(heron, bear, pigeon, heronComment, bearComment, bearProposal);
            context.SaveChanges();
        }
        SqliteConnection.ClearAllPools(); // release the file so the app can open it cleanly

        // The app seeds only when the database is empty, so it keeps this test data.
        Environment.SetEnvironmentVariable("BISONDBPATH", DbPath);
        Environment.SetEnvironmentVariable("Authentication__GitHub__ClientId", "test-client-id");
        Environment.SetEnvironmentVariable("Authentication__GitHub__ClientSecret", "test-client-secret");
    }
}
