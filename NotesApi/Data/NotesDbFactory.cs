using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace NotesApi.Data
{
    public class NotesDbContextFactory : IDesignTimeDbContextFactory<NotesDbContext>
    {
        public NotesDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<NotesDbContext>();
            optionsBuilder.UseSqlite("Data Source=notes.db"); // misma cadena que en Program.cs

            return new NotesDbContext(optionsBuilder.Options);
        }
    }
}
