using ConfidentVotesAPI.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
namespace ConfidentVotesAPI{
   public class AppRole : IdentityRole<Guid> { }
   public  class ConfidentVotesDbContext : IdentityDbContext<AppUser, AppRole, Guid>
    {   
        public ConfidentVotesDbContext(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("PsqlDatabase");
        }
        public  DbSet<Vote> Votes {get; set;}
        public  DbSet<Election> Elections {get; set;}
        public  DbSet<Option> Options {get; set;}
        public  DbSet<Voter> Voters {get; set;}
        public DbSet<Question> Questions {get; set;}
        public DbSet<Response> Responses {get; set;}
        private readonly string? _connectionString;
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            base.OnConfiguring(optionsBuilder);
            
            optionsBuilder
                    .UseNpgsql($"{_connectionString}")
                    .UseSnakeCaseNamingConvention();

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Vote>( entity =>
            { 
                // enforce vote uniqueness in election
               entity.HasIndex(e => new {e.OptionId, e.VoterId})
                     .IsUnique();
            }
            );
            // AppUser <--> election  and AppUser <--> vote  relationships
            modelBuilder.Entity<AppUser>( entity =>
            {
                entity
                    .HasMany(e => e.RelatedVoters)
                    .WithOne(e => e.AppUser);
                entity
                    .HasMany(e => e.InitiatedElections)
                    .WithOne(e => e.Initiator);
                entity // enforce email unicity
                    .HasIndex(u => u.NormalizedEmail)
                    .IsUnique();
            }
            );
            // Option <--> vote and Option <--> election relationships
            modelBuilder.Entity<Option>( entity =>
            {
                entity
                    .HasMany(e => e.Votes)
                    .WithOne(e => e.Option);
                entity
                    .HasOne(e => e.Election)
                    .WithMany(e => e.Options);
                entity
                // enforce option title uniqueness in an election (election can't have same two or more titles )
                    .HasIndex(e => new{e.ElectionId, e.Title})
                    .IsUnique();
            }
            );
            modelBuilder.Entity<Voter>( entity =>
            {
                entity
                    .HasOne(e => e.Election)
                    .WithMany(e => e.Voters);
                entity
                // enforce voter uniqueness in an election
                    .HasIndex(e => new{e.AppUserId, e.ElectionId})
                    .IsUnique();
                entity
                    .HasOne(e => e.Vote)
                    .WithOne(e => e.Voter)
                    .HasForeignKey<Vote>(e => e.VoterId);
                entity
                    .HasMany(e => e.Responses)
                    .WithOne(e => e.Auther);
            });
            modelBuilder.Entity<Question>( entity =>
            {
                entity
                    .HasOne(e => e.Election)
                    .WithMany(e => e.Questions);
                entity
                // enforce question title uniqueness in an election
                    .HasIndex(e => new{e.ElectionId, e.Title})
                    .IsUnique();
                entity
                    .HasMany(e => e.Responses)
                    .WithOne(e => e.Question);
            }
            );
        }

    }
}