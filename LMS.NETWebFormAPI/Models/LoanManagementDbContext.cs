using LMS.NETWebFormAPI.ViewModel;
using Microsoft.EntityFrameworkCore;

namespace LMS.NETWebFormAPI.Models;

public partial class LoanManagementDbContext : DbContext
{
    public LoanManagementDbContext()
    {
    }

    public LoanManagementDbContext(DbContextOptions<LoanManagementDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TblBackgroundVerification> TblBackgroundVerifications { get; set; }

    public virtual DbSet<TblCustomer> TblCustomers { get; set; }

    public virtual DbSet<TblFeedback> TblFeedbacks { get; set; }

    public virtual DbSet<TblFeedbackQuestion> TblFeedbackQuestions { get; set; }

    public virtual DbSet<TblHelp> TblHelps { get; set; }

    public virtual DbSet<TblLoan> TblLoans { get; set; }

    public virtual DbSet<TblLoanOfficer> TblLoanOfficers { get; set; }

    public virtual DbSet<TblLoanVerification> TblLoanVerifications { get; set; }

    public virtual DbSet<TblLogin> TblLogins { get; set; }

    public virtual DbSet<TblRole> TblRoles { get; set; }

//    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Data Source=LAPTOP-0IDKS17P\\TEW_SQLEXPRESS;Initial Catalog=LoanManagementDB;Integrated Security=True; Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TblBackgroundVerification>(entity =>
        {
            entity.HasKey(e => e.VerificationId).HasName("PK__TblBackg__306D49075017599B");

            entity.ToTable("TblBackgroundVerification");

            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.VerifiedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Loan).WithMany(p => p.TblBackgroundVerifications)
                .HasForeignKey(d => d.LoanId)
                .HasConstraintName("FK_Background_Loan");

            entity.HasOne(d => d.Officer).WithMany(p => p.TblBackgroundVerifications)
                .HasForeignKey(d => d.OfficerId)
                .HasConstraintName("FK_Background_Officer");
        });

        modelBuilder.Entity<TblCustomer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__TblCusto__A4AE64D8D73DB328");

            entity.ToTable("TblCustomer");

            entity.HasIndex(e => e.UserId, "UQ__TblCusto__1788CC4DECCF27A7").IsUnique();

            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.FirstName).HasMaxLength(50);
            entity.Property(e => e.LastName).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(15);
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.User).WithOne(p => p.TblCustomer)
                .HasForeignKey<TblCustomer>(d => d.UserId)
                .HasConstraintName("FK_Customer_Login");
        });

        modelBuilder.Entity<TblFeedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("PK__TblFeedb__6A4BEDD6A182196F");

            entity.ToTable("TblFeedback");

            entity.Property(e => e.Answer).HasMaxLength(255);

            entity.HasOne(d => d.Customer).WithMany(p => p.TblFeedbacks)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Feedback_Customer");

            entity.HasOne(d => d.Question).WithMany(p => p.TblFeedbacks)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK_Feedback_Question");
        });

        modelBuilder.Entity<TblFeedbackQuestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__TblFeedb__0DC06FACDE9CC049");

            entity.ToTable("TblFeedbackQuestion");

            entity.Property(e => e.Question).HasMaxLength(255);
        });

        modelBuilder.Entity<TblHelp>(entity =>
        {
            entity.HasKey(e => e.HelpId).HasName("PK__TblHelp__90E322CE954D99B6");

            entity.ToTable("TblHelp");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Message).HasMaxLength(255);
            entity.Property(e => e.Reply).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.User).WithMany(p => p.TblHelps)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_Help_Login");
        });

        modelBuilder.Entity<TblLoan>(entity =>
        {
            entity.HasKey(e => e.LoanId).HasName("PK__TblLoan__4F5AD457A71F1F03");

            entity.ToTable("TblLoan");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.InterestRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.LoanAmount).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.LoanType).HasMaxLength(50);
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.Customer).WithMany(p => p.TblLoans)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK_Loan_Customer");
        });

        modelBuilder.Entity<TblLoanOfficer>(entity =>
        {
            entity.HasKey(e => e.OfficerId).HasName("PK__TblLoanO__2E65577AA26DEC87");

            entity.ToTable("TblLoanOfficer");

            entity.HasIndex(e => e.UserId, "UQ__TblLoanO__1788CC4D28C9304D").IsUnique();

            entity.Property(e => e.Email).HasMaxLength(100);
            entity.Property(e => e.Name).HasMaxLength(100);
            entity.Property(e => e.Phone).HasMaxLength(15);
            entity.Property(e => e.Status).HasMaxLength(20);

            entity.HasOne(d => d.User).WithOne(p => p.TblLoanOfficer)
                .HasForeignKey<TblLoanOfficer>(d => d.UserId)
                .HasConstraintName("FK_Officer_Login");
        });

        modelBuilder.Entity<TblLoanVerification>(entity =>
        {
            entity.HasKey(e => e.LoanVerificationId).HasName("PK__TblLoanV__E1F7A99002C3A045");

            entity.ToTable("TblLoanVerification");

            entity.Property(e => e.Remarks).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20);
            entity.Property(e => e.VerifiedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Loan).WithMany(p => p.TblLoanVerifications)
                .HasForeignKey(d => d.LoanId)
                .HasConstraintName("FK_LoanVerify_Loan");

            entity.HasOne(d => d.Officer).WithMany(p => p.TblLoanVerifications)
                .HasForeignKey(d => d.OfficerId)
                .HasConstraintName("FK_LoanVerify_Officer");
        });

        modelBuilder.Entity<TblLogin>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__TblLogin__1788CC4C95E4C43C");

            entity.ToTable("TblLogin");

            entity.Property(e => e.UserName).HasMaxLength(20);
            entity.Property(e => e.UserPassword).HasMaxLength(10);

            entity.HasOne(d => d.Role).WithMany(p => p.TblLogins)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Login_Role");
        });

        modelBuilder.Entity<TblRole>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__TblRole__8AFACE1A21A0FA8B");

            entity.ToTable("TblRole");

            entity.Property(e => e.RoleName).HasMaxLength(20);
        });

        modelBuilder.Entity<LoanCustomerViewModel>().HasNoKey();
        modelBuilder.Entity<BackgroundVerificationViewModel>().HasNoKey();
        modelBuilder.Entity<LoanVerificationViewModel>().HasNoKey();
        modelBuilder.Entity<FeedbackViewModel>().HasNoKey();

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
