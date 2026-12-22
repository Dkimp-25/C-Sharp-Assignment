using System;
using System.Collections.Generic;
using System.Text;

namespace Day_15
{
    class Student
    {
        public string Name { get; set; }
        public int Score { get; set; }

        public Student(string Name, int Score)
        {
            this.Name = Name;
            this.Score = Score;
        }
    }

}
