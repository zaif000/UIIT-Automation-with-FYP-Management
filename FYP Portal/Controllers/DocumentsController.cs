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
    
    public class DocumentsController : Controller
    {
        private LearningContext db = new LearningContext();

        // GET: Documents
        [CustomAuthorize("Coordinator")]
        public ActionResult Index()
        {
            return View(db.Documents.ToList());
        }
        [CustomAuthorize("Student")]
        public ActionResult HelpingMaterial()
        {
            return View(db.Documents.ToList());
        }

        // GET: Documents/Details/5
        [CustomAuthorize("Coordinator")]
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Document document = db.Documents.Find(id);
            if (document == null)
            {
                return HttpNotFound();
            }
            return View(document);
        }

        // GET: Documents/Create
        [CustomAuthorize("Coordinator")]
        public ActionResult Create()
        {
            return View();
        }

        // POST: Documents/Create
        [CustomAuthorize("Coordinator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "DocID,FileName,FilePath,Remarks")] Document document, HttpPostedFileBase file)
        {
            if (ModelState.IsValid)
            {
                var path = "";
                if (file.ContentLength > 0)
                {
                    if ((Path.GetExtension(file.FileName).ToLower() == ".doc") || (Path.GetExtension(file.FileName).ToLower() == ".docx") || (Path.GetExtension(file.FileName).ToLower() == ".pdf") || (Path.GetExtension(file.FileName).ToLower() == ".pptx") || (Path.GetExtension(file.FileName).ToLower() == ".xlsx"))
                    {
                        path = Path.Combine(Server.MapPath("~/Content/guide/"), file.FileName);
                        document.FileName = file.FileName;
                        document.FilePath = "/Content/guide/" + file.FileName;
                        document.SubmitDate = DateTime.Now;
                        file.SaveAs(path);
                        db.Documents.Add(document);
                        db.SaveChanges();
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError(string.Empty, "Please Select Word or PDF File!");
                    }
                }
            }
           
            return View(document);
        }

        

        // GET: Documents/Delete/5
        [CustomAuthorize("Coordinator")]
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Document document = db.Documents.Find(id);
            if (document == null)
            {
                return HttpNotFound();
            }
            return View(document);
        }

        // POST: Documents/Delete/5
        [CustomAuthorize("Coordinator")]
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Document document = db.Documents.Find(id);
            db.Documents.Remove(document);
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
