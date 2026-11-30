using System;
using System.Web.Optimization;

namespace FYP_Portal
{
    public class BundleConfig
    {
        // For more information on bundling, visit http://go.microsoft.com/fwlink/?LinkId=301862
        public static void RegisterBundles(BundleCollection bundles)
        {
            bundles.Add(new ScriptBundle("~/bundles/jquery").Include(
                        "~/Scripts/jquery-{version}.js"));

            bundles.Add(new ScriptBundle("~/bundles/jqueryval").Include(
                        "~/Scripts/jquery.validate*"));

            // Use the development version of Modernizr to develop with and learn from. Then, when you're
            // ready for production, use the build tool at http://modernizr.com to pick only the tests you need.
            bundles.Add(new ScriptBundle("~/bundles/modernizr").Include(
                        "~/Scripts/modernizr-*"));

            bundles.Add(new ScriptBundle("~/bundles/bootstrap").Include(
                      "~/Scripts/bootstrap.js",
                      "~/Scripts/respond.js"));

            bundles.Add(new StyleBundle("~/Content/css").Include(
  "~/bower_components/bootstrap/dist/css/bootstrap.min.css",
  "~/bower_components/font-awesome/css/font-awesome.min.css",
 
  "~/bower_components/Ionicons/css/ionicons.min.css",
  
  "~/dist/css/AdminLTE.min.css",

  "~/dist/css/skins/_all-skins.min.css",
  
 "~/bower_components/morris.js/morris.css",
  
  "~/bower_components/jvectormap/jquery-jvectormap.css",

 "~/bower_components/bootstrap-datepicker/dist/css/bootstrap-datepicker.min.css",

  "~/bower_components/bootstrap-daterangepicker/daterangepicker.css",
  
"~/Scripts/plugins/bootstrap-wysihtml5/bootstrap3-wysihtml5.min.css"
                    ));
        }
    }
}