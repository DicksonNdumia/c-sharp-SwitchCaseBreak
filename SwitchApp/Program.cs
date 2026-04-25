using System;

namespace  SwitchApp 
{
    class Program
    {
        static void Main(string[] args)
        {
            //Switches
            
            Console.WriteLine("What is the day today?: ");

            var day = Console.ReadLine();
            switch (day)
            {
                
               case  "Monday": 
                   Console.WriteLine("Monday");
                    break;
               case "Tuesday":
                   Console.WriteLine("Tuesday");
                   break;
               case "Wednesday":
                   Console.WriteLine("Wednesday");
                   break;
               case "Thursday":
                   Console.WriteLine("Thursday");
                   break;
               case "Friday":
                   Console.WriteLine("Friday");
                   break;
               case "Saturday":
                   Console.WriteLine("Saturday");
                   break;
               case "Sunday":
                   Console.WriteLine("Sunday");
                   break;
               default: 
                   Console.WriteLine("Please enter a valid day");
                   break;
            }
            
        }
    }
}

