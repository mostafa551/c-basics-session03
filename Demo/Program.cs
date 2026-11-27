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


            #region Question 3
            StringBuilder bookList = new StringBuilder();
            bookList.Append("Book List");
            bookList.Append(" - updated");
            Console.WriteLine(bookList);
            #endregion

            #region Question 4
            bookList.Replace("Book List", "Library");
            Console.WriteLine(bookList);
            #endregion


            #region Question 5
            string _title = "Clean Code";
            int pages = 464;
            Console.WriteLine("Book: " + _title + ", " + "Pages: " + pages);
            #endregion


            #region Question 6
            string result = $"Book: {_title}, Pages: {pages}";
            Console.WriteLine(result);
            #endregion

            #region Question 7
            string resultTwo = string.Format("Book: {0}, Pages: {1}", _title, pages);
            Console.WriteLine(resultTwo);
            #endregion



            #region Question 8
            int bookPages = 464;
            if (bookPages > 300)
            {
                Console.WriteLine("Long Book");
            }
            else
            {
                Console.WriteLine("Long Book");
            }
            #endregion


            #region Question 9
            int bookPages2 = 464;
            bool isAvailable = true;
            if (bookPages2 > 300 && isAvailable)
            {
                Console.WriteLine("You can borrow this book");
            }
            #endregion


            #region Question 10
            string _title2 = "Refactoring";
            switch (_title2)
            {
                case "Clean Code":
                    Console.WriteLine("Great choice!");
                    break;
                case "Refactoring":
                    Console.WriteLine("Nice pick!");
                    break;
                default:
                    Console.WriteLine("Never heard of it");
                    break;
            }

            #endregion


            #region Question 11
            int _pages = 464;
            string sizeLabel = _pages > 300 ? "Long Book" : "Short Book";
            Console.WriteLine(sizeLabel);
            #endregion



            #region Question 12
            string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            for (int i = 0; i < books.Length; i++)
            {
                Console.WriteLine($"{i + 1}- {books[i]}");
            }
            #endregion

            #region Question 13
            int j = 0;
            while (j < books.Length)
            {
                Console.WriteLine($"{j + 1}- {books[j]}");
                j++;
            }
            #endregion

            #region Question 14
            string testTitle = "Checking book...";
            int x = 3;
            do
            {
                Console.WriteLine(testTitle);
                x--;
            } while (x > 0);
            #endregion

            #region Question 15
            foreach (string book in books)
            {
                Console.WriteLine(book);
            }
            #endregion


            #region Question 16
            foreach (string book in books)
            {
                if (book == "Refactoring") break;
                Console.WriteLine(book);
            }
            #endregion


            #region Question 17
            foreach (string book in books)
            {
                if (book == "The Pragmatic Programmer") continue;
                Console.WriteLine(book);
            }
            #endregion


            #region Question 18
            PrintFirstBook(books);
            #endregion


            #region Question 18
            static void PrintFirstBook(string[] books)
            {
                if (books.Length == 0) return;
                Console.WriteLine(books[0]); // first book
            }
            #endregion

        }
    }
}
