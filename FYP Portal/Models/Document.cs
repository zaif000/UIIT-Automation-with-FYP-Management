using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FYP_Portal.Models
{
    public class Document
    {
        [Key]
        public int DocID { get; set; }
        public Nullable<DateTime> SubmitDate { get; set; }
        public string FileName { get; set; }
        public string FilePath { get; set; }
        public string Remarks { get; set; }
    }
}