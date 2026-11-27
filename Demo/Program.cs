using System.Text;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            string title = "clean code";
            string newTitle = title.ToUpper();
            Console.WriteLine(title);
            Console.WriteLine(newTitle);
            #endregion

            #region Question 2
            string title1 = "title test";
            string title2 = "title test";
            Console.WriteLine(ReferenceEquals(title1, title2)); // True
            #endregion


        }
    }
}
