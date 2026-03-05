using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using models_ISI.Models;

namespace models_ISI.Data;

public partial class RHBrisasContext : DbContext
{
    public RHBrisasContext()
    {
    }

    public RHBrisasContext(DbContextOptions<RHBrisasContext> options)
        : base(options)
    {
    }

    public virtual DbSet<RhArea> RhAreas { get; set; }

    public virtual DbSet<RhAreaDept> RhAreaDepts { get; set; }

    public virtual DbSet<RhDept> RhDepts { get; set; }

    public virtual DbSet<RhPersKey> RhPersKeys { get; set; }

    public virtual DbSet<RhPosition> RhPositions { get; set; }

    public virtual DbSet<RhProperty> RhProperties { get; set; }

    public virtual DbSet<RhPropertyArea> RhPropertyAreas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        => optionsBuilder.UseSqlServer("Name=DefaultConnection");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.UseCollation("SQL_Latin1_General_CP850_CI_AS");

        modelBuilder.Entity<RhArea>(entity =>
        {
            entity.HasKey(e => e.AreKey).HasName("PK_RH_AREA_1");

            entity.ToTable("RH_AREA");

            entity.Property(e => e.AreKey)
                .HasMaxLength(25)
                .HasColumnName("Are_Key");
            entity.Property(e => e.AreArea)
                .HasMaxLength(50)
                .HasColumnName("Are_Area");
            entity.Property(e => e.AreBit1).HasColumnName("Are_Bit1");
            entity.Property(e => e.AreBit2).HasColumnName("Are_Bit2");
            entity.Property(e => e.AreDate1)
                .HasColumnType("datetime")
                .HasColumnName("Are_Date1");
            entity.Property(e => e.AreDate2)
                .HasColumnType("datetime")
                .HasColumnName("Are_Date2");
            entity.Property(e => e.AreEnable).HasColumnName("Are_Enable");
            entity.Property(e => e.AreNote)
                .HasMaxLength(50)
                .HasColumnName("Are_Note");
            entity.Property(e => e.AreNumber1).HasColumnName("Are_Number1");
            entity.Property(e => e.AreNumber2).HasColumnName("Are_Number2");
            entity.Property(e => e.AreText1)
                .HasMaxLength(50)
                .HasColumnName("Are_Text1");
            entity.Property(e => e.AreText2)
                .HasMaxLength(50)
                .HasColumnName("Are_Text2");
        });

        modelBuilder.Entity<RhAreaDept>(entity =>
        {
            entity.HasKey(e => new { e.AdAreaId, e.AdDeptKey });

            entity.ToTable("RH_AREA_DEPT");

            entity.Property(e => e.AdAreaId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("AD_AREA_ID");
            entity.Property(e => e.AdDeptKey)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("AD_Dept_Key");
        });

        modelBuilder.Entity<RhDept>(entity =>
        {
            entity.HasKey(e => e.DeptKey).IsClustered(false);

            entity.ToTable("RH_Dept");

            entity.HasIndex(e => e.DeptName, "IX_RH_Dept_Name").IsClustered();

            entity.Property(e => e.DeptKey)
                .HasMaxLength(25)
                .HasColumnName("Dept_Key");
            entity.Property(e => e.DeptAreaId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("Dept_Area_Id");
            entity.Property(e => e.DeptBgtAmount).HasColumnName("Dept_Bgt_Amount");
            entity.Property(e => e.DeptBgtNum).HasColumnName("Dept_Bgt_Num");
            entity.Property(e => e.DeptBit1).HasColumnName("Dept_Bit1");
            entity.Property(e => e.DeptBit2).HasColumnName("Dept_Bit2");
            entity.Property(e => e.DeptCostId)
                .HasMaxLength(100)
                .HasColumnName("Dept_Cost_Id");
            entity.Property(e => e.DeptEnable).HasColumnName("Dept_Enable");
            entity.Property(e => e.DeptName)
                .HasMaxLength(50)
                .HasColumnName("Dept_Name");
            entity.Property(e => e.DeptNotes)
                .HasMaxLength(500)
                .HasColumnName("Dept_Notes");
            entity.Property(e => e.DeptNum1).HasColumnName("Dept_Num1");
            entity.Property(e => e.DeptNum2).HasColumnName("Dept_Num2");
            entity.Property(e => e.DeptSalary).HasColumnName("Dept_Salary");
            entity.Property(e => e.DeptText1)
                .HasMaxLength(50)
                .HasColumnName("Dept_Text1");
            entity.Property(e => e.DeptText2)
                .HasMaxLength(50)
                .HasColumnName("Dept_Text2");

            entity.HasMany(d => d.PosKeys).WithMany(p => p.DeptKeys)
                .UsingEntity<Dictionary<string, object>>(
                    "RhDepPo",
                    r => r.HasOne<RhPosition>().WithMany()
                        .HasForeignKey("PosKey")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RH_DEP_POS_RH_Positons"),
                    l => l.HasOne<RhDept>().WithMany()
                        .HasForeignKey("DeptKey")
                        .OnDelete(DeleteBehavior.ClientSetNull)
                        .HasConstraintName("FK_RH_DEP_POS_RH_Dept"),
                    j =>
                    {
                        j.HasKey("DeptKey", "PosKey");
                        j.ToTable("RH_DEP_POS");
                        j.IndexerProperty<string>("DeptKey")
                            .HasMaxLength(25)
                            .HasColumnName("Dept_Key");
                        j.IndexerProperty<string>("PosKey")
                            .HasMaxLength(25)
                            .HasColumnName("Pos_Key");
                    });
        });

        modelBuilder.Entity<RhPersKey>(entity =>
        {
            entity.HasKey(e => e.PersonId).HasName("PK_RH_Person_Keys");

            entity.ToTable("RH_Pers_Keys");

            entity.HasIndex(e => e.PkeyDeptKey, "IDX_PERS_KEYS_1225");

            entity.HasIndex(e => e.PkeyPayNo, "IDX_Pers_PAY");

            entity.HasIndex(e => e.PkeyTaNo, "IDX_Pers_TA");

            entity.HasIndex(e => e.PkeyKey1, "IX_RH_Pers_Keys").IsUnique();

            entity.HasIndex(e => e.PkeyProKey, "IX_RH_Pers_Keys_DEPT");

            entity.HasIndex(e => e.PersonId, "IX_RH_Person_Keys").IsUnique();

            entity.Property(e => e.PersonId).HasColumnName("Person_Id");
            entity.Property(e => e.PkeyA1Id).HasColumnName("Pkey_A1_Id");
            entity.Property(e => e.PkeyAreaKey)
                .HasMaxLength(25)
                .HasColumnName("PKey_Area_Key");
            entity.Property(e => e.PkeyB1Id).HasColumnName("Pkey_B1_Id");
            entity.Property(e => e.PkeyC1Id).HasColumnName("Pkey_C1_Id");
            entity.Property(e => e.PkeyCocKey)
                .HasMaxLength(100)
                .HasColumnName("Pkey_Coc_Key");
            entity.Property(e => e.PkeyD1Id).HasColumnName("Pkey_D1_Id");
            entity.Property(e => e.PkeyDeptKey)
                .HasMaxLength(25)
                .HasColumnName("PKey_Dept_Key");
            entity.Property(e => e.PkeyE1Id).HasColumnName("Pkey_E1_Id");
            entity.Property(e => e.PkeyKey1)
                .HasMaxLength(25)
                .HasColumnName("PKey_Key1");
            entity.Property(e => e.PkeyKey2)
                .HasMaxLength(25)
                .HasColumnName("PKey_Key2");
            entity.Property(e => e.PkeyKey3)
                .HasMaxLength(25)
                .HasColumnName("PKey_Key3");
            entity.Property(e => e.PkeyLocId).HasColumnName("PKey_Loc_ID");
            entity.Property(e => e.PkeyNatId).HasColumnName("Pkey_Nat_Id");
            entity.Property(e => e.PkeyPayDb)
                .HasMaxLength(50)
                .HasColumnName("PKey_Pay_Db");
            entity.Property(e => e.PkeyPayNo)
                .HasMaxLength(25)
                .HasColumnName("PKey_Pay_No");
            entity.Property(e => e.PkeyPosKey)
                .HasMaxLength(25)
                .HasColumnName("Pkey_Pos_Key");
            entity.Property(e => e.PkeyProKey)
                .HasMaxLength(25)
                .HasColumnName("PKey_Pro_key");
            entity.Property(e => e.PkeySecurityNo)
                .HasMaxLength(25)
                .HasColumnName("PKey_Security_No");
            entity.Property(e => e.PkeyStatus1)
                .HasMaxLength(1)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PKey_Status1");
            entity.Property(e => e.PkeyStatus2)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PKey_Status2");
            entity.Property(e => e.PkeyTaDb)
                .HasMaxLength(25)
                .HasColumnName("PKey_TA_Db");
            entity.Property(e => e.PkeyTaNo)
                .HasMaxLength(25)
                .HasColumnName("PKey_TA_No");

            entity.HasOne(d => d.PkeyAreaKeyNavigation).WithMany(p => p.RhPersKeys)
                .HasForeignKey(d => d.PkeyAreaKey)
                .HasConstraintName("FK_RH_Pers_Keys_RH_AREA");

            entity.HasOne(d => d.PkeyDeptKeyNavigation).WithMany(p => p.RhPersKeys)
                .HasForeignKey(d => d.PkeyDeptKey)
                .HasConstraintName("FK_RH_Pers_Keys_To_RH_Dept");

            entity.HasOne(d => d.PkeyPosKeyNavigation).WithMany(p => p.RhPersKeys)
                .HasForeignKey(d => d.PkeyPosKey)
                .HasConstraintName("FK_RH_Pers_Keys_To_RH_Positons");

            entity.HasOne(d => d.PkeyProKeyNavigation).WithMany(p => p.RhPersKeys)
                .HasForeignKey(d => d.PkeyProKey)
                .HasConstraintName("FK_RH_Pers_Keys_RH_PROPERTY");
        });

        modelBuilder.Entity<RhPosition>(entity =>
        {
            entity.HasKey(e => e.PosKey)
                .HasName("PK_RH_Positons")
                .IsClustered(false);

            entity.ToTable("RH_Positions");

            entity.HasIndex(e => e.PosName, "IX_RH_Positons_name").IsClustered();

            entity.Property(e => e.PosKey)
                .HasMaxLength(25)
                .HasColumnName("Pos_Key");
            entity.Property(e => e.PosBit1).HasColumnName("Pos_Bit1");
            entity.Property(e => e.PosBit2).HasColumnName("Pos_Bit2");
            entity.Property(e => e.PosBudget)
                .HasColumnType("money")
                .HasColumnName("Pos_Budget");
            entity.Property(e => e.PosDailySalary).HasColumnName("Pos_DailySalary");
            entity.Property(e => e.PosDailySalary2).HasColumnName("Pos_DailySalary2");
            entity.Property(e => e.PosDate1)
                .HasColumnType("datetime")
                .HasColumnName("Pos_Date1");
            entity.Property(e => e.PosDate2)
                .HasColumnType("datetime")
                .HasColumnName("Pos_Date2");
            entity.Property(e => e.PosDescription)
                .HasMaxLength(250)
                .HasColumnName("Pos_Description");
            entity.Property(e => e.PosEnable).HasColumnName("Pos_Enable");
            entity.Property(e => e.PosJobDesc)
                .HasMaxLength(4000)
                .HasColumnName("Pos_JobDesc");
            entity.Property(e => e.PosName)
                .HasMaxLength(100)
                .HasColumnName("Pos_Name");
            entity.Property(e => e.PosNumber1).HasColumnName("Pos_Number1");
            entity.Property(e => e.PosNumber2).HasColumnName("Pos_Number2");
            entity.Property(e => e.PosRisk).HasColumnName("Pos_Risk");
            entity.Property(e => e.PosStatus)
                .HasMaxLength(50)
                .HasColumnName("Pos_Status");
            entity.Property(e => e.PosText1)
                .HasMaxLength(200)
                .HasColumnName("Pos_Text1");
            entity.Property(e => e.PosText2)
                .HasMaxLength(200)
                .HasColumnName("Pos_Text2");
            entity.Property(e => e.PosText3)
                .HasMaxLength(200)
                .HasColumnName("Pos_Text3");
            entity.Property(e => e.PosText4)
                .HasMaxLength(200)
                .HasColumnName("Pos_Text4");
            entity.Property(e => e.PosText5)
                .HasMaxLength(200)
                .HasColumnName("Pos_Text5");
        });

        modelBuilder.Entity<RhProperty>(entity =>
        {
            entity.HasKey(e => e.ProKey);

            entity.ToTable("RH_PROPERTY");

            entity.Property(e => e.ProKey)
                .HasMaxLength(25)
                .HasColumnName("Pro_Key");
            entity.Property(e => e.ProAddress)
                .HasMaxLength(120)
                .HasColumnName("Pro_Address");
            entity.Property(e => e.ProBit1).HasColumnName("Pro_Bit1");
            entity.Property(e => e.ProBit2).HasColumnName("Pro_Bit2");
            entity.Property(e => e.ProEnable).HasColumnName("Pro_Enable");
            entity.Property(e => e.ProNumber1)
                .HasColumnType("numeric(18, 0)")
                .HasColumnName("Pro_Number1");
            entity.Property(e => e.ProProperty)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Pro_Property");
            entity.Property(e => e.ProText1)
                .HasMaxLength(50)
                .HasColumnName("Pro_Text1");
            entity.Property(e => e.ProText2)
                .HasMaxLength(50)
                .HasColumnName("Pro_Text2");
        });

        modelBuilder.Entity<RhPropertyArea>(entity =>
        {
            entity.HasKey(e => new { e.PaProId, e.PaAreId });

            entity.ToTable("RH_PROPERTY_AREA");

            entity.Property(e => e.PaProId)
                .HasMaxLength(25)
                .HasColumnName("PA_Pro_Id");
            entity.Property(e => e.PaAreId)
                .HasMaxLength(10)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("PA_Are_ID");

            entity.HasOne(d => d.PaPro).WithMany(p => p.RhPropertyAreas)
                .HasForeignKey(d => d.PaProId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_RH_PROPERTY_AREA_RH_PROPERTY");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
