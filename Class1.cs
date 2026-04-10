using System;

    public class Student : Person
    {
        static string name = "std靜態資料型別設字";

        public Student() : base()
        {

        }
        public Student(string name) : base(name)
        {

        }

        public new string Info()
        {
            //return "學生的Info";

            return base.Info();
        }

    }
