namespace FYP_Portal.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblUser")]
    public class User
    {
        [Key]
        public int UserId { get; set; }
        [Required(ErrorMessage = "Please Enter Your Full Name")]
        public string FullName { get; set; }
        public Nullable<bool> Gender { get; set; }
        public string Address { get; set; }
        [DataType(DataType.PhoneNumber)]
        [DisplayFormat(DataFormatString = "{0:0321-123-1234}")]
        [RegularExpression(@"^\(?([0-9]{4})\)?[-. ]?([0-9]{3})[-. ]?([0-9]{4})$", ErrorMessage = "Not a valid phone number")]
        public string Phone { get; set; }
        [DataType(DataType.EmailAddress)]
        [RegularExpression(@"^\w+([-+.']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$", ErrorMessage = "Email is not valid.")]
        public string Email { get; set; }
        [Required(ErrorMessage = "Please Enter Atleast 4 Characters"), MinLength(4)]
        public string UserName { get; set; }
    
        public string Password { get; set; }
        public bool isVerified { get; set; }
        [ForeignKey("RoleID")]
        public Role Role { get; set; } 
        public int RoleID { get; set; }
    }
}
