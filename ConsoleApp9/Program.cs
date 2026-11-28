using System.Drawing;

namespace ConsoleApp9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01
            //Add a private string password = "secret"; field to a Book class. Try to print it from Main (outside the class). What happens, and why?
            //Book b1 = new Book();
            //b1.password;
            //اداني ايرور لانه بالنسبه لانه مش بيكون غير داخل الكلاس الي هوه في بس
            #endregion
            #region Q02
            //Add an internal int copiesInStock = 5; field to Book.Print it from Main.Does it compile? Why?
            //Book book = new Book();
            //Console.WriteLine(book.copiesInStock);
            //هتنطبع عادي لانه في نفس namespace
            #endregion
            #region Q03
            //Add a public string Title; field to Book.Set it and print it from Main.
            //Book book = new Book();
            //Console.WriteLine(book.title);
            #endregion
            #region Q04
            //Declare an enum Genre { Fiction, NonFiction, Science }. Add a Genre property to Book, assign it Genre.Science, and print it.
            //Book b1 = new Book();
            //b1.G = Genre.Science;
            //Console.WriteLine(b1.G);
            #endregion
            #region Q05
            //Using the Genre enum above, print the underlying int value of Genre.Fiction, Genre.NonFiction, and Genre.Science by casting each to int.
            //Console.WriteLine((int)Genre.Fiction);
            //Console.WriteLine((int)Genre.NonFiction);
            //Console.WriteLine((int)Genre.Science);
            #endregion
            #region Q06
            //Given int genreNumber = 1;, cast it into a Genre value and print the result.
            //int genreNumber = 1;
            //Genre G1 =(Genre)genreNumber;
            //Console.WriteLine(G1);
            #endregion
            #region Q07
            //Given Genre genre = Genre.Fiction;, convert it into a string using ToString() and print it.
            //Genre genre = Genre.Fiction;
            //Console.WriteLine(genre.ToString());
            #endregion
            #region Q08
            //Given string genreText = "Science";, convert it into a Genre value using Enum.Parse() and print the r sult.
            //string genreText = "Science";
            //Genre genre = (Genre)Enum.Parse(typeof(Genre), genreText);
            //Console.WriteLine(genre);
            #endregion
            #region Q09
            //Given string genreText = "Mystery"; (not a valid Genre value), use Enum.TryParse() to attempt the conversion. Print "Unknown genre" if it fails
            string genreText = "Mystery";
            if (Enum.TryParse(genreText, out Genre genre))
                Console.WriteLine(genre);
            else
                Console.WriteLine("Unknown genre");
            #endregion
        }

    }

}
