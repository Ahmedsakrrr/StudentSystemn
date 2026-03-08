using System;
using System.Collections.Generic;
using System.Security.AccessControl;
using System.Text;

namespace StudentSystem1.StudentSystem.Models
{
    internal class Resource
    {
        public int ResourceId { get; set; }
        public string Name { get; set; }
        public string Url { get; set; }
        public ResourceType ResourceType { get; set; }
        public int courseId { get; set; }
         public Course Course { get; set; }
    }
}
