using System;
using Book_Category;
using library;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Books_Class bc = new Books_Class();

            #region q1
            // Console.WriteLine(bc.password);
            //  Compile error: because password is private,

            #endregion

            #region q2
            Console.WriteLine(bc.copiesInStock);
            // yes it compiles because internal members are accessible only inside their own project

            #endregion

            #region q3 

            Console.WriteLine(bc.title);
            #endregion



            #region q4

            Console.WriteLine(bc.genre);
            #endregion
            #region q5
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            #endregion
            #region q6
            int genreNumber = 1;
            Console.WriteLine((Genre)1);
            #endregion
            #region q7
            Genre genre2 = Genre.Fiction;
            string text = genre2.ToString();
            Console.WriteLine(text);
            #endregion
            #region q8 
            string genreText = "Science";
          Genre genre=(Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(genre);
            #endregion
            #region q9
            string genreText2 = "Mystery";

            if (Enum.TryParse(genreText2, out Genre genre3))
            {
                Console.WriteLine(genre3);
            }
            else
            {
               Console.WriteLine("Unknown genre");   // this prints
            }

            #endregion
        }
    }
    }