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
using System.IO;
using FYP_Portal.Helper;

namespace FYP_Portal.Controllers
{
    public class ProjectsController : Controller
    {
        private LearningContext db = new LearningContext();

        // Employee Region : In this region All the methods related to Supervisors
        #region EmployeeRegion
        [CustomAuthorize("Employee")]
        public ActionResult SubmittedProposals()
        {
            int UserId = int.Parse(Session["UserId"].ToString());
            var projects = db.Projects.Where(x => x.StudentGroup.SupervisorId == UserId).Include(p => p.Status).Include(p => p.StudentGroup);
            return View(projects.ToList());
        }
        [CustomAuthorize("Employee")]
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Project project = db.Projects.Find(id);
            if (project == null)
            {
                return HttpNotFound();
            }
            ViewBag.StatusId = new SelectList(db.Status, "StatusId", "StatusName", project.StatusId);
            return View(project);
        }
        [CustomAuthorize("Employee")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ProjectId,ProjectTitle,SubmitDate,Remarks,FileName,FilePath,GroupId,StatusId")] Project project)
        {
            if (ModelState.IsValid)
            {
                db.Entry(project).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("SubmittedProposals");
            }
            ViewBag.StatusId = new SelectList(db.Status, "StatusId", "StatusName", project.StatusId);
            return View(project);
        }

        #endregion


        // Student Region : In this region All the methods related to students/group
        #region StudentRegion
        [CustomAuthorize("Student")]
        public ActionResult Index()
        {
            var projects = db.Projects.Where(x => x.StatusId == 2).Include(p => p.Status).Include(p => p.StudentGroup);
            return View(projects.ToList());
        }
        [CustomAuthorize("Student")]
        public ActionResult GroupProposal()
        {
            int UserId = int.Parse(Session["UserId"].ToString());
            var StudentInfo = db.Students.Where(x => x.UserId == UserId).First();
            StudentGroup StudentGroup = db.StudentGroups.Where(x => x.Member1 == StudentInfo.StudentId || x.Member2 == StudentInfo.StudentId || x.Member3 == StudentInfo.StudentId).First();
            var projects = db.Projects.Where(x => x.GroupId == StudentGroup.GroupId).Include(p => p.Status).Include(p => p.StudentGroup);
            return View(projects.ToList());
        }

        [CustomAuthorize("Student")]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Project project = db.Projects.Find(id);
            if (project == null)
            {
                return HttpNotFound();
            }
            return View(project);
        }

       [CustomAuthorize("Student")]
        public ActionResult Create()
        {
            ViewBag.GroupId = new SelectList(db.StudentGroups, "GroupId", "GroupName");
            return View();
        }

        [CustomAuthorize("Student")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ProjectId,ProjectTitle,SubmitDate,Remarks,FilePath,GroupId,StatusId")] Project project, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                var path = "";
                if (file.ContentLength > 0)
                {
                    if ((Path.GetExtension(file.FileName).ToLower() == ".doc") || (Path.GetExtension(file.FileName).ToLower() == ".docx") || (Path.GetExtension(file.FileName).ToLower() == ".pdf"))
                    {
                        path = Path.Combine(Server.MapPath("~/Content/projects/"), file.FileName);
                        project.FileName = file.FileName;
                        project.FilePath = "/Content/projects/" + file.FileName;
                        file.SaveAs(path);
                        project.SubmitDate = DateTime.Now;
                        project.StatusId = 1;
                        db.Projects.Add(project);
                        db.SaveChanges();
                        return RedirectToAction("GroupProposal");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Please Select Word or PDF File!");
                    }
                }
            }
            ViewBag.GroupId = new SelectList(db.StudentGroups, "GroupId", "GroupName", project.GroupId);
            return View(project);
        }



        #endregion



        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Project project = db.Projects.Find(id);
            if (project == null)
            {
                return HttpNotFound();
            }
            return View(project);
        }

        // POST: Projects/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Project project = db.Projects.Find(id);
            db.Projects.Remove(project);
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
    }
}
