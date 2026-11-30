using FYP_Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace FYP_Portal.ViewModels
{
    public class EvaluationMarksVM
    {
        public EvaluatorsList Evaluator { get; set; }
        public StudentMark EvaluatorMarks { get; set; }
    }
}