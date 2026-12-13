using DomainLayer.Entity;
using Microsoft.EntityFrameworkCore;

namespace DataSourceLayer.Data;

public partial class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options)
    {
        Database.EnsureCreated();
    }

    private DbSet<Administrator> administrators;

    private DbSet<Doctor> doctors;

    private DbSet<Nurse> nurses;

    private DbSet<Patient> patients;

    private DbSet<PatientCaregiver> patientCaregivers;

    private DbSet<Audit> audits;


    // Getters and Setters
    public DbSet<Administrator> Administrators
    {
        get { return administrators; }
        set { administrators = value; }
    }

    public DbSet<Doctor> Doctors
    {
        get { return doctors; }
        set { doctors = value; }
    }

    public DbSet<Nurse> Nurses
    {
        get { return nurses; }
        set { nurses = value; }
    }

    public DbSet<Patient> Patients
    {
        get { return patients; }
        set { patients = value; }
    }

    public DbSet<PatientCaregiver> PatientCaregivers
    {
        get { return patientCaregivers; }
        set { patientCaregivers = value; }
    }

    public DbSet<Audit> Audits
    {
        get { return audits; }
        set { audits = value; }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Administrator>(entity =>
        {
            entity.ToTable("Administrator");

            entity.HasIndex(e => e.AdministratorId, "IX_Administrator_administratorId").IsUnique();

            entity.HasIndex(e => e.EmailAddress, "IX_Administrator_emailAddress").IsUnique();

            entity.HasIndex(e => e.Identifier, "IX_Administrator_identifier").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "IX_Administrator_phoneNumber").IsUnique();

            entity.HasIndex(e => e.IdentityNumber, "IX_Administrator_identityNumber").IsUnique();

            entity.Property(e => e.AdministratorId)
                .ValueGeneratedOnAdd()
                .HasColumnName("administratorId");
            entity.Property(e => e.EmailAddress).HasColumnName("emailAddress");
            entity.Property(e => e.FullName).HasColumnName("fullName");
            entity.Property(e => e.Identifier).HasColumnName("identifier");
            entity.Property(e => e.Nationality).HasColumnName("nationality");
            entity.Property(e => e.IdentityNumber).HasColumnName("identityNumber");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.PhoneNumber).HasColumnName("phoneNumber");
            entity.Property(e => e.PreferredNotificationPlatform).HasColumnName("preferredNotificationPlatform");
        });

        modelBuilder.Entity<Doctor>(entity =>
        {
            entity.ToTable("Doctor");

            entity.HasIndex(e => e.DoctorId, "IX_Doctor_doctorId").IsUnique();

            entity.HasIndex(e => e.EmailAddress, "IX_Doctor_emailAddress").IsUnique();

            entity.HasIndex(e => e.Identifier, "IX_Doctor_identifier").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "IX_Doctor_phoneNumber").IsUnique();

            entity.HasIndex(e => e.IdentityNumber, "IX_Doctor_identityNumber").IsUnique();

            entity.Property(e => e.DoctorId)
                .ValueGeneratedOnAdd()
                .HasColumnName("doctorId");
            entity.Property(e => e.EmailAddress).HasColumnName("emailAddress");
            entity.Property(e => e.FullName).HasColumnName("fullName");
            entity.Property(e => e.Identifier).HasColumnName("identifier");
            entity.Property(e => e.Nationality).HasColumnName("nationality");
            entity.Property(e => e.IdentityNumber).HasColumnName("identityNumber");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.PhoneNumber).HasColumnName("phoneNumber");
            entity.Property(e => e.PreferredNotificationPlatform).HasColumnName("preferredNotificationPlatform");
        });

        modelBuilder.Entity<Nurse>(entity =>
        {
            entity.ToTable("Nurse");

            entity.HasIndex(e => e.EmailAddress, "IX_Nurse_emailAddress").IsUnique();

            entity.HasIndex(e => e.Identifier, "IX_Nurse_identifier").IsUnique();

            entity.HasIndex(e => e.NurseId, "IX_Nurse_nurseId").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "IX_Nurse_phoneNumber").IsUnique();

            entity.HasIndex(e => e.IdentityNumber, "IX_Nurse_identityNumber").IsUnique();

            entity.Property(e => e.NurseId)
                .ValueGeneratedOnAdd()
                .HasColumnName("nurseId");
            entity.Property(e => e.EmailAddress).HasColumnName("emailAddress");
            entity.Property(e => e.FullName).HasColumnName("fullName");
            entity.Property(e => e.Identifier).HasColumnName("identifier");
            entity.Property(e => e.Nationality).HasColumnName("nationality");
            entity.Property(e => e.IdentityNumber).HasColumnName("identityNumber");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.PhoneNumber).HasColumnName("phoneNumber");
            entity.Property(e => e.PreferredNotificationPlatform).HasColumnName("preferredNotificationPlatform");
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.ToTable("Patient");

            entity.HasIndex(e => e.EmailAddress, "IX_Patient_emailAddress").IsUnique();

            entity.HasIndex(e => e.Identifier, "IX_Patient_identifier").IsUnique();

            entity.HasIndex(e => e.PatientId, "IX_Patient_patientId").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "IX_Patient_phoneNumber").IsUnique();

            entity.HasIndex(e => e.IdentityNumber, "IX_Patient_identityNumber").IsUnique();

            entity.Property(e => e.PatientId)
                .ValueGeneratedOnAdd()
                .HasColumnName("patientId");
            entity.Property(e => e.EmailAddress).HasColumnName("emailAddress");
            entity.Property(e => e.FullName).HasColumnName("fullName");
            entity.Property(e => e.Identifier).HasColumnName("identifier");
            entity.Property(e => e.Nationality).HasColumnName("nationality");
            entity.Property(e => e.IdentityNumber).HasColumnName("identityNumber");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.PhoneNumber).HasColumnName("phoneNumber");
            entity.Property(e => e.PreferredNotificationPlatform).HasColumnName("preferredNotificationPlatform");
        });

        modelBuilder.Entity<PatientCaregiver>(entity =>
        {
            entity.ToTable("Patient Caregiver");

            entity.HasIndex(e => e.EmailAddress, "IX_Patient Caregiver_emailAddress").IsUnique();

            entity.HasIndex(e => e.Identifier, "IX_Patient Caregiver_identifier").IsUnique();

            entity.HasIndex(e => e.PatientCaregiverId, "IX_Patient Caregiver_patientCaregiverId").IsUnique();

            entity.HasIndex(e => e.PhoneNumber, "IX_Patient Caregiver_phoneNumber").IsUnique();

            entity.HasIndex(e => e.IdentityNumber, "IX_Patient Caregiver_identityNumber").IsUnique();

            entity.Property(e => e.PatientCaregiverId)
                .ValueGeneratedOnAdd()
                .HasColumnName("patientCaregiverId");
            entity.Property(e => e.EmailAddress).HasColumnName("emailAddress");
            entity.Property(e => e.FullName).HasColumnName("fullName");
            entity.Property(e => e.Identifier).HasColumnName("identifier");
            entity.Property(e => e.Nationality).HasColumnName("nationality");
            entity.Property(e => e.IdentityNumber).HasColumnName("identityNumber");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.PhoneNumber).HasColumnName("phoneNumber");
            entity.Property(e => e.PreferredNotificationPlatform).HasColumnName("preferredNotificationPlatform");
        });

        modelBuilder.Entity<Audit>(entity =>
        {
            entity.ToTable("Audit");

            entity.HasKey(e => e.ActionId);

            entity.Property(e => e.ActionId)
                .ValueGeneratedOnAdd()
                .HasColumnName("actionId");
            entity.Property(e => e.ActionBy).HasColumnName("actionBy");
            entity.Property(e => e.ActionPerformed).HasColumnName("actionPerformed");
            entity.Property(e => e.ActionDescription).HasColumnName("actionDescription");
            entity.Property(e => e.ActionTimestamp).HasColumnName("actionTimestamp");
            entity.Property(e => e.ActionType).HasColumnName("actionType");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
