using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace EatMapBackend.Models;

public static class EatMapV2ContextExtensions
{
    public static void ConfigureReservationSystem(this ModelBuilder modelBuilder)
    {
        // Configure ReservationNew entity
        modelBuilder.Entity<ReservationNew>(entity =>
        {
            entity.ToTable("ReservationNew");
            entity.HasKey(e => e.Id);
            
            // Add indexes for better performance
            entity.HasIndex(e => e.MemberId).HasDatabaseName("IX_ReservationNew_MemberId");
            entity.HasIndex(e => e.RestaurantId).HasDatabaseName("IX_ReservationNew_RestaurantId");
            entity.HasIndex(e => e.ReservationTime).HasDatabaseName("IX_ReservationNew_ReservationTime");
            entity.HasIndex(e => e.Status).HasDatabaseName("IX_ReservationNew_Status");
            entity.HasIndex(e => new { e.RestaurantId, e.ReservationTime }).HasDatabaseName("IX_ReservationNew_Restaurant_Time");
            
            // Configure relationships
            entity.HasOne(d => d.Member)
                .WithMany()
                .HasForeignKey(d => d.MemberId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(d => d.Restaurant)
                .WithMany()
                .HasForeignKey(d => d.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);

            // Ignore the problematic navigation property that creates the phantom FK
            entity.Ignore(e => e.Payments);
        });
        
        // Configure TimeSlot entity
        modelBuilder.Entity<TimeSlot>(entity =>
        {
            entity.ToTable("TimeSlot");
            entity.HasKey(e => e.Id);
            
            // Add indexes for better performance
            entity.HasIndex(e => e.RestaurantId).HasDatabaseName("IX_TimeSlot_RestaurantId");
            entity.HasIndex(e => e.StartTime).HasDatabaseName("IX_TimeSlot_StartTime");
            entity.HasIndex(e => e.IsActive).HasDatabaseName("IX_TimeSlot_IsActive");
            entity.HasIndex(e => new { e.RestaurantId, e.StartTime }).HasDatabaseName("IX_TimeSlot_Restaurant_StartTime");
            
            // Configure relationships
            entity.HasOne(d => d.Restaurant)
                .WithMany()
                .HasForeignKey(d => d.RestaurantId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        
        // Configure Payment entity
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.ToTable("Payment");
            entity.HasKey(e => e.Id);
            
            // Add indexes for better performance
            entity.HasIndex(e => e.ReservationId).HasDatabaseName("IX_Payment_ReservationId");
            entity.HasIndex(e => e.TransactionId).HasDatabaseName("IX_Payment_TransactionId");
            entity.HasIndex(e => e.Status).HasDatabaseName("IX_Payment_Status");
            entity.HasIndex(e => e.Type).HasDatabaseName("IX_Payment_Type");
            
            // Configure relationships
            entity.HasOne(d => d.Reservation)
                .WithMany(p => p.Payments)
                .HasForeignKey(d => d.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        
        // Configure NotificationNew entity
        modelBuilder.Entity<NotificationNew>(entity =>
        {
            entity.ToTable("NotificationNew");
            entity.HasKey(e => e.Id);
            
            // Add indexes for better performance
            entity.HasIndex(e => e.UserId).HasDatabaseName("IX_NotificationNew_UserId");
            entity.HasIndex(e => e.Status).HasDatabaseName("IX_NotificationNew_Status");
            entity.HasIndex(e => e.Type).HasDatabaseName("IX_NotificationNew_Type");
            entity.HasIndex(e => e.ReservationId).HasDatabaseName("IX_NotificationNew_ReservationId");
            
            // Configure relationships
            entity.HasOne(d => d.User)
                .WithMany()
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);
                
            entity.HasOne(d => d.Reservation)
                .WithMany(p => p.Notifications)
                .HasForeignKey(d => d.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }


}