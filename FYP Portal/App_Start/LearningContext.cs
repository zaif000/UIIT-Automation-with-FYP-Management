using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using FYP_Portal.Models;
using FYP_Portal.ViewModels;
namespace FYP_Portal.App_Start
{
    public class LearningContext : DbContext
    {

        public LearningContext()
            : base("MyDbContext")
        {
        }
       
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();
        }


        public virtual DbSet<Degree> Degrees { get; set; }
        public virtual DbSet<EvaluatorsList> EvaluatorsLists { get; set; }
        public virtual DbSet<Project> Projects { get; set; }
        public virtual DbSet<Shift> Shifts { get; set; }
        public virtual DbSet<Status> Status { get; set; }
        public virtual DbSet<StudentGroup> StudentGroups { get; set; }
        public virtual DbSet<StudentMark> StudentMarks { get; set; }
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Term> Terms { get; set; }
        public virtual DbSet<Document> Documents { get; set; }
        public virtual DbSet<vw_StudentList> StudentLists { get;set; }
    }
}