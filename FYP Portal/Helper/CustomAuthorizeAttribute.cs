using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Web;
using System.Web.Mvc;
using FYP_Portal.App_Start;
using Microsoft.AspNet.Identity;
using Microsoft.Owin.Security;
using Microsoft.Owin;
using FYP_Portal.App_Start;
using System.Net;
using System.IO;
using FYP_Portal.ViewModels;

namespace FYP_Portal.Helper
{
    public class CustomAuthorize : AuthorizeAttribute 
    {
        LearningContext context = new LearningContext(); // my entity  
        private readonly string[] allowedroles;
        public CustomAuthorize(params string[] roles)
        {
            this.allowedroles = roles;
        }
        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            bool authorize = false;
            foreach (var role in allowedroles)
            {
                var identity = (ClaimsPrincipal)Thread.CurrentPrincipal;

                // Get the claims values
                String userName = identity.Claims.Where(c => c.Type == ClaimTypes.Name)
                                   .Select(c => c.Value).SingleOrDefault();
                int roleId= context.Roles.SingleOrDefault(x=>x.RoleName==role).RoleId;
                var user = context.Users.Where(m => m.RoleID == roleId && m.UserName ==userName && m.isVerified == true).ToList();
                try
                {
                if (user.Count() > 0)
                {
                    authorize = true; /* return true if Entity has current user(active) with specific role */
                }
                else
                {
                    throw new Exception("Error");
                }
                }
                catch (Exception ex)
                {
                    throw (ex);
                }
            }
            return authorize;
        }
        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new HttpUnauthorizedResult();
        }
      
       
    }  
}