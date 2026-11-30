using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace FYP_Portal.Models
{
    public class LoginViewModel
    {
        [Key]
        public int id { get; set; }
       
        [Required(ErrorMessage = "Please Enter Atleast 4 Characters"), MinLength(4)]
        [Display(Name = "UserName")]
        public string UserName { get; set; }

         [Required(ErrorMessage = "Please Enter Atleast 4 Characters"), MinLength(4)]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }
    }
}