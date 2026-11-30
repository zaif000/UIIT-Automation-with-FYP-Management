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
using FYP_Portal.ViewModels;


namespace FYP_Portal.Controllers
{
    [CustomAuthorize("Coordinator")]
    public class CoordinatorController : Controller
    {
        LearningContext db = new LearningContext();

        public ActionResult Index()
        {
            
            return View();
        }

        [AllowAnonymous]
        public ActionResult SupervisorGroup()
        {
            var supervisors = (from c in db.StudentGroups

                               group c by new { c.SupervisorId, c.User } into grouping
                               select new
                               {
                                   UserId = grouping.Key.SupervisorId,
                                   SupervisorName = grouping.Key.User.FullName,
                                   Count = grouping.Count()
                               }).ToList();
            var data = supervisors.Select(x =>
                new SupervisorGroups
                {
                    UserId = x.UserId,
                    SupervisorName = x.SupervisorName,
                    Count = x.Count
                });

            List<SupervisorGroups> list = data.ToList();
            return PartialView(list);
        }


        public ActionResult BSCS_Students()
        {
            var students = db.Students.Where(x => x.DegreeId == 1).Include(x => x.Shift).Include(x => x.User).ToList();
            return View(students);
        }
        public ActionResult BSIT_Students()
        {
            var students = db.Students.Where(x => x.DegreeId == 2).Include(x => x.Shift).Include(x => x.User).ToList();
            return View(students);
        }
        public ActionResult MCS_Students()
        {
            var students = db.Students.Where(x => x.DegreeId == 4).Include(x => x.Shift).Include(x => x.User).ToList();
            return View(students);
        }
        public ActionResult MIT_Students()
        {
            var students = db.Students.Where(x => x.DegreeId == 3).Include(x => x.Shift).Include(x => x.User).ToList();
            return View(students);
        }
        public ActionResult GroupsList()
        {
            var studentGroups = db.StudentGroups.Include(x => x.User).Include("Student.User").Include("Student.Shift").Include("Student.Degree").Include("Student1.User").Include("Student2.User").Include("Student3.User");
            return View(studentGroups.ToList());
        }

        [HttpGet]
        public ActionResult AssignSupervisor()
        {
            List<StudentGroup> studentGroup = db.StudentGroups.ToList();
            ViewBag.Groups = new SelectList(studentGroup, "GroupId", "GroupName");
            ViewBag.tblUser = new SelectList(db.Users.Where(x => x.RoleID == 2).ToList(), "UserId", "FullName");
            return View();
        }
        [HttpPost]
        public ActionResult AssignSupervisor(StudentGroup studentGroup)
        {
            if (ModelState.IsValid)
            {
                StudentGroup Group = db.StudentGroups.Find(studentGroup.GroupId);
                Group.SupervisorId = studentGroup.SupervisorId;
                db.Entry(Group).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("GroupsList");
            }
            List<StudentGroup> studentGroups = db.StudentGroups.ToList();
            ViewBag.Groups = new SelectList(studentGroups, "GroupId", "GroupName");
            ViewBag.tblUser = new SelectList(db.Users.Where(x => x.RoleID == 2).ToList(), "UserId", "FullName");
            return View(studentGroup);
        }
        [HttpGet]
        public ActionResult MidMarks()
        {
            var marksdetail = db.StudentMarks.Where(x => x.TermId == 1).Include("Student.User").Include("Student.Shift").Include("Student.Degree").Include(x => x.StudentGroup).Include("StudentGroup.User").Include("EvaluatorsList.User1").Include("EvaluatorsList.User2").ToList();

            return View(marksdetail);
        }
        [HttpGet]
        public ActionResult FinalMarks()
        {
            var marksdetail = db.StudentMarks.Where(x => x.TermId == 2).Include("Student.User").Include("Student.Shift").Include("Student.Degree").Include(x => x.StudentGroup).Include("StudentGroup.User").Include("EvaluatorsList.User1").Include("EvaluatorsList.User2").ToList();

            return View(marksdetail);
        }

        public ActionResult MidSchedule()
        {
            return View();
        }
        [HttpPost]
        public ActionResult MidSchedule(List<EvaluatorsList> evalList)
        {
            try
            {
                foreach (var i in evalList)
                {
                    i.TermId = 1;
                    db.EvaluatorsLists.Add(i);
                    db.SaveChanges();
                }
            }catch(Exception e){
                ModelState.AddModelError(string.Empty, "Error Occured, Please Enter Correct Values");
            }
            return View();
        }

        public ActionResult FinalSchedule()
        {
            return View();
        }
        [HttpPost]
        public ActionResult FinalSchedule(List<EvaluatorsList> evalList)
        {
            try
            {
                foreach (var i in evalList)
                {
                    i.TermId = 2;
                    db.EvaluatorsLists.Add(i);
                    db.SaveChanges();
                }
            } catch(Exception e){
                ModelState.AddModelError(string.Empty, "Error Occured, Please Enter Correct Values");
            }
            return View();
        }
        public ActionResult _MidSchedule(int id)
        {
            ViewBag.Rows = db.StudentGroups.Where(x => x.SupervisorId == id).Count();
            List<StudentGroup> studentGroups = db.StudentGroups.Where(x => x.SupervisorId == id).ToList();
            ViewBag.Groups = new SelectList(studentGroups, "GroupId", "GroupName");
            ViewBag.Eval1 = new SelectList(db.Users.Where(x => x.RoleID == 2).ToList(), "UserId", "FullName");
            return PartialView();
        }


    }
}