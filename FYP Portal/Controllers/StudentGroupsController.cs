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
    public class StudentGroupsController : Controller
    {
        private LearningContext db = new LearningContext();

        // Employee Region : In this region All the methods related to Supervisors
        #region EmployeeRegion
        [CustomAuthorize("Employee")]
        public ActionResult Index()
        {
            int UserId = int.Parse(Session["UserId"].ToString());
            var studentGroups = db.StudentGroups.Where(x => x.SupervisorId == UserId && x.StatusId==2).Include("Student.User").Include("Student.Shift").Include("Student.Degree").Include("Student1.User").Include("Student2.User").Include("Student3.User");
            return View(studentGroups.ToList());
        }
        [CustomAuthorize("Employee")]
        public ActionResult GroupRequests()
        {
            int UserId = int.Parse(Session["UserId"].ToString());
            var studentGroups = db.StudentGroups.Where(x => x.SupervisorId == UserId && x.StatusId == 1).Include("Student.User").Include("Student.Shift").Include("Student.Degree").Include("Student1.User").Include("Student2.User").Include("Student3.User");
            return View(studentGroups.ToList());
        }
        [CustomAuthorize("Employee")]
        public ActionResult AcceptGroup(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            StudentGroup group = db.StudentGroups.Find(id);
            if (group == null)
            {
                return HttpNotFound();
            }
            else
            {
                group.StatusId = 2;
                db.Entry(group).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
        }
        [CustomAuthorize("Employee")]
        public ActionResult CancelRequest(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            StudentGroup group = db.StudentGroups.Find(id);
            if (group == null)
            {
                return HttpNotFound();
            }
            else
            {
                group.StatusId = 4;
                db.Entry(group).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("GroupRequests", "StudentGroups");
            }
        }
        [CustomAuthorize("Employee")]
        public ActionResult RejectGroup(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            StudentGroup group = db.StudentGroups.Find(id);
            if (group == null)
            {
                return HttpNotFound();
            }
            else
            {
                group.StatusId = 3;
                db.Entry(group).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("GroupRequests", "StudentGroups");
            }
        }
        #endregion
       
        // Student Region : In this region All the methods related to students/group
        #region StudentRegion
        [CustomAuthorize("Student")]       
        public ActionResult Details()
        {
            int UserId = int.Parse(Session["UserId"].ToString());
            var StudentInfo = db.Students.Where(x => x.UserId == UserId).First();
            StudentGroup StudentGroup = db.StudentGroups.Where(x => x.Member1 == StudentInfo.StudentId || x.Member2 == StudentInfo.StudentId || x.Member3 == StudentInfo.StudentId).Include("Student.User").Include("Student1.User").Include("Student2.User").Include("Student3.User").Include(x => x.User).Include(x => x.Status).First();
            if (StudentGroup == null)
            {
                return HttpNotFound();
            }
            return View(StudentGroup);
        }

        // GET: StudentGroups/Create
        [CustomAuthorize("Student")]
        public ActionResult Create()
        {
            int UserId = int.Parse(Session["UserId"].ToString());
            var StudentInfo = db.Students.Where(x => x.UserId == UserId).First();
            var Students = db.Students.Where(x => x.ShiftId == StudentInfo.ShiftId && x.DegreeId == StudentInfo.DegreeId).Include(x => x.User).ToList();
            ViewBag.Student1 = new SelectList(Students, "StudentId", "User.FullName");
            ViewBag.Student2 = new SelectList(Students, "StudentId", "User.FullName");
            ViewBag.tblUser = new SelectList(db.Users.Where(x => x.RoleID == 2).ToList(), "UserId", "FullName");
            return View();
        }

        // POST: StudentGroups/Create
        [CustomAuthorize("Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "GroupId,GroupName,Member1,Member2,Member3,SupervisorId,RequestId,StatusId")] StudentGroup studentGroup)
        {
            int UserId = int.Parse(Session["UserId"].ToString());
            var StudentInfo = db.Students.Where(x => x.UserId == UserId).First();
            if (ModelState.IsValid)
            {
                studentGroup.Member1 = StudentInfo.StudentId;
                studentGroup.RequestId = StudentInfo.StudentId;
                studentGroup.StatusId = 1;
                db.StudentGroups.Add(studentGroup);
                db.SaveChanges();
                return RedirectToAction("Details");
            }
            return View(studentGroup);
        }

        // GET: StudentGroups/Edit/5
        [CustomAuthorize("Student")]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            StudentGroup studentGroup = db.StudentGroups.Find(id);
            if (studentGroup == null)
            {
                return HttpNotFound();
            }
            ViewBag.tblUser = new SelectList(db.Users.Where(x => x.RoleID == 2).ToList(), "UserId", "FullName");
            return View(studentGroup);
        }

        // POST: StudentGroups/Edit/5
        [CustomAuthorize("Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "GroupId,GroupName,Member1,Member2,Member3,SupervisorId,RequestId,StatusId")] StudentGroup studentGroup)
        {
            if (ModelState.IsValid)
            {
                studentGroup.StatusId = 1;
                db.Entry(studentGroup).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.tblUser = new SelectList(db.Users.Where(x => x.RoleID == 2).ToList(), "UserId", "FullName");
            return View(studentGroup);
        }
        #endregion


        // That time not in use
        #region Other
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            StudentGroup studentGroup = db.StudentGroups.Find(id);
            if (studentGroup == null)
            {
                return HttpNotFound();
            }
            return View(studentGroup);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            StudentGroup studentGroup = db.StudentGroups.Find(id);
            db.StudentGroups.Remove(studentGroup);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
        #endregion
    }
}
