namespace FYP_Portal.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Project")]
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }
        public string ProjectTitle { get; set; }
        public Nullable<DateTime> SubmitDate { get; set; }
        public string Remarks { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        [ForeignKey("GroupId")]
        public StudentGroup StudentGroup { get; set; } 
        public int GroupId { get; set; }
        [ForeignKey("StatusId")]
        public Status Status { get; set; } 
        public int StatusId { get; set; }
    }
}
