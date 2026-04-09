using System;
using ActivityTracker.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

#nullable disable

namespace ActivityTracker.Migrations
{
    [DbContext(typeof(AppDbContext))]
    partial class AppDbContextModelSnapshot : ModelSnapshot
    {
        protected override void BuildModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder.HasAnnotation("ProductVersion", "8.0.0")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            modelBuilder.Entity("ActivityTracker.Models.Entry", b =>
            {
                b.Property<int>("Id").ValueGeneratedOnAdd().HasColumnType("int")
                    .UseIdentityColumn();
                b.Property<string>("Category").IsRequired().HasColumnType("nvarchar(50)");
                b.Property<DateTime>("CreatedAt").HasColumnType("datetime2");
                b.Property<DateOnly>("EntryDate").HasColumnType("date");
                b.Property<string>("ImageUrls").HasMaxLength(4000).HasColumnType("nvarchar(4000)");
                b.Property<string>("Links").HasMaxLength(4000).HasColumnType("nvarchar(4000)");
                b.Property<string>("Note").HasMaxLength(2000).HasColumnType("nvarchar(2000)");
                b.Property<string>("Productivity").HasColumnType("nvarchar(20)");
                b.Property<bool>("ReasonGuests").HasColumnType("bit");
                b.Property<bool>("ReasonHospital").HasColumnType("bit");
                b.Property<bool>("ReasonHousehold").HasColumnType("bit");
                b.Property<bool>("ReasonOther").HasColumnType("bit");
                b.Property<string>("ReasonOtherText").HasMaxLength(500).HasColumnType("nvarchar(500)");
                b.Property<bool>("ReasonUnwell").HasColumnType("bit");
                b.HasKey("Id");
                b.HasIndex("EntryDate");
                b.HasIndex("EntryDate", "Category");
                b.ToTable("Entries");
            });
#pragma warning restore 612, 618
        }
    }
}
