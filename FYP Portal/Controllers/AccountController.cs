using FYP_Portal.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Web;
using System.Web.Mvc;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using Microsoft.Owin;
using FYP_Portal.App_Start;
using System.Net;
using System.IO;
using FYP_Portal.ViewModels;
using System.Threading;
namespace FYP_Portal.Controllers
{
    public class AccountController : Controller
    {
        LearningContext db = new LearningContext();

        // Login and SignIn Method Region
        #region LoginRegion
        [AllowAnonymous]
        public ActionResult Login(string returnUrl)
        {
            try
            {
                // Verification.
                if (this.Request.IsAuthenticated)
                {
                    // Info.
                    var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;
                    String userName = identity.Claims.Where(c => c.Type == ClaimTypes.Name)
                                       .Select(c => c.Value).SingleOrDefault();
                    var user = db.Users.Where(m => m.UserName == userName && m.isVerified == true).FirstOrDefault();
                    return this.RedirectToPage(returnUrl,user);
                }
            }
            catch (Exception ex)
            {
                // Info
                Console.Write(ex);
            }

            // Info.
            return this.View();
        }
        [HttpPost]
        [AllowAnonymous]
        [ValidateAntiForgeryToken]
        public ActionResult Login(LoginViewModel model, string returnUrl)
        {
            try
            {
                // Verification.
                if (ModelState.IsValid)
                {
                    // Initialization.
                    var loginInfo = db.Users.Where(x => x.UserName.ToUpper() == model.UserName.ToUpper() && x.Password == model.Password).ToList();
                    // Verification.
                    if (loginInfo != null && loginInfo.Count() > 0)
                    {
                        // Initialization.
                        var logindetails = loginInfo.First();
                        Session["UserId"] = logindetails.UserId;
                        if (logindetails.isVerified == true)
                        {
                            this.SignInUser(logindetails.UserName, false);
                            
                            // Info.
                            return this.RedirectToPage(returnUrl, logindetails);
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "Wait for Admin Approval.");
                        }
                        
                    }

                    else
                    {
                        // Setting.
                        ModelState.AddModelError(string.Empty, "Invalid username or password.");
                    }
                }
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, "Invalid username or password.");
                // Info
                Console.Write(ex);
            }

            // If we got this far, something failed, redisplay form
            return this.View(model);
        }
       
        // Method to create session of User
        private void SignInUser(string username, bool isPersistent)
        {
            // Initialization.
            var claims = new List<Claim>();

            try
            {
                // Setting
                claims.Add(new Claim(ClaimTypes.Name, username));
                var claimIdenties = new ClaimsIdentity(claims, DefaultAuthenticationTypes.ApplicationCookie);
                var ctx = Request.GetOwinContext();
                var authenticationManager = ctx.Authentication;
                // Sign In.
                authenticationManager.SignIn(new AuthenticationProperties() { IsPersistent = isPersistent }, claimIdenties);
            }
            catch (Exception ex)
            {
                // Info
                throw ex;
            }
        }

        #endregion


        // In this Region Check User Role and Redirect to Page According To User
        #region PageRedirectRegion

        private ActionResult RedirectToLocal(string returnUrl)
        {
            try
            {
                // Verification.
                if (Url.IsLocalUrl(returnUrl))
                {
                    // Info.
                    return this.Redirect(returnUrl);
                }
            }
            catch (Exception ex)
            {
                // Info
                throw ex;
            }


            // Info.
            return this.RedirectToAction("Index", "Home");
        }

        private ActionResult RedirectToPage(string returnUrl, User user)
        {
            try
            {
                // Verification.
                if (Url.IsLocalUrl(returnUrl))
                {
                    // Info.
                    return this.Redirect(returnUrl);
                }
            }
            catch (Exception ex)
            {
                // Info
                throw ex;
            }
            if (user.RoleID == 1)
            {
                return this.RedirectToAction("Index", "Admin");
            }
            else if (user.RoleID == 2)
            {
                return this.RedirectToAction("Index", "Home");
            }
            else if (user.RoleID == 3)
            {
                return this.RedirectToAction("Index", "Student");
            }
            else
            {
                return this.RedirectToAction("Index", "Coordinator");
            }
        }

        #endregion
        


        // Logout and Signup Method here
        #region Log Out method.


        [AllowAnonymous]
        public ActionResult LogOff()
        {
            var ctx = Request.GetOwinContext();
            var authenticationManager = ctx.Authentication;
            authenticationManager.SignOut(DefaultAuthenticationTypes.ApplicationCookie);
            return RedirectToAction("Login", "Account");
        }
        [AllowAnonymous]
        public ActionResult SignUp()
        {
            ViewBag.ShiftId = new SelectList(db.Shifts, "ShiftId", "ShiftName");
            ViewBag.DegreeId = new SelectList(db.Degrees, "DegreeId", "DegreeName");
            return View();
        }
       
        [HttpPost]
        [AllowAnonymous]
        public ActionResult SignUp(StudentVM studentVM)
        {
            if (ModelState.IsValid)
            {
                User user = new User();
                user = studentVM.User;
                user.isVerified = false;
                user.RoleID = 3;
                db.Users.Add(user);
                db.SaveChanges();

                Student student = new Student();
                student = studentVM.Student;
                student.UserId = user.UserId;
                db.Students.Add(student);
                db.SaveChanges();
                return Content("<script language='javascript' type='text/javascript'>alert('Request sent to Admin, Wait for Approval');window.location = '/Account/Login';</script>");
            }
            ViewBag.ShiftId = new SelectList(db.Shifts, "ShiftId", "ShiftName");
            ViewBag.DegreeId = new SelectList(db.Degrees, "DegreeId", "DegreeName");
            return View(studentVM);
        }

        #endregion
    }
}
