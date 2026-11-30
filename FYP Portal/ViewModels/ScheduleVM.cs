using FYP_Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FYP_Portal.ViewModels
{
    public class ScheduleVM
    {
        public EvaluatorsList EvaluatorList { get; set; }
        public StudentGroup StudentGroup { get; set; }
    }
}