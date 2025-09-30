using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.IO;


namespace ConsoleApp47
{
    internal class Program
    {
        static string path = "name_list.txt";
        static void Main(string[] args)
        {
                Thread thread = Thread.CurrentThread;
                thread.Name = "Main Thread";
                //Console.WriteLine("Current Thread Name: " + thread.Name);

                Thread electrician = new Thread(def);
                electrician.Name = "Electrician Thread";

                Thread plumber = new Thread(xyz);
                plumber.Name = "Plumber Thread";

                Thread carpenter = new Thread(abc);
                carpenter.Name = "Carpenter Thread";

                electrician.Start();
                plumber.Start();
                carpenter.Start();
            }
            

        private static void abc()
        {
            Console.WriteLine("hello i am carpenter . i started my work");
            int time = 3000;
            Thread.Sleep(time);
            Console.WriteLine("hello i am carpenter . i did my work");
            Console.WriteLine("Current Thread Name: " + Thread.CurrentThread.Name + " wd in " + time / 1000);
        }

        private static void def()
        {
            Console.WriteLine("hello i am electrician . i started my work");
            int time = 5000;
            Thread.Sleep(time);
            Console.WriteLine("hello i am electrician.i did my work");
            Console.WriteLine("Current Thread Name: " + Thread.CurrentThread.Name + " wd in " + time / 1000);


        }

        private static void xyz()
        {
            Console.WriteLine("hello i am plumber . i started my work");
            int time = 1000;
            Thread.Sleep(time);
            Console.WriteLine("hello i am plumber.i did my work");
            Console.WriteLine("Current Thread Name: " + Thread.CurrentThread.Name + " wd in " + time / 1000);
        }
    }
}
        
    

