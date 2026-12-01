using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ChatRoom.Data
{
    public class ApplicationDbContext : IdentityDbContext<ChatUser>
    {
        private readonly bool seedDb;

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, bool seedDb = true)
            : base(options)
        {
            this.seedDb = seedDb;
        }

        public DbSet<ChatRoom> ChatRooms { get; set; } = null!;

        public DbSet<Message> Messages { get; set; } = null!;

        public DbSet<ChatRoomUser> ChatRoomsUsers { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<ChatRoomUser>()
                .HasKey(member => new { member.ChatRoomId, member.ChatUserId });

            builder.Entity<ChatRoomUser>()
                .HasOne<ChatRoom>()
                .WithMany(room => room.Members)
                .HasForeignKey(member => member.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ChatRoomUser>()
                .HasOne(member => member.ChatUser)
                .WithMany(user => user.IsMemberOf)
                .HasForeignKey(member => member.ChatUserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<ChatRoom>()
                .HasOne(room => room.Owner)
                .WithMany(user => user.IsOwnerOf)
                .HasForeignKey(room => room.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Message>()
                .HasOne(message => message.ChatRoom)
                .WithMany(room => room.Messages)
                .HasForeignKey(message => message.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            if (this.seedDb)
            {
                ChatRoomSeed.SeedDatabase(builder);
            }
        }
    }
}