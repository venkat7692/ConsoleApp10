

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp10
{
    class student
    {
        int sid;
        string sname;
        string college;
        public student()
        {
            sid = 1;
            sname = "ABC";
            college = "XYZ";

        }
        public student(int sid, string name, string college)
        {
            this.sid = sid;
            this.sname = name;
            this.college = college;
        }
        public student(int sid, string name)
        {
            this.sid = sid;
            this.sname = name;
            college = "not provided";
        }
        public void Displaystudent()
        {
            Console.WriteLine("student id is:" + sid);
            Console.WriteLine("student name is:" + sname);
            Console.WriteLine("student college is:" + college);
        }
    }
    internal class program
    {
        static void Main(string[] args)
        {
            student stu = new student();
            stu.Displaystudent();
            student stuparam = new student(101, "RAM", "sDGI");
            stuparam.Displaystudent();
            student parm = new student(102, "XYZ", "AAA");
            parm.Displaystudent();
            student pstu = new student(103, "RAj");
            pstu.Displaystudent();
        }
    }

}
