using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using FYP_Portal.App_Start;
using FYP_Portal.Models;
using FYP_Portal.Helper;


namespace FYP_Portal.Controllers
{
     [CustomAuthorize("Employee")]
    public class SupervisorController : Controller
    {
        LearningContext db = new LearningContext();

        // Evaluation Schedule Methods
        #region EvaluationSchedule

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult MidSchedule()
        {
            int UserId = int.Parse(Session["UserId"].ToString());
            var evaluationSchedule = db.EvaluatorsLists.Where(x => (x.TermId == 1) && (x.Evaluator1 == UserId || x.Evaluator2 == UserId)).Include(x => x.User1).Include(x => x.User2).Include(x => x.StudentGroup).Include("StudentGroup.Student1.User").Include("StudentGroup.Student2.User").Include("StudentGroup.Student3.User").Include("StudentGroup.Student1.Degree").Include("StudentGroup.Student1.Shift").ToList();
            return View(evaluationSchedule);
        }
        public ActionResult FinalSchedule()
        {
            int UserId = int.Parse(Session["UserId"].ToString());
            var evaluationSchedule = db.EvaluatorsLists.Where(x => (x.TermId == 2) && (x.Evaluator1 == UserId || x.Evaluator2 == UserId)).Include(x => x.User1).Include(x => x.User2).Include(x => x.StudentGroup).Include("StudentGroup.Student1.User").Include("StudentGroup.Student2.User").Include("StudentGroup.Student3.User").Include("StudentGroup.Student1.Degree").Include("StudentGroup.Student1.Shift").ToList();
            return View(evaluationSchedule);
        }

        #endregion


         // FrontEnd Views Of Marks Assigning
        #region MarksAssigningViews
        
            public ActionResult MidMarks()
            {
                int UserId = int.Parse(Session["UserId"].ToString());
                List<StudentGroup> studentGroup = db.StudentGroups.Where(x => x.SupervisorId == UserId).ToList();
                ViewBag.Groups = new SelectList(studentGroup, "GroupId", "GroupName");
           
                return View();
            }
            public ActionResult FinalMarks()
            {
                int UserId = int.Parse(Session["UserId"].ToString());
                List<StudentGroup> studentGroup = db.StudentGroups.Where(x => x.SupervisorId == UserId).ToList();
                ViewBag.Groups = new SelectList(studentGroup, "GroupId", "GroupName");

                return View();
            }

            public ActionResult MidEvaluationMarks()
            {
                try
                {
                int UserId = int.Parse(Session["UserId"].ToString());
                var stGroups = db.EvaluatorsLists.Where(x => (x.Evaluator1 == UserId || x.Evaluator2 == UserId) && (x.TermId == 1)).Include(x => x.StudentGroup).Select(x => x.StudentGroup).ToList();
                List<StudentGroup> studentGroup = stGroups;
                ViewBag.Groups = new SelectList(studentGroup, "GroupId", "GroupName");
                return View();
                }
                catch (Exception )
                {
                   return RedirectToAction("LogOff","Account");
                }
               
            }
            public ActionResult FinalEvaluationMarks()
            {
                int UserId = int.Parse(Session["UserId"].ToString());
                var stGroups = db.EvaluatorsLists.Where(x => (x.Evaluator1 == UserId || x.Evaluator2 == UserId) && (x.TermId == 2)).Include(x => x.StudentGroup).Select(x => x.StudentGroup).ToList();
                List<StudentGroup> studentGroup = stGroups;
                ViewBag.Groups = new SelectList(studentGroup, "GroupId", "GroupName");
                return View();
            }

        #endregion


        // Method Of Marks Assigning and Save to Database : Methods Calling Through AJAX and using Json
        #region MarksAssigningMethods
            
        [HttpGet]
        public JsonResult GroupsData(int groupId)
        {
            var groupsData = db.StudentGroups.Where(x => x.GroupId == groupId).Include("Student.User").Include("Student1.User").Include("Student2.User").Include("Student3.User").FirstOrDefault();
            return new JsonResult { Data = groupsData, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
        [HttpGet]
        public JsonResult MidEvaluatorDetail(int groupId)
        {
            var evluatorDetail = db.EvaluatorsLists.Where(x => x.GroupId == groupId && x.TermId == 1).SingleOrDefault();
            return new JsonResult { Data = evluatorDetail, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
        [HttpGet]
        public JsonResult FinalEvaluatorDetail(int groupId)
        {
            var evluatorDetail = db.EvaluatorsLists.Where(x => x.GroupId == groupId && x.TermId == 2).SingleOrDefault();
            return new JsonResult { Data = evluatorDetail, JsonRequestBehavior = JsonRequestBehavior.AllowGet };
        }
        [HttpPost]
        public JsonResult AddMarks(List<StudentMark> marks)
        {
            var status = false;
            if (marks != null)
            {
                foreach (var i in marks)
                {
                    var student = db.StudentMarks.Where(x => x.StudentId == i.StudentId && x.TermId == i.TermId).FirstOrDefault();
                    if (student != null)
                    {
                        student.SupervisorMarks = i.SupervisorMarks;
                        db.Entry(student).State = EntityState.Modified;
                        status = true;
                    }
                    else
                    {
                        db.StudentMarks.Add(i);
                        status = true;
                    }

                }
            }
             
            db.SaveChanges();

            return new JsonResult { Data = new { status = status } };
        }
        [HttpPost]
        public JsonResult AddEvaluationMarks(List<StudentMark> marks)
        {
            var status = false;
            int UserId = int.Parse(Session["UserId"].ToString());
            if (marks != null)
            {
                foreach (var i in marks)
                {
                    var EvaluatorDetail = db.EvaluatorsLists.Where(x=>x.EvaluationId ==i.EvaluationId).FirstOrDefault();
                    var student = db.StudentMarks.Where(x => x.StudentId == i.StudentId && x.TermId == i.TermId).FirstOrDefault();
                    if (student != null)
                    {
                        if(EvaluatorDetail.Evaluator1 == UserId)
                        {
                            student.Evaluator1Marks = i.Evaluator1Marks;
                            student.EvaluationId = i.EvaluationId;
                            db.Entry(student).State = EntityState.Modified;
                            status = true;
                        }
                        else
                        {
                            student.Evaluator2Marks = i.Evaluator2Marks;
                            student.EvaluationId = i.EvaluationId;
                            db.Entry(student).State = EntityState.Modified;
                            status = true;
                        }
                        
                    }
                    else
                    {
                        db.StudentMarks.Add(i);
                        status = true;
                    }

                }
            }

            db.SaveChanges();

            return new JsonResult { Data = new { status = status } };
        }

       #endregion

            
    }
}