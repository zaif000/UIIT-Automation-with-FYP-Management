using FYP_Portal.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FYP_Portal.ViewModels
{
    public class StudentVM
    {
        public Student Student { get; set; }
        public User User { get; set; }

    }
}