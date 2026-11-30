

using System;
using System.Threading;

namespace CSharpLearning
{
    class ThreadingInCSharp
    {
        void FirstMethod()        
        {
            Console.WriteLine("First Method ThredId:" + Thread.CurrentThread.ManagedThreadId);
            for (int i = 0; i < 100; i++)
            {
                Console.WriteLine("First Method:"+i);
            }
        }

        void SecondMethod()
        {
            Console.WriteLine("Second Method ThredId:" + Thread.CurrentThread.ManagedThreadId);
            for (int i = 0; i < 100; i++)
            {
                if(i==50)
                {
                    Console.WriteLine("Secod method is sleeping...Please wait...");
                    Thread.Sleep(5000);
                    Console.WriteLine("Secod method just woke up.....");
                }
                Console.WriteLine("Second Method:" + i);
            }
        }

        void ThirdMethod()
        {
            Console.WriteLine("Third Method ThredId:" + Thread.CurrentThread.ManagedThreadId);
            for (int i = 0; i < 100; i++)
            {
                Console.WriteLine("Third Method:" + i);
            }
        }
        static void Main()
        {
            Console.WriteLine("Main Method ThredId:"+Thread.CurrentThread.ManagedThreadId); 
            Console.WriteLine("Main Method");

            var obj = new ThreadingInCSharp();
            Thread forFirstMethod = new Thread(obj.FirstMethod);
            Thread forSecndMethod = new Thread(obj.SecondMethod);
            Thread forThirdMethod = new Thread(obj.ThirdMethod);
            forFirstMethod.Start();
            forSecndMethod.Start();
            forThirdMethod.Start();
        }
    }
}
