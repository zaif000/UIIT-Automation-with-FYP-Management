namespace FYP_Portal.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("StudentGroup")]
    public  class StudentGroup
    {
        [Key]
        public int GroupId { get; set; }
        [StringLength(60, MinimumLength = 3)]
        public string GroupName { get; set; }
        [ForeignKey("Member1")]
        public Student Student1 { get; set; }
        public int Member1 { get; set; }
        [ForeignKey("Member2")]
        public Student Student2 { get; set; }
        public int Member2 { get; set; }
        [ForeignKey("Member3")]
        public Student Student3 { get; set; } 
        public int Member3 { get; set; }
        [ForeignKey("SupervisorId")]
        public User User { get; set; } 
        public int SupervisorId { get; set; }
        [ForeignKey("RequestId")]
        public Student Student { get; set; } 
        public int RequestId { get; set; }
        [ForeignKey("StatusId")]
        public Status Status { get; set; }  
        public int StatusId { get; set; }
    }
}
