namespace FYP_Portal.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("EvaluatorsList")]
    public class EvaluatorsList
    {
        [Key]
        public int EvaluationId { get; set; }
        public Nullable<DateTime> EvaluataionTime { get; set; }
        [ForeignKey("Evaluator1")]
        public User User1 { get; set; }
        public int Evaluator1 { get; set; }
        [ForeignKey("Evaluator2")]
        public User User2 { get; set; }
        public int Evaluator2 { get; set; }
        [ForeignKey("GroupId")]
        public StudentGroup StudentGroup { get; set; }
        public int GroupId { get; set; }
        [ForeignKey("TermId")]
        public Term Term { get; set; } 
        public int TermId { get; set; }
    }
}
