namespace advC_3
{
    internal class Program
    {
        public class book
        {
            public string ISBN { get; set; }

            public string TITLE { get; set; }

            public string[] Authors { get; set; }
            public decimal PRICE { get; set; }

            public DateTime Publicationdate { get; set; }

            public book(string _ISNB, string _TITLE, string[] _Authors, decimal _PRICE, DateTime _Publicationdate)
            {
                ISBN = _ISNB;
                TITLE = _TITLE;
                PRICE = _PRICE;
                Publicationdate = _Publicationdate;
                Authors = _Authors;
            }

            public override string ToString()
            {
                return base.ToString();
            }


        }
        public class bookfunction
        {
            public static string GeTTitle(book b) => b.TITLE;

            public static string GeTAuthor(book b) => $"{b.Authors}";

            public static string GeTPrice(book b) => $"{b.PRICE}";
        }

        static void Main(string[] args)
        {
            book myBook = new book(
                " 998243",
                " the life",
                new string[] { "Adham", "Ahmed" },
                250.75m,
                new DateTime(2024, 5, 15)
            );

            Console.WriteLine("Book Info");
            Console.WriteLine(myBook);

            Func<book, string> titleFunc = bookfunction.GeTTitle;
            Func<book, string> authorFunc = bookfunction.GeTAuthor;
            Func<book, string> priceFunc = bookfunction.GeTPrice;


            Console.WriteLine("Title" + titleFunc(myBook));
            Console.WriteLine("Authors" + authorFunc(myBook));
            Console.WriteLine("Price" + priceFunc(myBook));
        }
    }
}
