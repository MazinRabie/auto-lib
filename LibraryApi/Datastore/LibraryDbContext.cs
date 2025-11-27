using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Datastore
{

      public class LibraryDbContext : DbContext
      {
            public LibraryDbContext(DbContextOptions<LibraryDbContext> options)
                : base(options)
            {
            }

            public DbSet<User> Users { get; set; }
            public DbSet<Book> Books { get; set; }
            public DbSet<BorrowSession> BorrowSessions { get; set; }
            public DbSet<BorrowedBook> BorrowedBooks { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {

                  modelBuilder.Entity<User>(entity =>
                  {
                        entity.HasKey(u => u.UserId);

                        entity.Property(u => u.CardUid)
                        .IsRequired();

                        entity.HasIndex(u => u.CardUid)
                        .IsUnique();


                        entity.HasMany(u => u.BorrowSessions)
                        .WithOne(bs => bs.User)
                        .HasForeignKey(bs => bs.UserId)
                        .OnDelete(DeleteBehavior.Cascade);
                  });


                  modelBuilder.Entity<Book>(entity =>
                  {
                        entity.HasKey(b => b.BookId);

                        entity.Property(b => b.RfidTag)
                        .IsRequired();

                        entity.HasIndex(b => b.RfidTag)
                        .IsUnique();

                        entity.HasMany(b => b.BorrowedBooks)
                        .WithOne(bb => bb.Book)
                        .HasForeignKey(bb => bb.BookId)
                        .OnDelete(DeleteBehavior.Restrict);
                  });

                  modelBuilder.Entity<BorrowSession>(entity =>
                  {
                        entity.HasKey(bs => bs.BorrowSessionId);

                        entity.HasOne(bs => bs.User)
                        .WithMany(u => u.BorrowSessions)
                        .HasForeignKey(bs => bs.UserId)
                        .OnDelete(DeleteBehavior.Cascade);

                        entity.HasMany(bs => bs.BorrowedBooks)
                        .WithOne(bb => bb.BorrowSession)
                        .HasForeignKey(bb => bb.BorrowSessionId)
                        .OnDelete(DeleteBehavior.Cascade);
                  });


                  modelBuilder.Entity<BorrowedBook>(entity =>
                  {
                        entity.HasKey(bb => bb.BorrowedBookId);

                        entity.HasOne(bb => bb.BorrowSession)
                        .WithMany(bs => bs.BorrowedBooks)
                        .HasForeignKey(bb => bb.BorrowSessionId)
                        .OnDelete(DeleteBehavior.Cascade);

                        entity.HasOne(bb => bb.Book)
                        .WithMany(b => b.BorrowedBooks)
                        .HasForeignKey(bb => bb.BookId)
                        .OnDelete(DeleteBehavior.Cascade);
                  });
            }

      }
}

