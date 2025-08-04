using SchoolProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SchoolProject.ViewModels
{
    public class StudentViewModel
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime DOB { get; set; }
        public DateTime Dateofjoin { get; set; } = DateTime.Now;
        public bool Selected { get; set; }
        public string KeyId { get; set; }
        public bool SelectAll { get; set; }
        public StudentViewModel()
        {

        }
        public StudentViewModel(Student student)
        {
            FirstName = student.FirstName;
            LastName = student.LastName;
            DOB = student.DOB;
            Dateofjoin = student.Dateofjoin;
            KeyId = student.KeyId;
        }
    }
}
