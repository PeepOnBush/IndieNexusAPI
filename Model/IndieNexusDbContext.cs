using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IndieNexusAPI.Model
{
    public class IndieNexusDbContext : IdentityDbContext<User>
    {
        public IndieNexusDbContext(DbContextOptions<IndieNexusDbContext> options) : base(options) { }

        //public DbSet<Conversation> Conversations { get; set; }
        //public DbSet<ConversationMember> ConversationMembers { get; set; }
        //public DbSet<Message> Messages { get; set; }
        public DbSet<Game> Games { get; set; }
        public DbSet<GameFile> GameFiles { get; set; }
        public DbSet<Download> Downloads { get; set; }
        public DbSet<Review> Reviews { get; set; }
        //public DbSet<Friendship> Friendships { get; set; }
        public DbSet<Category> Categorys { get; set; }
        public DbSet<CategoryDetal> CategoryDetals { get; set; }
        //public DbSet<UserLike> UsersLike { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            //builder.Entity<UserLike>().HasKey(x => new {x.UserId, x.GameId});
            //builder.Entity<UserLike>()
            //    .HasOne<User>()
            //    .WithMany()
            //    .HasForeignKey(x => x.UserId)
            //    .OnDelete(DeleteBehavior.Restrict);
            //builder.Entity<UserLike>()
            //    .HasOne<Game>()
            //    .WithMany()
            //    .HasForeignKey(x => x.GameId)
            //    .OnDelete(DeleteBehavior.Cascade); 

            builder.Entity<CategoryDetal>().HasKey(c => new {c.CategoryId, c.GameId});
            builder.Entity<CategoryDetal>()
                .HasOne<Category>()
                .WithMany()
                .HasForeignKey(c => c.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<CategoryDetal>()
                .HasOne<Game>()
                .WithMany()
                .HasForeignKey(c => c.GameId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Category>().HasKey(ca => ca.CategoryId);
            builder.Entity<Category>().Property(ca => ca.CategoryId).UseIdentityColumn();

            //builder.Entity<Friendship>().HasKey(f => f.FriendshipId);
            //builder.Entity<Friendship>().Property(f => f.FriendshipId).UseIdentityColumn();
            //builder.Entity<Friendship>()
            //    .HasOne<User>()
            //    .WithMany()
            //    .HasForeignKey(f => f.UserId1)
            //    .OnDelete(DeleteBehavior.Restrict);
            //builder.Entity<Friendship>()
            //    .HasOne<User>()
            //    .WithMany()
            //    .HasForeignKey(f => f.UserId2)
            //    .OnDelete(DeleteBehavior.Restrict);

            //builder.Entity<Conversation>().Property(c => c.ConversationID).UseIdentityColumn();

            //builder.Entity<ConversationMember>().HasKey(cm => new { cm.ConversationID, cm.UserId });
            //builder.Entity<ConversationMember>()
            //    .HasOne<Conversation>()
            //    .WithMany()
            //    .HasForeignKey(cm => cm.ConversationID)
            //    .OnDelete(DeleteBehavior.Cascade);
            //builder.Entity<ConversationMember>()
            //    .HasOne<User>()
            //    .WithMany()
            //    .HasForeignKey(cm => cm.UserId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //builder.Entity<Message>().HasKey(m => m.MessageID);
            //builder.Entity<Message>().Property(m => m.MessageID).UseIdentityColumn();
            //builder.Entity<Message>().Property(m => m.Content).HasColumnType("text");
            //builder.Entity<Message>().Property(m => m.Time).HasColumnType("datetime").IsRequired();
            //builder.Entity<Message>()
            //    .HasOne<User>()
            //    .WithMany()
            //    .HasForeignKey(m => m.UserId)
            //    .OnDelete(DeleteBehavior.Cascade);
            //builder.Entity<Message>()
            //    .HasOne<Conversation>()
            //    .WithMany()
            //    .HasForeignKey(m => m.ConversationID)
            //    .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Game>().HasKey(g => g.GameID);
            builder.Entity<Game>().Property(g => g.GameID).UseIdentityColumn();
            builder.Entity<Game>().Property(g => g.Description).HasColumnType("nvarchar(max)");
            builder.Entity<Game>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(g => g.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<GameFile>().HasKey(gf => gf.ID);
            builder.Entity<GameFile>().Property(gf => gf.ID).UseIdentityColumn();
            builder.Entity<GameFile>()
                .HasOne<Game>()
                .WithMany()
                .HasForeignKey(gf => gf.GameID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Download>().HasKey(d => new {d.UserId, d.GameID});
            builder.Entity<Download>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Download>()
                .HasOne<Game>()
                .WithMany()
                .HasForeignKey(d => d.GameID)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Review>().Property(r => r.ID).UseIdentityColumn();
            builder.Entity<Review>().Property(r => r.Comment).HasColumnType("nvarchar(max)");
            builder.Entity<Review>()
                .HasOne<User>()
                .WithMany()
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.Entity<Review>()
                .HasOne<Game>()
                .WithMany()
                .HasForeignKey(r => r.GameID)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }

}
