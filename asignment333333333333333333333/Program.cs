namespace asignment333333333333333333333
{
    internal class Program
    {
        static void Main(string[] args)
        {
            namespace assignment_33333
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                using System;
                using System.Collections.Generic;
                using System.Linq;
                using System.Text;
                using System.Threading.Tasks;

namespace ConsoleApplication2
        {
            class Program
            {
                static void Main(string[] args)
                {
                    #region Q1 What will this print and explain what happens?
                    double d = 9.99;
                    int x = (int)d;
                    Console.WriteLine(x); //output 9 removes the decimal part(explicit casting)
                    #endregion
                    #region Q2 This code doesn’t compile. Fix it with the smallest change
                    int n = 5;
                    double d2 = n / 2.0;
                    Console.WriteLine(d2); // Output: 2.5 both integer so integer division occured  change one to double to force floating point division

                    #endregion
                    #region Q3 You read a number from user input. Write the correct line to get age as int.

                    int age = int.Parse(Console.ReadLine());
                    #endregion
                    #region Q4 What happens here and why?
                    string s = "12a";
                    int Y = int.Parse(s);
                    Console.WriteLine(Y); //Runtime Exception (FormatException) the string contain character cannot parse to int 
                    #endregion
                    #region Q5 Print "Invalid" if conversion fails, otherwise print the number.
                    string G = "12a";
                    int u;
                    if (int.TryParse(G, out u))
                    {
                        Console.WriteLine(u);
                    }
                    else
                    {
                        Console.WriteLine("Invalid");
                    }
                    #endregion

                    #region Q6 What will this print and explain 
                    object o = 10;
                    int a = (int)o;
                    Console.WriteLine(a + 1); //11 object contain integer value ,casting is valid

                    #endregion
                    #region Q7 What will this print and explain why and if there is a problem handle it?
                    /* object o = 10;
                      long x = (long)o;
                      Console.WriteLine(x);    InvalidCastException
                        */

                    object m = 10;
                    long q = Convert.ToInt64(m);
                    Console.WriteLine(q);  // object hold int not long direct casting is invalid




                    #endregion
                    #region Q8 Avoid exceptions and print -1 if conversion isn’t possible

                    #endregion
                    #region Q9 What will this print and explain why?
                    string? name = null;
                    Console.WriteLine(name?.Length);
                    //  blank line null conditional operator prevent exception and return null 
                    #endregion
                    #region Q10 What will this print and explain the process
                    string? name2 = null;
                    int length = name2?.Length ?? 0;
                    //0 replace null to 0
                    #endregion
                    #region Q11 What’s wrong with this “safe” code
                    int x = int.Parse(s ?? "0");
                    //exception may happen
                    #endregion
                    #region Q12 What happens here?
                    Console.WriteLine(s!.Length);
                    //null refernce exception
                    #endregion
                    #region Q13 What will this print
                    int x = Convert.ToInt32(s);
                    Console.WriteLine(x); //0
                    #endregion
                    #region Q14Compare results.
                    //string? s = null;
                    // A
                    // int a = int.Parse(s); exception
                    // B
                    //int b = Convert.ToInt32(s); 0
                    //Console.WriteLine(b);
                    #endregion
                    #region Q15 Complete the line to print "Guest" when user is null,
                    //otherwise print the user name in uppercase:
                    //  string? user = null;
                    //
                    #endregion

                }

            }
        }

    }
}
}

        }
    }
}
