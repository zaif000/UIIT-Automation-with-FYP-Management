namespace FYP_Portal.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("StudentMarks")]
    public class StudentMark
    {
        [Key]
        public int MarksId { get; set; }
         
        public Decimal SupervisorMarks { get; set; }
         
        public Decimal Evaluator1Marks { get; set; }
         
        public Decimal Evaluator2Marks { get; set; }
        [ForeignKey("EvaluationId")]
        public EvaluatorsList EvaluatorsList { get; set; }  
        public int EvaluationId { get; set; }
        [ForeignKey("StudentId")]
        public Student Student { get; set; }
        public int StudentId { get; set; }
        [ForeignKey("GroupId")]
        public StudentGroup StudentGroup { get; set; } 
        public int GroupId { get; set; }
        [ForeignKey("TermId")]
        public Term Term { get; set; } 
        public int TermId { get; set; }
        [NotMapped]
        public Decimal TotalMarks { 
            get 
            {
                return (Evaluator1Marks+Evaluator2Marks+SupervisorMarks);
            }
        }
    }
}
