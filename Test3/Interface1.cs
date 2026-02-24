using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test3
{
    

        public interface Vehical
        {
            public void start();
            public void stop();
        }

        class Car : Vehical
        {

            public void start()
            {
                Console.WriteLine("this is the start method");
            }

            public void stop()
            {
                Console.WriteLine("this is the stop method");
            }
        }

    }
