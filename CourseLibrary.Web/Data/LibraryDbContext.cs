using CourseLibrary.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseLibrary.Web.Data;

public class LibraryDbContext : DbContext
{
    public LibraryDbContext(
        DbContextOptions<LibraryDbContext> options)
        : base(options)
    {
    }

    public DbSet<Author> Authors => Set<Author>();

    public DbSet<Book> Books => Set<Book>();

    public DbSet<Borrowing> Borrowings => Set<Borrowing>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Author>()
            .HasMany(a => a.Books)
            .WithOne(b => b.Author)
            .HasForeignKey(b => b.AuthorId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Book>()
            .HasMany(b => b.Borrowings)
            .WithOne(br => br.Book)
            .HasForeignKey(br => br.BookId)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Author>().HasData(
            new Author
            {
                Id = 1,
                FirstName = "George",
                LastName = "Orwell"
            },
            new Author
            {
                Id = 2,
                FirstName = "J.R.R.",
                LastName = "Tolkien"
            },
            new Author
            {
                Id = 3,
                FirstName = "Agatha",
                LastName = "Christie"
            }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book
            {
                Id = 1,
                Title = "1984",
                Isbn = "9780451524935",
                PublishedYear = 1949,
                AuthorId = 1
            },
            new Book
            {
                Id = 2,
                Title = "Animal Farm",
                Isbn = "9780451526342",
                PublishedYear = 1945,
                AuthorId = 1
            },
            new Book
            {
                Id = 3,
                Title = "The Hobbit",
                Isbn = "9780547928227",
                PublishedYear = 1937,
                AuthorId = 2
            },
            new Book
            {
                Id = 4,
                Title = "The Fellowship of the Ring",
                Isbn = "9780547928210",
                PublishedYear = 1954,
                AuthorId = 2
            },
            new Book
            {
                Id = 5,
                Title = "Murder on the Orient Express",
                Isbn = "9780062693662",
                PublishedYear = 1934,
                AuthorId = 3
            }
        );
    }
}
