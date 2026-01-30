using System;
using System.Threading;

namespace App
{
    class Program
    {
        static void Main()
        {
            var domain = AppDomain.CreateDomain("DatabaseDomain");

            var service = (DatabaseService)domain.CreateInstanceAndUnwrap(
                typeof(DatabaseService).Assembly.FullName,
                typeof(DatabaseService).FullName
            );

            service.CreateTable();

            var t1 = new Thread(() => service.CreatePerson("Alice"));
            var t2 = new Thread(() => service.ReadPerson(1));
            var t3 = new Thread(() => service.UpdatePerson(1, "Alice Updated"));
            var t4 = new Thread(() => service.DeletePerson(1));

            t1.Start();
            t1.Join();

            t2.Start();
            t3.Start();

            t2.Join();
            t3.Join();

            t4.Start();
            t4.Join();

            AppDomain.Unload(domain);

            Console.WriteLine("All threads finished");
        }
    }
}