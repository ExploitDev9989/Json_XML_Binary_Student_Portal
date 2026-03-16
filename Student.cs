using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WinFormsApp1
{
    [Serializable]
    public class Student
    {
        public int StudentId { get; set; }
        public string FirstName { get; set; }
        public int Age { get; set; }
        public float GPA { get; set; }
    }
}
