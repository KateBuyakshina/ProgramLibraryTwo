using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace LibraryProgram
{
    public partial class LibraryEntity : DbContext
    {
        public LibraryEntity()
            : base("name=LibraryEntity")
        {
        }

        public virtual DbSet<Authors> Authors { get; set; }
        public virtual DbSet<Books> Books { get; set; }
        public virtual DbSet<EventParticipants> EventParticipants { get; set; }
        public virtual DbSet<Events> Events { get; set; }
        public virtual DbSet<Genres> Genres { get; set; }
        public virtual DbSet<Loans> Loans { get; set; }
        public virtual DbSet<Reservations> Reservations { get; set; }
        public virtual DbSet<Reviews> Reviews { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }
        public virtual DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Books>()
                .HasMany(e => e.Loans)
                .WithOptional(e => e.Books)
                .HasForeignKey(e => e.bookId);

            modelBuilder.Entity<Books>()
                .HasMany(e => e.Reservations)
                .WithOptional(e => e.Books)
                .HasForeignKey(e => e.bookId);

            modelBuilder.Entity<Books>()
                .HasMany(e => e.Reviews)
                .WithOptional(e => e.Books)
                .HasForeignKey(e => e.bookId);

            modelBuilder.Entity<Events>()
                .HasMany(e => e.EventParticipants)
                .WithOptional(e => e.Events)
                .HasForeignKey(e => e.eventId);

            modelBuilder.Entity<Genres>()
                .HasMany(e => e.Books)
                .WithOptional(e => e.Genres)
                .HasForeignKey(e => e.genreId);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.EventParticipants)
                .WithOptional(e => e.Users)
                .HasForeignKey(e => e.userId);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.Loans)
                .WithOptional(e => e.Users)
                .HasForeignKey(e => e.userId);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.Reservations)
                .WithOptional(e => e.Users)
                .HasForeignKey(e => e.userId);

            modelBuilder.Entity<Users>()
                .HasMany(e => e.Reviews)
                .WithOptional(e => e.Users)
                .HasForeignKey(e => e.userId);
        }
    }
}
