namespace StactivMethod
{
    internal class Program
    {
        public class Student
        {
            private int rollno;
            private string name;
            private static string college = "BBDIT";
            //constructor to initialize the variable
            public Student(int rollno, string name)
            {
                this.rollno = rollno;
                this.name = name;
            }
            //static method to change the value of static variable
            public static void Change()
            {
                college = "CODEGYM";
            }
            public void Display()
            {
                Console.WriteLine(rollno + " " + name + " " + college);
            }
        }
        static void Main(string[] args)
        {

            Student.Change();
            Student s1 = new Student(111, "Hoang");
            Student s2 = new Student(222, "Khanh");
            Student s3 = new Student(333, "Nam");
            s1.Display();
            s2.Display();
            s3.Display();
        }
    }
}
