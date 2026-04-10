namespace _0410_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Person p = new Person();
            
            Console.WriteLine(p.name);

            Person p1 = new Person("帶入後參數的名字");

            Console.WriteLine(p1.name);

            Student std= new Student();

            Console.WriteLine(std.name);

            Student std1 = new Student("主程式帶入參數的名字");

            Console.WriteLine(std1.name);

            Console.WriteLine(std1.Info());
        }

    }
}
