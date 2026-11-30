namespace FYP_Portal.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("Term")]
    public class Term
    {
        [Key]
        public int TermId { get; set; }
   
        public string TermName { get; set; }
      
    }
}
