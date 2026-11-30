using FYP_Portal.App_Start;
using FYP_Portal.Helper;
using FYP_Portal.Models;
using FYP_Portal.ViewModels;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FYP_Portal.Controllers
{
    [CustomAuthorize("Student")]
    public class StudentController : Controller
    {
        LearningContext db = new LearningContext();
        
        // GET: Student
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult MidEvaluators()
        {
            try
            {
            int UserId = int.Parse(Session["UserId"].ToString());
            var StudentInfo = db.Students.Where(x => x.UserId == UserId).First();
            StudentGroup StudentGroup = db.StudentGroups.Where(x => x.Member1 == StudentInfo.StudentId || x.Member2 == StudentInfo.StudentId || x.Member3 == StudentInfo.StudentId).First();
            EvaluatorsList evaluatorList = db.EvaluatorsLists.Where(x => x.GroupId == StudentGroup.GroupId && x.TermId == 1).Include(x => x.User1).Include(x => x.User2).Include(x => x.StudentGroup).Include("StudentGroup.User").Include("StudentGroup.Student1.User").Include("StudentGroup.Student2.User").Include("StudentGroup.Student3.User").First();
            return View(evaluatorList);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Evaluators Not Assigned. Please Try Later!");
                Console.Write(ex);
            }

            return View();
        }
        public ActionResult FinalEvaluators()
        {
            try
            {
            int UserId = int.Parse(Session["UserId"].ToString());
            var StudentInfo = db.Students.Where(x => x.UserId == UserId).First();
            StudentGroup StudentGroup = db.StudentGroups.Where(x => x.Member1 == StudentInfo.StudentId || x.Member2 == StudentInfo.StudentId || x.Member3 == StudentInfo.StudentId).First();
            EvaluatorsList evaluatorList = db.EvaluatorsLists.Where(x => x.GroupId == StudentGroup.GroupId && x.TermId == 2).Include(x => x.User1).Include(x => x.User2).Include(x => x.StudentGroup).Include("StudentGroup.User").Include("StudentGroup.Student1.User").Include("StudentGroup.Student2.User").Include("StudentGroup.Student3.User").First();
            return View(evaluatorList);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Evaluators Not Assigned. Please Try Later!");
                Console.Write(ex);
            }

            return View();
        }
        public ActionResult MidEvaluation()
        {
            try
            {
            GroupMarksVM marksDetail = new GroupMarksVM();
            int UserId = int.Parse(Session["UserId"].ToString());
            var StudentInfo = db.Students.Where(x => x.UserId == UserId).First();
            StudentGroup StudentGroup = db.StudentGroups.Where(x => x.Member1 == StudentInfo.StudentId || x.Member2 == StudentInfo.StudentId || x.Member3 == StudentInfo.StudentId).Include(x=>x.User).Include("Student1.User").Include("Student2.User").Include("Student3.User").SingleOrDefault();
            marksDetail.GroupDetail = StudentGroup;
            var evaluatorDetail = db.EvaluatorsLists.Where(x => (x.TermId == 1) && (x.GroupId == StudentGroup.GroupId)).Include(x => x.User1).Include(x => x.User2).SingleOrDefault();
            marksDetail.Evaluator = evaluatorDetail;
            var studentMarks = db.StudentMarks.Where(x => x.EvaluationId == evaluatorDetail.EvaluationId).ToList();
            marksDetail.MarksDetail = studentMarks;
            return View(marksDetail);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Numbers Not Assigned. Please Try Later!");
                Console.Write(ex);
            }

            return View();
        }
        public ActionResult FinalEvaluation()
        {
            try
            {
            GroupMarksVM marksDetail = new GroupMarksVM();
            int UserId = int.Parse(Session["UserId"].ToString());
            var StudentInfo = db.Students.Where(x => x.UserId == UserId).First();
            StudentGroup StudentGroup = db.StudentGroups.Where(x => x.Member1 == StudentInfo.StudentId || x.Member2 == StudentInfo.StudentId || x.Member3 == StudentInfo.StudentId).Include("Student1.User").Include("Student2.User").Include("Student3.User").SingleOrDefault();
            marksDetail.GroupDetail = StudentGroup;
            var evaluatorDetail = db.EvaluatorsLists.Where(x => (x.TermId == 2) && (x.GroupId == StudentGroup.GroupId)).Include(x => x.User1).Include(x => x.User2).SingleOrDefault();
            marksDetail.Evaluator = evaluatorDetail;
            var studentMarks = db.StudentMarks.Where(x => x.EvaluationId == evaluatorDetail.EvaluationId).ToList();
            marksDetail.MarksDetail = studentMarks;
            return View(marksDetail);
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Numbers Not Assigned. Please Try Later!");
                Console.Write(ex);
            }
            
            return View();
        }
    }
}