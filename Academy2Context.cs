using Microsoft.EntityFrameworkCore;

namespace Academy;

public partial class Academy2Context : DbContext
{
    public Academy2Context()
    {
    }

    public Academy2Context(DbContextOptions<Academy2Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Curator> Curators { get; set; }

    public virtual DbSet<Department> Departments { get; set; }

    public virtual DbSet<Faculty> Faculties { get; set; }

    public virtual DbSet<Group> Groups { get; set; }

    public virtual DbSet<GroupsCurator> GroupsCurators { get; set; }

    public virtual DbSet<GroupsLecture> GroupsLectures { get; set; }

    public virtual DbSet<Lecture> Lectures { get; set; }

    public virtual DbSet<Subject> Subjects { get; set; }

    public virtual DbSet<Teacher> Teachers { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Server=WIN-3QD5CVTTLOO\\SQLEXPRESS;Database=Academy2;TrustServerCertificate=True;Trusted_Connection=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Curator>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Curators__3214EC072BE0881C");
        });

        modelBuilder.Entity<Department>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Departme__3214EC07DA61BC4A");

            entity.HasIndex(e => e.Name, "UQ__Departme__737584F6F205015D").IsUnique();

            entity.Property(e => e.Financing).HasColumnType("money");
            entity.Property(e => e.Name).HasMaxLength(100);

            entity.HasOne(d => d.Faculty).WithMany(p => p.Departments)
                .HasForeignKey(d => d.FacultyId)
                .HasConstraintName("FK__Departmen__Facul__6A30C649");
        });

        modelBuilder.Entity<Faculty>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Facultie__3214EC07CFB7BA2B");

            entity.HasIndex(e => e.Name, "UQ__Facultie__737584F65548201B").IsUnique();

            entity.Property(e => e.Financing).HasColumnType("money");
            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Group>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Groups__3214EC07FA6B868B");

            entity.HasIndex(e => e.Name, "UQ__Groups__737584F6A89CA366").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(10);

            entity.HasOne(d => d.Department).WithMany(p => p.Groups)
                .HasForeignKey(d => d.DepartmentId)
                .HasConstraintName("FK__Groups__Departme__6FE99F9F");
        });

        modelBuilder.Entity<GroupsCurator>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GroupsCu__3214EC07EE6CD6EE");

            entity.HasOne(d => d.Curator).WithMany(p => p.GroupsCurators)
                .HasForeignKey(d => d.CuratorId)
                .HasConstraintName("FK__GroupsCur__Curat__72C60C4A");

            entity.HasOne(d => d.Groep).WithMany(p => p.GroupsCurators)
                .HasForeignKey(d => d.GroepId)
                .HasConstraintName("FK__GroupsCur__Groep__73BA3083");
        });

        modelBuilder.Entity<GroupsLecture>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__GroupsLe__3214EC07A332D9D7");

            entity.HasOne(d => d.Groep).WithMany(p => p.GroupsLectures)
                .HasForeignKey(d => d.GroepId)
                .HasConstraintName("FK__GroupsLec__Groep__04E4BC85");

            entity.HasOne(d => d.Lecture).WithMany(p => p.GroupsLectures)
                .HasForeignKey(d => d.LectureId)
                .HasConstraintName("FK__GroupsLec__Lectu__05D8E0BE");
        });

        modelBuilder.Entity<Lecture>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Lectures__3214EC075CB19EBA");

            entity.HasOne(d => d.Subject).WithMany(p => p.Lectures)
                .HasForeignKey(d => d.SubjectId)
                .HasConstraintName("FK__Lectures__Subjec__01142BA1");

            entity.HasOne(d => d.Teacher).WithMany(p => p.Lectures)
                .HasForeignKey(d => d.TeacherId)
                .HasConstraintName("FK__Lectures__Teache__02084FDA");
        });

        modelBuilder.Entity<Subject>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Subjects__3214EC07FB5B0F99");

            entity.HasIndex(e => e.Name, "UQ__Subjects__737584F63E3201BC").IsUnique();

            entity.Property(e => e.Name).HasMaxLength(100);
        });

        modelBuilder.Entity<Teacher>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Teachers__3214EC07FC49C661");

            entity.Property(e => e.Salary).HasColumnType("money");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
