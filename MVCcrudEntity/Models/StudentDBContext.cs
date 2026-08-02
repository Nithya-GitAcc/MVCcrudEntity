using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data.Entity;

namespace MVCcrudEntity.Models
{
    public class StudentDBContext:DbContext
    {
        public StudentDBContext():base("StudentDBContext")
        {

        }
        public DbSet<Student> Students {  get; set; }
    }
}