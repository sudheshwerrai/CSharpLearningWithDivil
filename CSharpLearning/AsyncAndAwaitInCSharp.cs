
using System.Threading.Tasks;
using System.Threading;
using System;

namespace AsyncAndAwaitInCSharp
{
    class Program
    {
        #region Async Await, Multi Threading And Cancellation token example
        public static async Task FirstAsyncMethod(CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine("During First async method call the thread id is:"
               + Thread.CurrentThread.ManagedThreadId);

                await Task.Delay(20000, cancellationToken);

                Console.WriteLine("After First Async method call the thread id is:"
                    + Thread.CurrentThread.ManagedThreadId);
            }
            catch (Exception ex)
            {
                if (cancellationToken.IsCancellationRequested == true)
                {
                    Console.WriteLine("First aysnc method cancelled due to long wait");
                }
            }

        }

        //public static async Task FirstAsyncMethod()
        //{
        //    try
        //    {
        //        Console.WriteLine("During First async method call the thread id is:"
        //       + Thread.CurrentThread.ManagedThreadId);

        //        await Task.Delay(20000);

        //        Console.WriteLine("After First Async method call the thread id is:"
        //            + Thread.CurrentThread.ManagedThreadId);
        //    }
        //    catch (Exception ex)
        //    {
        //        //if (cancellationToken.IsCancellationRequested == true)
        //        //{
        //        //    Console.WriteLine("First aysnc method cancelled due to long wait");
        //        //}
        //    }

        //}

        public static async Task SecondAsyncMethod()
        {
            Console.WriteLine("During Second async method call the thread id is:"
                + Thread.CurrentThread.ManagedThreadId);

            await Task.Delay(1000);

            Console.WriteLine("After Second Async method call the thread id is:"
                + Thread.CurrentThread.ManagedThreadId);
        }

        public static async Task ThirdAsyncMethod()
        {
            Console.WriteLine("During Third async method call the thread id is:"
                + Thread.CurrentThread.ManagedThreadId);

            await Task.Delay(30000);

            Console.WriteLine("After Third Async method call the thread id is:"
                + Thread.CurrentThread.ManagedThreadId);
        }

        public static void FirstMethod()
        {
            Console.WriteLine("During First method call the thread id is:"
                + Thread.CurrentThread.ManagedThreadId);
            Thread.Sleep(10000);
            Console.WriteLine("After First method call the thread id is:"
               + Thread.CurrentThread.ManagedThreadId);
        }

        public static void SecondMethod()
        {
            Console.WriteLine("During Second method call the thread id is:"
                + Thread.CurrentThread.ManagedThreadId);
            Thread.Sleep(10000);
            Console.WriteLine("After Second method call the thread id is:"
               + Thread.CurrentThread.ManagedThreadId);
        }

        public static void ThirdMethod()
        {
            Console.WriteLine("During Third method call the thread id is:"
                + Thread.CurrentThread.ManagedThreadId);
            Thread.Sleep(10000);
            Console.WriteLine("After Third method call the thread id is:"
               + Thread.CurrentThread.ManagedThreadId);
        }

        public static async Task ExecuteAllAsyncMethod()
        {
            CancellationTokenSource cancellationTokenSource
                = new CancellationTokenSource(10000);

            var firstMethod = FirstAsyncMethod(cancellationTokenSource.Token);
            //var firstMethod = FirstAsyncMethod();

            var secondMethod = SecondAsyncMethod();
            var thirdMethod = ThirdAsyncMethod();

            await Task.WhenAll(firstMethod, secondMethod, thirdMethod);
        }

        public static void ExecuteAllMethod()
        {
            Thread t1 = new Thread(FirstMethod);
            Thread t2 = new Thread(SecondMethod);
            Thread t3 = new Thread(ThirdMethod);

            t1.Start();
            t2.Start();
            t3.Start();
        }

        #endregion

        static async Task Main()
        {
            #region Async Await, Multi Threading And Cancellation token example
            Console.WriteLine("Async Methods are calling");
            await ExecuteAllAsyncMethod();

            Console.WriteLine("Methods are calling");
            ExecuteAllMethod();
            #endregion
        }
    }
}