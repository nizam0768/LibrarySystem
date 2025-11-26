public class Book 
{
    public int Id { get; set; }
    public string Title { get; set; }
    public bool IsBorrowed { get; set; }
    public int BorrowedByUserId { get; set; }
    public DateTime BorrowedDate { get; set; }

    public Book(int id, string title)
    {
        Id = id;
        Title = title;
    }
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; }
    public List<int> BorrowedBookIds { get; set; } = new List<int>();

    public User(int id, string name)
    {
        Id = id;
        Name = name;
    }
}
public interface IFineCalculator
{
    decimal CalculateFine(DateTime borrowedDate, DateTime returnDate);
}

public class DefaultFineCalculator : IFineCalculator
{
    private const int MaxDays = 14;
    private const decimal FinePerDay = 10m;
    public decimal CalculateFine(DateTime borrowedDate, DateTime returnDate)
    {
        int daysLate = (returnDate - borrowedDate).Days - MaxDays;
        return daysLate > 0 ? daysLate * FinePerDay : 0m;
    }
}

public class Library
{
    private List<Book> books = new();
    private List<User> users = new();
    private readonly IFineCalculator fineCalculator;

    public Library(IFineCalculator fineCalculator)
    {
        this.fineCalculator = fineCalculator;
    }

    public void AddBook(Book book) => books.Add(book);
    public void AddUser(User user) => users.Add(user);
    public void BorrowBook(int userId, int bookId)
    {
        var user = users.FirstOrDefault(x => x.Id == userId);
        var book = books.FirstOrDefault(x => x.Id == bookId);

        if (user == null)
        {
            Console.WriteLine("User not found");
        }
        if(book == null)
        {
            Console.WriteLine("Book not found");
        }
        if (book.IsBorrowed)
        {
            Console.WriteLine($"Book'{book.Title}' is already borrowed.");
            return;
        }
        if(user.BorrowedBookIds.Count >=3)
        {
            Console.WriteLine("User has reached the borrow list of 3 books.");
            return;
        }
        book.IsBorrowed = true;
        book.BorrowedByUserId = userId;
        book.BorrowedDate = DateTime.Now;
        user.BorrowedBookIds.Add(book.Id);

        Console.WriteLine($"Book '{book.Title}' borrowed by {user.Name}.");
    }
    public void ReturnBook(int userId, int bookId) 
    {
        var user = users.FirstOrDefault(x => x.Id == userId);
        var book = books.FirstOrDefault(x => x.Id == bookId);
        if (user == null || book == null)
        {
            Console.WriteLine("Invalid user or book");
            return;
        }
        if (!book.IsBorrowed || book.BorrowedByUserId != userId)
        {
            Console.WriteLine("This book is not borrowed by this user");
            return;
        }
        decimal fine = fineCalculator.CalculateFine(book.BorrowedDate, DateTime.Now);
        book.IsBorrowed = false;
        book.BorrowedByUserId = -1;
        user.BorrowedBookIds.Remove(book.Id);
        Console.WriteLine($"Book '{book.Title}' returned by {user.Name}. Fine: {fine}");
    }
    public void ShowOverdueReport()
    {
        Console.WriteLine("-----------Overdue Report------------");
        foreach (var user in users)
        {
            decimal totalFine = 0;
            foreach (var bookId in user.BorrowedBookIds)
            {
                var book = books.First(b => b.Id == bookId);
                decimal fine = fineCalculator.CalculateFine(book.BorrowedDate, DateTime.Now);
                totalFine += fine;
            }
            if(totalFine > 0)
            {
                Console.WriteLine($"{user.Name} has overdue books. Total Fine: {totalFine}");
            }
        }
    }
}
class Program
{
    static void Main(string[] args)
    {
        IFineCalculator fineCalculator = new DefaultFineCalculator();
        Library library = new Library(fineCalculator);

        library.AddUser(new User(1, "Alice"));
        library.AddUser(new User(2, "Bob"));

        library.AddBook(new Book(101, "C# Basic"));
        library.AddBook(new Book(102, "SQL"));
        library.AddBook(new Book(103, "EF Core"));
        library.AddBook(new Book(104, "Design Pattern"));

        library.BorrowBook(1, 101);
        library.BorrowBook(1, 102);
        library.BorrowBook(2, 103);

        var book = library.GetType().GetField("books", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            .GetValue(library) as List<Book>;
        book.First(b=>b.Id == 101).BorrowedDate = DateTime.Now.AddDays(-16);

        library.ShowOverdueReport();

        library.ReturnBook(1, 101);
        library.ReturnBook(1, 102);

        

    }
}