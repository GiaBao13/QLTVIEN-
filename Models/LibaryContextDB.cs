using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace QLTVIEN.Models
{
    public partial class LibaryContextDB : DbContext
    {
        public LibaryContextDB()
            : base("name=LibaryContextDB")
        {
        }

        public virtual DbSet<SACH> SACHes { get; set; }
        public virtual DbSet<THELOAI> THELOAIs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SACH>()
                .Property(e => e.MaSach)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<SACH>()
                .Property(e => e.MaTheLoai)
                .IsFixedLength()
                .IsUnicode(false);

            modelBuilder.Entity<THELOAI>()
                .Property(e => e.MaTheLoai)
                .IsFixedLength()
                .IsUnicode(false);
        }
    }
}
