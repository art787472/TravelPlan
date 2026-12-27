using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace 旅遊景點規劃.Entities
{
    public partial class DatabaseContext : DbContext
    {
        public DatabaseContext()
            : base("name=DatabaseContext")
        {
        }

        public virtual DbSet<Place> Place { get; set; }
        public virtual DbSet<PlaceSavedList_Map> PlaceSavedList_Map { get; set; }
        public virtual DbSet<SavedList> SavedList { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Place>()
                .Property(e => e.id)
                .IsUnicode(false);

            modelBuilder.Entity<Place>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<Place>()
                .Property(e => e.picture)
                .IsUnicode(false);

            modelBuilder.Entity<Place>()
                .Property(e => e.placeId)
                .IsUnicode(false);

            modelBuilder.Entity<PlaceSavedList_Map>()
                .Property(e => e.plceId)
                .IsUnicode(false);

            modelBuilder.Entity<SavedList>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<SavedList>()
                .Property(e => e.icon)
                .IsUnicode(false);

            modelBuilder.Entity<SavedList>()
                .HasMany(e => e.PlaceSavedList_Map)
                .WithRequired(e => e.SavedList)
                .WillCascadeOnDelete(false);
        }
    }
}
