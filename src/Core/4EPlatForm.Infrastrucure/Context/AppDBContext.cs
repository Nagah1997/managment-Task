using _4EPlatform.Domain.Models;
using _4EPlatform.Domain.Models.RelatedTasks;
using Microsoft.EntityFrameworkCore.Metadata;
using Task = _4EPlatform.Domain.Models.Task;

namespace Infrastrucure.Context
{
    public class AppDBContext : DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {

        }



        public virtual DbSet<Task> Tasks { get; set; }
        public virtual DbSet<TaskAttachment> TaskAttachments { get; set; }
        public virtual DbSet<TaskAssignment> TaskAssignments { get; set; }
        public virtual DbSet<TaskReferral> TaskReferrals { get; set; }
        public virtual DbSet<TaskResult> TaskResults { get; set; }
        public virtual DbSet<TaskResultAttachment> TaskResultAttachments { get; set; }
        public virtual DbSet<TaskHistory> TaskHistories { get; set; }
        public virtual DbSet<TaskType> TaskTypes { get; set; }
        public virtual DbSet<TaskRelation> TaskRelations { get; set; }
        public virtual DbSet<TaskStudy> TaskStudies { get; set; }
        public virtual DbSet<TaskCase> TaskCases { get; set; }
        public virtual DbSet<TaskTransaction> TaskTransactions { get; set; }
        public virtual DbSet<TaskOrg> TaskOrgs { get; set; }
        public virtual DbSet<TransactionAttachmentNote> TransactionAttachmentNotes { get; set; }
        public virtual DbSet<TaskRole>  TaskRoles { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Task>()
        .Property(x => x.TaskNumber)
        .ValueGeneratedOnAdd()
         .Metadata.SetAfterSaveBehavior(PropertySaveBehavior.Ignore);

            modelBuilder.Entity<Task>()
                .HasIndex(x => x.TaskNumber)
                .IsUnique();
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDBContext).Assembly);

        }
        public bool AllMigrationsApplied()
        {
            var applied = this.GetService<IHistoryRepository>()
                .GetAppliedMigrations()
                .Select(m => m.MigrationId);

            var total = this.GetService<IMigrationsAssembly>()
                .Migrations
                .Select(m => m.Key);

            return !total.Except(applied).Any();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await base.SaveChangesAsync();
        }
        public void Migrate()
        {
            this.Database.Migrate();
        }
    }
}
