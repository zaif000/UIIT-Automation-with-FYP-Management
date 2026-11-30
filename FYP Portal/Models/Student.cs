namespace FYP_Portal.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
   
    [Table("Students")]
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        public string FatherName { get; set; }
        public string Registration { get; set; }
        [ForeignKey("UserId")]
        public User User { get; set; } 
        public int? UserId { get; set; }
        [ForeignKey("DegreeId")]
        public Degree Degree { get; set; } 
        public int? DegreeId { get; set; }
        [ForeignKey("ShiftId")]
        public Shift Shift { get; set; }  
        public int? ShiftId { get; set; }
    }
}
