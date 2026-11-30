using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Security.Claims;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using FYP_Portal.App_Start;
using FYP_Portal.Models;
using FYP_Portal.Helper;

namespace FYP_Portal.Controllers
{
    [CustomAuthorize("Admin")]
    public class AdminController : Controller
    {

        LearningContext db = new LearningContext();
        // GET: Admin

        public ActionResult Index()
        {
            return View();
        }

        public ActionResult PendingStudents()
        {
            return View(db.Students.Include(x => x.Shift).Include(x => x.Degree).Include(x => x.User).Where(x => x.User.isVerified == false).ToList());
        }
        public ActionResult RegisteredStudents()
        {
            return View(db.Students.Include(x => x.Shift).Include(x => x.Degree).Include(x => x.User).ToList());
        }


        public ActionResult AcceptStudent(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            User user = db.Users.Find(id);
            if (user == null)
            {
                return HttpNotFound();
            }
            else
            {
                user.isVerified = true;
                db.Entry(user).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
        }

        public ActionResult Groups()
        {
            var studentGroups = db.StudentGroups.Include(x => x.Status).Include(x => x.User).Include("Student.User").Include("Student.Shift").Include("Student.Degree").Include("Student1.User").Include("Student2.User").Include("Student3.User");
            return View(studentGroups.ToList());
        }

        public ActionResult Employees()
        {
            var user = db.Users.Where(x => x.RoleID == 2 || x.RoleID == 4 || x.RoleID == 1).Include(x => x.Role);
            return View(user.ToList());
        }


        public ActionResult Create()
        {
            ViewBag.RoleId = new SelectList(db.Roles, "RoleId", "RoleName");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(User user)
        {
            if (ModelState.IsValid)
            {
                db.Users.Add(user);
                db.SaveChanges();
                return RedirectToAction("Employees");
            }
            ViewBag.RoleId = new SelectList(db.Roles, "RoleId", "RoleName", user.RoleID);
            return View(user);
        }

        // POST: Projects/Delete/5
        // [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            User user = db.Users.Find(id);
            db.Users.Remove(user);
            db.SaveChanges();
            return RedirectToAction("Employees");
        }

    }
}