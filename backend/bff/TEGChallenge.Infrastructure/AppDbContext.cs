using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TEGChallenge.Domain.Entities;

namespace TEGChallenge.Infrastructure
{
    public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Event> Events => Set<Event>();
        public DbSet<Venue> Venues => Set<Venue>();
        public DbSet<SyncCursor> SyncCursors => Set<SyncCursor>();

        protected override void OnModelCreating(ModelBuilder b)
        {
            b.Entity<Venue>(cfg =>
            {
                cfg.HasKey(x => x.Id);
                cfg.Property(x => x.Name).HasMaxLength(256).IsRequired();
                cfg.Property(x => x.Location).HasMaxLength(256).IsRequired();
            });

            b.Entity<Event>(cfg =>
            {
                cfg.HasKey(x => x.Id);
                cfg.Property(x => x.Name).HasMaxLength(512).IsRequired();
                cfg.Property(x => x.Description).HasMaxLength(8000);
                cfg.HasOne(x => x.Venue)
                   .WithMany(v => v.Events)
                   .HasForeignKey(x => x.VenueId)
                   .OnDelete(DeleteBehavior.Restrict);
                cfg.HasIndex(x => new { x.VenueId, x.StartDate });
            });

            b.Entity<SyncCursor>(cfg =>
            {
                cfg.HasKey(x => x.Id);
                cfg.Property(x => x.ETag).HasMaxLength(256);
            });
        }
    }
}
