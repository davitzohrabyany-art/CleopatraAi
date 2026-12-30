using CleopatraAi.Db.Model;
using Microsoft.EntityFrameworkCore;

namespace CleopatraAi.Db
{
    public class HotelDbContext : DbContext
    {
        public HotelDbContext(
            DbContextOptions<HotelDbContext> options)
            : base(options)
        {
        }
        public DbSet<HotelBooking> HotelBookings { get; set; }

        public DbSet<HotelConversation> ConversationStates
            => Set<HotelConversation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<HotelBooking>()
                .HasKey(h => h.BookingId);



            modelBuilder.Entity<HotelBooking>()
                .Property(x => x.ADR)
                .HasPrecision(10, 2);
            modelBuilder.Entity<HotelConversation>()
                .HasKey(x => x.ConversationId);

            modelBuilder.Entity<HotelConversation>()
                .Property(x => x.Budget)
                .HasPrecision(10, 2);

            modelBuilder.Entity<HotelConversation>()
                .Property(x => x.UpdatedAt)
                .IsRequired();
        }


        

    }
}