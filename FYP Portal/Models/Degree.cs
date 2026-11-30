namespace FYP_Portal.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Degree")]
    public class Degree
    {
        [Key]
        public int DegreeId { get; set; }
     
        public string DegreeName { get; set; }
    }
}
