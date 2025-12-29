using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectB
{
    public class Worker : Person, IInfo
    {
        public string? Position { get; set; }
        
        double salary = 0;
        public double Salary
        {
            get { return salary; }
            set
            {
                if (value >= 0) salary = value;
                else { throw new NegativeSalaryException(); }
            }
        }

        public static event Action<string>? NotifyGreen;
        public static event Action<string>? NotifyRed;

        public Worker(string name, string surname, string? dateOfBirth = null, double salary = 0) : base(name, surname, dateOfBirth)
        {
            Salary = salary;
        }
        public bool CheckOutBook(Book book)
        {
            if(book != null && !book.IsCheckOut)
            {
                book.CheckOutDate = DateTime.Now;
                book.IsCheckOut = true;

                NotifyGreen?.Invoke("The book was successfully borrowed");
                return true;
            }

            NotifyRed?.Invoke("Unfortunetly, the book is already taken");
            return false;
        }

        public bool CheckInBook(Book book)
        {
            if (book != null && book.IsCheckOut)
            {
                book.CheckOutDate = null;
                book.IsCheckOut = false;

                NotifyGreen?.Invoke("The book was successfully returned");
                return true;
            }

            NotifyRed?.Invoke("The book has already been returned");
            return false;
        }

        public bool AddBook(Book book, Library library)
        {
            if (book != null)
            {
                library.Books.Add(book);

                NotifyGreen?.Invoke("The book was successfully added");
                return true;
            }
            return false;
        }

        public bool RemoveBook(Book book, Library library)
        {
            if (book != null && library.Books.Contains(book))
            {
                library.Books.Remove(book);

                return true;
            }
            return false;
        }

        public bool AddAuthor(Author author, Library library)
        {
            if (author != null)
            {
                library.Authors.Add(author);
                return true;
            }
            return false;
        }

        public bool RemoveAurhor(Author author, Library library)
        {
            if (author != null && library.Authors.Contains(author))
            {
                library.Authors.Remove(author);
                return true;
            }
            return false;
        }


        public override string MakeInfoCard()
        {
            string txt = base.MakeInfoCard();

            txt += $"Position: {Position}\n" +
                $"Salary: {Salary}$\n";

            return txt;
        }

        public override string GetRole()
        {
            return "Worker";
        }

        public override string Info()
        {
            return "Worker " + Name + " " + Surname;
        }
    }
}
