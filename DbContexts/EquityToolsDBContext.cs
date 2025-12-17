using Microsoft.EntityFrameworkCore;
using EquityToolsBackground.Logger;
using EquityToolsBackground.Models;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.Text.Json;
using EquityToolsBackground.Entities;

namespace EquityToolsBackground.DbContexts
{
    public class EquityToolsDBContext : DbContext
    {
        public EquityToolsDBContext(DbContextOptions<EquityToolsDBContext> options) : base(options)
        {
            try
            {
                //Database.EnsureCreated();
            }
            catch (Exception ex)
            {
                Log.Error(ex);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<User>()
                .Property(b => b.UserId);
            modelBuilder.Entity<Config>()
                .Property(b => b.Name);
            modelBuilder.Entity<AFB120Customer>()
                .Property(b => b.CustomerId);
            modelBuilder.Entity<AFB120Statement>()
                .Property(b => b.StatementId);
            modelBuilder.Entity<AFB120StatementDetail>()
                .Property(b => b.StatementDetailId);
            modelBuilder.Entity<AFB120Batch>()
                .Property(b => b.BatchId);
            modelBuilder.Entity<EFTFile>()
                .Property(b => b.EFTFileId);
            modelBuilder.Entity<EFTTransaction>()
                .Property(b => b.EFTTransactionId);
            modelBuilder.Entity<EFTHeader>()
                .Property(b => b.EFTHeaderId);
            modelBuilder.Entity<ATM>()
                .Property(b => b.ATMId);
            modelBuilder.Entity<ATMBalance>()
                .Property(b => b.ATMBalanceId);
            modelBuilder.Entity<PHOLog>()
                .Property(b => b.PHOLogId);
            modelBuilder.Entity<Contact>();
            modelBuilder.Entity<NotificationTempate>();
            modelBuilder.Entity<NotificationTemplateContact>();
            modelBuilder.Entity<Notification>();
            modelBuilder.Entity<NotificationDetail>();
            modelBuilder.Entity<VodacomBTW>();
            modelBuilder.Entity<DataSync>();
            modelBuilder.Entity<VodacomBTWBatch>();

            modelBuilder.Entity<Config>()
                .HasIndex(c => c.Name)
                .IsUnique();
            modelBuilder.Entity<EFTStatusChange>();



            ///communication
            ///
            var rowDataConverter = new ValueConverter<Dictionary<string, string>, string>(
                v => JsonSerializer.Serialize(v, (JsonSerializerOptions)null),
                v => JsonSerializer.Deserialize<Dictionary<string, string>>(v, (JsonSerializerOptions)null)
            );

            // Primary Key
            modelBuilder.Entity<CommunicationBatch>().HasKey(b => b.CommunicationBatchId);
            modelBuilder.Entity<CommunicationBatchColumn>().HasKey(c => c.CommunicationBatchColumnId);
            modelBuilder.Entity<CommunicationBatchFileRow>().HasKey(r => r.CommunicationBatchFileRowId);
            modelBuilder.Entity<CommunicationMessage>().HasKey(m => m.CommunicationMessageId);
            modelBuilder.Entity<CommunicationJob>().HasKey(j => j.CommunicationJobId);

            modelBuilder.Entity<CommunicationBatchFileRow>()
                .Property(e => e.RowData)
                .HasConversion(rowDataConverter)
                .HasColumnType("nvarchar(max)");

            // Relationships
            modelBuilder.Entity<CommunicationBatch>()
                .HasOne(b => b.CreatedByUser)
                .WithMany(u => u.CommunicationBatches)
                .HasForeignKey(b => b.CreatedByUserId);

            modelBuilder.Entity<CommunicationBatchColumn>()
                .HasOne(c => c.CommunicationBatch)
                .WithMany(b => b.Columns)
                .HasForeignKey(c => c.CommunicationBatchId);

            modelBuilder.Entity<CommunicationBatchFileRow>()
                .HasOne(r => r.CommunicationBatch)
                .WithMany(b => b.FileRows)
                .HasForeignKey(r => r.CommunicationBatchId);

            modelBuilder.Entity<CommunicationMessage>()
                .HasOne(m => m.CommunicationBatch)
                .WithMany(b => b.Messages)
                .HasForeignKey(m => m.CommunicationBatchId);

            modelBuilder.Entity<CommunicationMessage>()
                .HasOne(m => m.CommunicationBatchFileRow)
                .WithMany()
                .HasForeignKey(m => m.CommunicationBatchFileRowId);

            //modelBuilder.Entity<CommunicationJob>()
            //    .HasOne(j => j.CommunicationBatch)
            //    .WithMany(b => b.Jobs)
            //    .HasForeignKey(j => j.CommunicationBatchId);
        }


        public DbSet<Config> Configs { get; set; }
        public DbSet<AFB120Customer> AFB120Customers { get; set; }
        public DbSet<AFB120Statement> AFB120Statements { get; set; }
        public DbSet<AFB120StatementDetail> AFB120StatementDetails { get; set; }
        public DbSet<AFB120Batch> AFB120Batches { get; set; }
        public DbSet<EFTFile> EFTFiles { get; set; }
        public DbSet<EFTTransaction> EFTTransactions { get; set; }
        public DbSet<EFTHeader> EFTHeaders { get; set; }
        public DbSet<ATM> ATMs { get; set; }
        public DbSet<ATMBalance> ATMBalances { get; set; }
        public DbSet<Contact> Contacts { get; set; }
        public DbSet<NotificationTempate> NotificationTempates { get; set; }
        public DbSet<NotificationTemplateContact> NotificationTemplateContacts { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<NotificationDetail> NotificationDetails { get; set; }
        public DbSet<PHOLog> PHOLogs { get; set; }
        public DbSet<DataSync> DataSyncs { get; set; }
        public DbSet<VodacomBTW> VodacomBTWs { get; set; }
        public DbSet<VodacomBTWBatch> VodacomBTWBatches { get; set; }
        public DbSet<EFTStatusChange> EFTStatusChanges { get; set; }



        public DbSet<CommunicationBatch> CommunicationBatches { get; set; }
        public DbSet<CommunicationBatchColumn> CommunicationBatchColumns { get; set; }
        public DbSet<CommunicationBatchFileRow> CommunicationBatchFileRows { get; set; }
        public DbSet<CommunicationMessage> CommunicationMessages { get; set; }
        public DbSet<CommunicationJob> CommunicationJobs { get; set; }
    }
}   
