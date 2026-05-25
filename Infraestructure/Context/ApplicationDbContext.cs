using Domain.EntityTypeConfigurations;
using Domain.EntityTypeConfigurations.Books;
using Domain.EntityTypeConfigurations.Recommendations;
using Domain.EntityTypeConfigurations.Reviews;
using Domain.Models.Authors;
using Domain.Models.Books;
using Domain.Models.Categories;
using Domain.Models.Ranking;
using Domain.Models.Recommendations;
using Domain.Models.Reviews;
using Domain.Models.Users;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infraestructure.Context
{
    public class ApplicationDbContext : DbContext
    {

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration<User>(new UserEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration<Review>(new ReviewEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration<BookAuthor>(new BookAuthorEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration<BookCategory>(new BookCategoryEntityTypeConfiguration());
            modelBuilder.ApplyConfiguration<RecommendationRequest>(new RecommendationRequestEntityTypeConfiguration());
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
        }

        //Users
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<UserAchievement> UserAchievements { get; set; }
        public virtual DbSet<UserDetails> UserDetails { get; set; }

        //Authors
        public virtual DbSet<Author> Authors { get; set; }

        //Categories
        public virtual DbSet<Category> Categories { get; set; }

        //Books
        public virtual DbSet<Book> Books { get; set; }
        public virtual DbSet<BookAuthor> BookAuthors { get; set;}
        public virtual DbSet<BookCategory> BookCategories { get; set; }

        //Reviews
        public virtual DbSet<Review> Reviews { get; set; }

        //Recommendations
        public virtual DbSet<RecommendationRequest> RecommendationRequests { get; set; }

        //Season and SeasonRanking
        public virtual DbSet<Season> Seasons { get; set; }
        public virtual DbSet<SeasonRanking> SeasonRankings { get; set; }

    }
}
