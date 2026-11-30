using FYP_Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FYP_Portal.ViewModels
{
    public class GroupMarksVM
    {
        public StudentGroup GroupDetail { get; set; }
        public EvaluatorsList Evaluator { get; set; }
        public List<StudentMark> MarksDetail { get; set; }
    }
}