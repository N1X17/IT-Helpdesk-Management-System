using ITHMS.Models;
using Microsoft.EntityFrameworkCore;

namespace ITHMS.Data
{
    public class HelpdeskDbContext : DbContext
    {
        public HelpdeskDbContext(DbContextOptions<HelpdeskDbContext> options)
            : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Ticket> Tickets { get; set; }
        public DbSet<UserAccount> UserAccounts { get; set; }
        public DbSet<TicketComment> TicketComments { get; set; }
        public DbSet<TicketSummary> TicketSummaries { get; set; }


        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .ToTable("Users")
                .HasKey(u => u.UserId);
            
            
            modelBuilder.Entity<Ticket>()
                .ToTable("Tickets")
                .HasKey(t => t.TicketId);

            
            modelBuilder.Entity<UserAccount>()
                .ToTable("UserAccounts")
                .HasKey(a => a.AccountId);
            
            modelBuilder.Entity<UserAccount>()
                .HasOne<User>()
                .WithOne()
                .HasForeignKey<UserAccount>(a => a.UserId)
                .OnDelete(DeleteBehavior.NoAction);

            
            modelBuilder.Entity<TicketComment>()
                .ToTable("TicketComments")
                .HasKey(c => c.CommentId);


            modelBuilder.Entity<Ticket>()
                .HasOne<User>().WithMany()
                .HasForeignKey(t => t.UserId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Ticket>()
                .HasOne<User>().WithMany()
                .HasForeignKey(t => t.AssignedTechnicianId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<TicketComment>()
                .HasOne<Ticket>().WithMany()
                .HasForeignKey(c => c.TicketId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<TicketComment>()
                .HasOne<User>().WithMany()
                .HasForeignKey(c => c.UserId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<TicketSummary>()
                .HasNoKey()
                .ToView("vw_TicketSummary");

        }

    }
}