using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using System.ComponentModel.DataAnnotations;

namespace MVCcrudEntity.Models
{
    public class Student
    {
        [Key]
        public int StudentID { get; set;}
        [Required(ErrorMessage ="Enter Student Name")]
        public string StudentName { get; set;}

        [Range(18,60)]
        public int Age { get; set; }
        public string Department { get; set;}
        public string City { get; set;}

    }

}