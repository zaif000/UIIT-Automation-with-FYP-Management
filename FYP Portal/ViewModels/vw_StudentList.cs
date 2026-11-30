using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FYP_Portal.ViewModels
{
    public class vw_StudentList
    {
        [Key]
        public int StudentId { get; set; }
        public string Registration { get; set; }
        public string FullName { get; set; }
        public bool Gender { get; set; }
        public string Phone { get; set; }
    }
}