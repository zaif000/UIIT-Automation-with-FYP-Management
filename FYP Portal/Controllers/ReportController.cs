using CrystalDecisions.CrystalReports.Engine;
using FYP_Portal.App_Start;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace FYP_Portal.Controllers
{
    public class ReportController : Controller
    {
        LearningContext db = new LearningContext();
        // GET: Report
        public ActionResult Index()
        {
            return View();
        }

        public FileStreamResult StudentList()
        {
            ReportDocument rd = new ReportDocument();
            rd.Load(Path.Combine(Server.MapPath("~/Reports"), "rpStudentList.rpt"));
            var dataList = db.StudentLists.ToList();
            rd.SetDataSource(dataList);
            Response.Buffer = false;
            Response.ClearContent();
            Response.ClearHeaders();


            Stream stream = rd.ExportToStream(CrystalDecisions.Shared.ExportFormatType.PortableDocFormat);
            stream.Seek(0, SeekOrigin.Begin);
            Response.AddHeader("Content-Disposition", "inline; filename=StudentList.pdf");
            return File(stream, "application/pdf");
        }
    }
}
