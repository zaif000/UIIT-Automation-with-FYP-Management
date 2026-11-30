namespace FYP_Portal.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Shift")]
    public class Shift
    {
        [Key]
        public int ShiftId { get; set; }
        public string ShiftName { get; set; }
    }
}
