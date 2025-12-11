// ===========================================================================
// File: Data/AppDbContext.cs
// Purpose: Entity Framework Core DbContext for LUMS Accommodation System
// ===========================================================================

using Microsoft.EntityFrameworkCore;
using WebApplication1.Data.Models;

namespace WebApplication1.Data
{
    /// <summary>
    /// Main database context for LUMS Accommodation Management System
    /// This class manages all database operations through Entity Framework
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // ====================================================================
        // CORE ENTITY TABLES (DbSets)
        // ====================================================================
        
        /// <summary>
        /// Students table - stores all student information
        /// </summary>
        public DbSet<Student> Students { get; set; }

        /// <summary>
        /// Hostels table - stores hostel information
        /// </summary>
        public DbSet<Hostel> Hostels { get; set; }

        /// <summary>
        /// Rooms table - stores room details within hostels
        /// </summary>
        public DbSet<Room> Rooms { get; set; }

        /// <summary>
        /// Wardens table - stores warden information
        /// </summary>
        public DbSet<Warden> Wardens { get; set; }

        /// <summary>
        /// Semesters table - stores academic semester information
        /// </summary>
        public DbSet<Semester> Semesters { get; set; }

        /// <summary>
        /// Accommodation Applications - stores student applications for accommodation
        /// </summary>
        public DbSet<AccommodationApplication> AccommodationApplications { get; set; }

        /// <summary>
        /// Room Allocations - stores room assignment details
        /// </summary>
        public DbSet<RoomAllocation> RoomAllocations { get; set; }

        /// <summary>
        /// Payments - stores payment transactions
        /// </summary>
        public DbSet<Payment> Payments { get; set; }

        /// <summary>
        /// Complaints - stores student complaints
        /// </summary>
        public DbSet<Complaint> Complaints { get; set; }

        /// <summary>
        /// Fee Structures - stores fee information by semester and room type
        /// </summary>
        public DbSet<FeeStructure> FeeStructures { get; set; }

        /// <summary>
        /// Roommate Preferences - stores roommate selection preferences
        /// </summary>
        public DbSet<RoommatePreference> RoommatePreferences { get; set; }

        /// <summary>
        /// Warden Hostel Assignments - stores warden-to-hostel assignments
        /// </summary>
        public DbSet<WardenHostelAssignment> WardenHostelAssignments { get; set; }

        // ====================================================================
        // VIEWS (Read-only DbSets for SQL Views)
        // ====================================================================

        /// <summary>
        /// View: Pending payments summary
        /// </summary>
        public DbSet<PendingPaymentsSummaryView> PendingPaymentsSummaries { get; set; }

        /// <summary>
        /// View: Student application status
        /// </summary>
        public DbSet<StudentApplicationStatusView> StudentApplicationStatuses { get; set; }

        /// <summary>
        /// View: Pending complaints
        /// </summary>
        public DbSet<PendingComplaintsView> PendingComplaints { get; set; }

        /// <summary>
        /// View: Warden performance metrics
        /// </summary>
        public DbSet<WardenPerformanceView> WardenPerformance { get; set; }

        /// <summary>
        /// View: Room availability dashboard
        /// </summary>
        public DbSet<RoomAvailabilityView> RoomAvailability { get; set; }

        /// <summary>
        /// View: Hostel occupancy report
        /// </summary>
        public DbSet<HostelOccupancyView> HostelOccupancy { get; set; }

        /// <summary>
        /// View: Semester revenue report
        /// </summary>
        public DbSet<SemesterRevenueView> SemesterRevenue { get; set; }

        // ====================================================================
        // MODEL CONFIGURATION (Maps C# classes to SQL Server tables)
        // ====================================================================

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ================================================================
            // STUDENT TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("STUDENT");
                entity.HasKey(e => e.StudentId);
                
                // Column mappings (C# property → SQL column)
                entity.Property(e => e.StudentId).HasColumnName("student_id");
                entity.Property(e => e.StudentName).HasColumnName("student_name").HasMaxLength(100).IsRequired();
                entity.Property(e => e.RollNumber).HasColumnName("roll_number").HasMaxLength(20).IsRequired();
                entity.Property(e => e.PhoneNumber).HasColumnName("phone_number").HasMaxLength(20);
                entity.Property(e => e.Program).HasColumnName("program").HasMaxLength(100);
                entity.Property(e => e.AcademicYear).HasColumnName("academic_year").HasMaxLength(10);
                entity.Property(e => e.Gender).HasColumnName("gender").HasMaxLength(10);
                entity.Property(e => e.RegistrationDate).HasColumnName("registration_date");
                entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50);

                // Indexes
                entity.HasIndex(e => e.RollNumber).IsUnique();
                entity.HasIndex(e => new { e.Status, e.Program }).HasDatabaseName("IX_Student_Status_Program");
            });

            // ================================================================
            // HOSTEL TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<Hostel>(entity =>
            {
                entity.ToTable("HOSTEL");
                entity.HasKey(e => e.HostelId);
                
                entity.Property(e => e.HostelId).HasColumnName("hostel_id");
                entity.Property(e => e.HostelName).HasColumnName("hostel_name").HasMaxLength(100).IsRequired();
                entity.Property(e => e.HostelGender).HasColumnName("hostel_gender").HasMaxLength(5).IsRequired();
                entity.Property(e => e.TotalFloors).HasColumnName("total_floors");
                entity.Property(e => e.FloorCapacity).HasColumnName("floor_capacity");

                entity.HasIndex(e => e.HostelName).IsUnique();
            });

            // ================================================================
            // ROOM TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<Room>(entity =>
            {
                entity.ToTable("ROOM");
                entity.HasKey(e => e.RoomId);
                
                entity.Property(e => e.RoomId).HasColumnName("room_id");
                entity.Property(e => e.HostelId).HasColumnName("hostel_id");
                entity.Property(e => e.RoomNumber).HasColumnName("room_number").HasMaxLength(20).IsRequired();
                entity.Property(e => e.FloorNumber).HasColumnName("floor_number");
                entity.Property(e => e.WingName).HasColumnName("wing_name").HasMaxLength(50);
                entity.Property(e => e.RoomType).HasColumnName("room_type").HasMaxLength(50);
                entity.Property(e => e.Capacity).HasColumnName("capacity");
                entity.Property(e => e.CurrentOccupancy).HasColumnName("current_occupancy");
                entity.Property(e => e.AvailabilityStatus).HasColumnName("availability_status").HasMaxLength(50);

                // Foreign Key Relationship
                entity.HasOne(r => r.Hostel)
                    .WithMany(h => h.Rooms)
                    .HasForeignKey(r => r.HostelId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Composite unique constraint
                entity.HasIndex(e => new { e.HostelId, e.RoomNumber }).IsUnique();
            });

            // ================================================================
            // WARDEN TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<Warden>(entity =>
            {
                entity.ToTable("WARDEN");
                entity.HasKey(e => e.WardenId);
                
                entity.Property(e => e.WardenId).HasColumnName("warden_id");
                entity.Property(e => e.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Email).HasColumnName("email").HasMaxLength(100).IsRequired();
                entity.Property(e => e.Phone).HasColumnName("phone").HasMaxLength(20);
                entity.Property(e => e.JoiningDate).HasColumnName("joining_date");
                entity.Property(e => e.EmploymentStatus).HasColumnName("employment_status").HasMaxLength(50);

                entity.HasIndex(e => e.Email).IsUnique();
            });

            // ================================================================
            // SEMESTER TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<Semester>(entity =>
            {
                entity.ToTable("SEMESTER");
                entity.HasKey(e => e.SemesterId);
                
                entity.Property(e => e.SemesterId).HasColumnName("semester_id");
                entity.Property(e => e.SemesterName).HasColumnName("semester_name").HasMaxLength(50).IsRequired();
                entity.Property(e => e.AcademicYear).HasColumnName("academic_year");
                entity.Property(e => e.StartDate).HasColumnName("start_date");
                entity.Property(e => e.EndDate).HasColumnName("end_date");
                entity.Property(e => e.SemesterStatus).HasColumnName("semester_status").HasMaxLength(50);

                entity.HasIndex(e => e.SemesterName).IsUnique();
            });

            // ================================================================
            // ACCOMMODATION APPLICATION TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<AccommodationApplication>(entity =>
            {
                entity.ToTable("ACCOMMODATION_APPLICATION");
                entity.HasKey(e => e.ApplicationId);
                
                entity.Property(e => e.ApplicationId).HasColumnName("application_id");
                entity.Property(e => e.StudentId).HasColumnName("student_id");
                entity.Property(e => e.SemesterId).HasColumnName("semester_id");
                entity.Property(e => e.PreferredRoomType).HasColumnName("preferred_room_type").HasMaxLength(50);
                entity.Property(e => e.ApplicationDate).HasColumnName("application_date");
                entity.Property(e => e.ApplicationStatus).HasColumnName("application_status").HasMaxLength(50);
                entity.Property(e => e.RejectionReason).HasColumnName("rejection_reason").HasMaxLength(255);

                // Foreign Keys
                entity.HasOne(a => a.Student)
                    .WithMany(s => s.Applications)
                    .HasForeignKey(a => a.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Semester)
                    .WithMany(sem => sem.Applications)
                    .HasForeignKey(a => a.SemesterId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Unique constraint
                entity.HasIndex(e => new { e.StudentId, e.SemesterId }).IsUnique();
                entity.HasIndex(e => new { e.ApplicationDate, e.ApplicationStatus, e.SemesterId })
                    .HasDatabaseName("IX_Application_Dates_Status");
            });

            // ================================================================
            // ROOM ALLOCATION TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<RoomAllocation>(entity =>
            {
                entity.ToTable("ROOM_ALLOCATION");
                entity.HasKey(e => e.AllocationId);
                
                entity.Property(e => e.AllocationId).HasColumnName("allocation_id");
                entity.Property(e => e.StudentId).HasColumnName("student_id");
                entity.Property(e => e.RoomId).HasColumnName("room_id");
                entity.Property(e => e.SemesterId).HasColumnName("semester_id");
                entity.Property(e => e.BedPosition).HasColumnName("bed_position").HasMaxLength(50);
                entity.Property(e => e.AllocationDate).HasColumnName("allocation_date");
                entity.Property(e => e.CheckInDate).HasColumnName("check_in_date");
                entity.Property(e => e.CheckOutDate).HasColumnName("check_out_date");
                entity.Property(e => e.AllocationStatus).HasColumnName("allocation_status").HasMaxLength(50);

                // Foreign Keys
                entity.HasOne(a => a.Student)
                    .WithMany(s => s.Allocations)
                    .HasForeignKey(a => a.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Room)
                    .WithMany(r => r.Allocations)
                    .HasForeignKey(a => a.RoomId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Semester)
                    .WithMany(sem => sem.Allocations)
                    .HasForeignKey(a => a.SemesterId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Indexes
                entity.HasIndex(e => new { e.RoomId, e.SemesterId })
                    .HasDatabaseName("IX_RoomAllocation_Room_Semester");
                entity.HasIndex(e => new { e.StudentId, e.SemesterId })
                    .HasDatabaseName("IX_RA_StudentSemester");
            });

            // ================================================================
            // PAYMENT TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.ToTable("PAYMENT");
                entity.HasKey(e => e.PaymentId);
                
                entity.Property(e => e.PaymentId).HasColumnName("payment_id");
                entity.Property(e => e.StudentId).HasColumnName("student_id");
                entity.Property(e => e.AllocationId).HasColumnName("allocation_id");
                entity.Property(e => e.Amount).HasColumnName("amount");
                entity.Property(e => e.DueDate).HasColumnName("due_date");
                entity.Property(e => e.PaymentStatus).HasColumnName("payment_status").HasMaxLength(50);
                entity.Property(e => e.ReceiptNumber).HasColumnName("receipt_number").HasMaxLength(100);

                // Foreign Keys
                entity.HasOne(p => p.Student)
                    .WithMany(s => s.Payments)
                    .HasForeignKey(p => p.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Allocation)
                    .WithMany(a => a.Payments)
                    .HasForeignKey(p => p.AllocationId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Indexes
                entity.HasIndex(e => new { e.AllocationId, e.DueDate })
                    .HasDatabaseName("IXF_PAYMENT_Overdue")
                    .HasFilter("[payment_status] IN ('Due', 'Unpaid') AND [due_date] < GETDATE()");
            });

            // ================================================================
            // COMPLAINT TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<Complaint>(entity =>
            {
                entity.ToTable("COMPLAINT");
                entity.HasKey(e => e.ComplaintId);
                
                entity.Property(e => e.ComplaintId).HasColumnName("complaint_id");
                entity.Property(e => e.StudentId).HasColumnName("student_id");
                entity.Property(e => e.RoomId).HasColumnName("room_id");
                entity.Property(e => e.HostelId).HasColumnName("hostel_id");
                entity.Property(e => e.ComplaintCategory).HasColumnName("complaint_category").HasMaxLength(100);
                entity.Property(e => e.ComplaintType).HasColumnName("complaint_type").HasMaxLength(100);
                entity.Property(e => e.Description).HasColumnName("description").HasColumnType("TEXT");
                entity.Property(e => e.SubmissionDate).HasColumnName("submission_date");
                entity.Property(e => e.ResolutionDate).HasColumnName("resolution_date");
                entity.Property(e => e.Status).HasColumnName("status").HasMaxLength(50);

                // Foreign Keys
                entity.HasOne(c => c.Student)
                    .WithMany(s => s.Complaints)
                    .HasForeignKey(c => c.StudentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Room)
                    .WithMany(r => r.Complaints)
                    .HasForeignKey(c => c.RoomId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(c => c.Hostel)
                    .WithMany(h => h.Complaints)
                    .HasForeignKey(c => c.HostelId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Index
                entity.HasIndex(e => new { e.ComplaintCategory, e.Status })
                    .HasDatabaseName("IX_Complaint_Category_Status")
                    .IncludeProperties(e => new { e.ComplaintId, e.SubmissionDate, e.HostelId, e.StudentId, e.RoomId });
            });

            // ================================================================
            // FEE STRUCTURE TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<FeeStructure>(entity =>
            {
                entity.ToTable("FEE_STRUCTURE");
                entity.HasKey(e => e.FeeId);
                
                entity.Property(e => e.FeeId).HasColumnName("fee_id");
                entity.Property(e => e.SemesterId).HasColumnName("semester_id");
                entity.Property(e => e.RoomType).HasColumnName("room_type").HasMaxLength(50).IsRequired();
                entity.Property(e => e.FeeAmount).HasColumnName("fee_amount");

                // Foreign Key
                entity.HasOne(f => f.Semester)
                    .WithMany(sem => sem.FeeStructures)
                    .HasForeignKey(f => f.SemesterId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Unique constraint
                entity.HasIndex(e => new { e.SemesterId, e.RoomType }).IsUnique();
            });

            // ================================================================
            // ROOMMATE PREFERENCE TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<RoommatePreference>(entity =>
            {
                entity.ToTable("ROOMMATE_PREFERENCE");
                entity.HasKey(e => e.PreferenceId);
                
                entity.Property(e => e.PreferenceId).HasColumnName("preference_id");
                entity.Property(e => e.ApplicationId).HasColumnName("application_id");
                entity.Property(e => e.PreferredRoommateId).HasColumnName("preferred_roommate_id");
                entity.Property(e => e.PreferenceOrder).HasColumnName("preference_order");

                // Foreign Keys
                entity.HasOne(rp => rp.Application)
                    .WithMany(a => a.RoommatePreferences)
                    .HasForeignKey(rp => rp.ApplicationId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(rp => rp.PreferredRoommate)
                    .WithMany()
                    .HasForeignKey(rp => rp.PreferredRoommateId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Unique constraint
                entity.HasIndex(e => new { e.ApplicationId, e.PreferredRoommateId }).IsUnique();
            });

            // ================================================================
            // WARDEN HOSTEL ASSIGNMENT TABLE CONFIGURATION
            // ================================================================
            modelBuilder.Entity<WardenHostelAssignment>(entity =>
            {
                entity.ToTable("WARDEN_HOSTEL_ASSIGNMENT");
                entity.HasKey(e => e.AssignmentId);
                
                entity.Property(e => e.AssignmentId).HasColumnName("assignment_id");
                entity.Property(e => e.WardenId).HasColumnName("warden_id");
                entity.Property(e => e.HostelId).HasColumnName("hostel_id");
                entity.Property(e => e.AssignmentStartDate).HasColumnName("assignment_start_date");
                entity.Property(e => e.AssignmentEndDate).HasColumnName("assignment_end_date");
                entity.Property(e => e.AssignmentStatus).HasColumnName("assignment_status").HasMaxLength(50);

                // Foreign Keys
                entity.HasOne(w => w.Warden)
                    .WithMany(wd => wd.HostelAssignments)
                    .HasForeignKey(w => w.WardenId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(w => w.Hostel)
                    .WithMany(h => h.WardenAssignments)
                    .HasForeignKey(w => w.HostelId)
                    .OnDelete(DeleteBehavior.Restrict);

                // Unique constraint
                entity.HasIndex(e => new { e.HostelId, e.AssignmentStartDate }).IsUnique();
            });

            // ================================================================
            // VIEWS CONFIGURATION (Read-Only)
            // ================================================================

            // Pending Payments Summary View
            modelBuilder.Entity<PendingPaymentsSummaryView>(entity =>
            {
                entity.ToView("vw_PendingPaymentsSummary");
                entity.HasNoKey();
            });

            // Student Application Status View
            modelBuilder.Entity<StudentApplicationStatusView>(entity =>
            {
                entity.ToView("vw_StudentApplicationStatus");
                entity.HasNoKey();
            });

            // Pending Complaints View
            modelBuilder.Entity<PendingComplaintsView>(entity =>
            {
                entity.ToView("VW_PendingComplaints");
                entity.HasNoKey();
            });

            // Warden Performance View
            modelBuilder.Entity<WardenPerformanceView>(entity =>
            {
                entity.ToView("vw_WardenPerformance");
                entity.HasNoKey();
            });

            // Room Availability View
            modelBuilder.Entity<RoomAvailabilityView>(entity =>
            {
                entity.ToView("vw_RoomAvailabilityDashboard");
                entity.HasNoKey();
            });

            // Hostel Occupancy View
            modelBuilder.Entity<HostelOccupancyView>(entity =>
            {
                entity.ToView("vw_HostelOccupancyReport");
                entity.HasNoKey();
            });

            // Semester Revenue View
            modelBuilder.Entity<SemesterRevenueView>(entity =>
            {
                entity.ToView("vw_SemesterRevenueReport");
                entity.HasNoKey();
            });
        }

        // ====================================================================
        // SAVE CHANGES OVERRIDE (Optional - for logging/auditing)
        // ====================================================================

        public override int SaveChanges()
        {
            // You can add custom logic here before saving
            // Example: Auto-set timestamps, validation, etc.
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            // Async version of SaveChanges
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}

// ===========================================================================
// NOTES:
// ===========================================================================
// 1. This DbContext maps ALL your database tables to C# entities
// 2. It includes navigation properties for relationships (e.g., Student.Applications)
// 3. Views are configured as read-only (HasNoKey())
// 4. All column names are mapped to match your SQL Server schema
// 5. Indexes from your database are recreated in EF for consistency
// 6. Foreign keys are properly configured with DeleteBehavior.Restrict
// ===========================================================================