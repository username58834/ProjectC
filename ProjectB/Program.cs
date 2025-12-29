using System.Text;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Text.Json.Serialization;

namespace ProjectB
{
    internal class Program
    {
        static Library library = new Library("Library");
        
        delegate string deleg<T>(T obj);

        static bool MoveArrow(ref int arrow, int min, int max)
        {
            ConsoleKeyInfo key = Console.ReadKey(true);

            if (key.Key == ConsoleKey.Enter) return true;
            else if (key.Key == ConsoleKey.UpArrow) arrow--;
            else if (key.Key == ConsoleKey.DownArrow) arrow++;

            if (arrow < min) arrow = max;
            if (arrow > max) arrow = min;

            return false;
        }

        static void PrintColorMessage(string text, ConsoleColor color = ConsoleColor.Gray, bool writeLine = true, bool wait = false)
        {
            Console.ForegroundColor = color;
            
            if (writeLine) Console.WriteLine(text);
            else Console.Write(text);

            Console.ResetColor();

            if (wait) Console.ReadKey();
        }

        static int EnterIntBetween(int minValue, int maxValue)
        {
            int result = minValue - 1;
            do
            {
                PrintColorMessage($"\nEnter a number between {minValue} and {maxValue}:");
                if (!int.TryParse(Console.ReadLine(), out result))
                {
                    PrintColorMessage("Please, enter an integer number", ConsoleColor.DarkRed);
                }
            } while (result > maxValue || result < minValue);
            return result;
        }

        static void DrawMenu(int arrow, string[] menu, bool[]? selected = null, string? addbefore = null)
        {
            Console.Clear();

            if(addbefore != null) Console.WriteLine(addbefore);

            for (int i = 0; i < menu.Length; i++)
            {
                if (i == arrow)
                {
                    PrintColorMessage($"->{menu[i]}", ConsoleColor.DarkCyan);
                }
                else if(selected != null && i < selected.Length && selected[i])
                {
                    PrintColorMessage($" +{menu[i]}", ConsoleColor.DarkGray);
                }
                else
                {
                    PrintColorMessage($"  {menu[i]}");
                }
            }
        }

        static void RunMenu(string[] menu, Action[] actions, string? text = null)
        {
            int arrow = 0;
            do
            {
                DrawMenu(arrow, menu, addbefore: text);
            } while (!MoveArrow(ref arrow, 0, menu.Length - 1));

            actions[arrow].Invoke();
        }

        static bool[] ChooseMenu(string[] menu, int minitems, int maxitems, bool addBack = false, string? addbefore = null)
        {
            int arrow = 0;
            bool clicked = false;
            bool[] selected = new bool[menu.Length];
            Array.Fill(selected, false);

            bool chooseOne = (minitems == maxitems && maxitems == 1);

            if (!chooseOne)
            {
                Array.Resize(ref menu, menu.Length + 1);
                menu[menu.Length - 1] = "Done!";
            }
            if(addBack)
            {
                Array.Resize(ref menu, menu.Length + 1);
                menu[menu.Length - 1] = "Back";
            }

            do
            {
                DrawMenu(arrow, menu, selected, addbefore);
                clicked = MoveArrow(ref arrow, 0, menu.Length - 1);
                if (clicked && arrow < selected.Length)
                {
                    selected[arrow] ^= true;
                }
            } while (!clicked || (arrow != menu.Length - 1 && !chooseOne));

            return selected;
        }

        static Book AddBookMenu()
        {
            Console.Clear();

            string[] menu =
            {
                "-Adding A New Book-\n",
                "Book`s Title: ",
                "Genre:",
                "\nAuthor: "
            };

            for (int i = 0; i <= 1; i++) PrintColorMessage(menu[i], writeLine: false);
            
            string title = Console.ReadLine();
            menu[1] += title + "\n";
            
            PrintColorMessage(menu[2], writeLine: false);

            string[] allGenres = Enum.GetNames(typeof(Genres));
            bool[] selectedGenres = ChooseMenu(allGenres, 1, allGenres.Length, false, string.Join("", menu.SkipLast(1)));

            Genres[] genres = allGenres
                .Where((x, index) => selectedGenres[index])
                .Select(x => (Genres)Enum.Parse(typeof(Genres), x))
                .ToArray();

            menu[2] += "\n  " + string.Join("\n  ", allGenres
                .Where((x, index) => selectedGenres[index])
                .Select(x => (Genres)Enum.Parse(typeof(Genres), x))
                .ToArray()
                );

            string[] allAuthors = library.Authors
                .Select(x => x.Name + " " + x.Surname + $" (ID: {x.ID})")
                .ToArray();

            bool[] selectedAuthors = ChooseMenu(allAuthors, 1, 1, true, string.Join("", menu));

            for(int i=0;i<selectedAuthors.Length; i++)
            {
                PrintColorMessage($"i={i}, {allAuthors[i]}, selected = {selectedAuthors[i]}");
            }

            int authorIndex = allAuthors
                .Select((x, i) => i)
                .FirstOrDefault(i => selectedAuthors[i], -1);


            int authorID = -1;
            
            if (authorIndex != -1)
                 authorID = library.Authors
                    .Select((x, index) => x.ID)
                    .Skip(authorIndex)
                    .FirstOrDefault();


            Author? author = library.Authors
                .FirstOrDefault(x => x.ID == authorID, null);

            menu[3] += author == null ? "Unknown" : author.Name + " " + author.Surname;

            Console.Clear();
            for (int i = 0; i <= 3; i++) Console.Write(menu[i]);

            Book book = new Book(title, genres, author);

            PrintColorMessage("Press any key to return back", wait: true);

            return book;
        }


        static T? Select<T>(List<T> list, deleg<T> d) where T : class
        {
            string[] objects = list
                .Select(x => d(x))
                .ToArray();

            bool[] selected = ChooseMenu(objects, 1, 1, true);

            int objectIndex = Array.FindIndex(selected, x => x);

            if (objectIndex == -1) return null;

            return list[objectIndex];
        }

        static void ChooseBookMenu()
        {
            Book? book = Select(library.Books, x => x.Title);

            if (book == null) return;

            Console.Clear();
            PrintColorMessage(book.Info());

            PrintColorMessage("\n\nPress any key to return back", wait: true);
        }       

        static void BooksMenu()
        {
            RunMenu(
                new string[] {
                    "Choose Book",
                    "Back"
                },
                new Action[]
                {
                    ChooseBookMenu,
                    () => { }
                }
            );
        }

        static void ChooseAuthorMenu()
        {
            Author? author = Select(library.Authors, x => x.Name + " " + x.Surname + $" (ID: {x.ID})");

            if (author == null) return;

            Console.Clear();
            PrintColorMessage(author.MakeInfoCard());

            PrintColorMessage("\n\nPress any key to return back", wait: true);
        }

        static void AuthorsMenu()
        {
            RunMenu(
                new string[] {
                    "Choose Author",
                    "Back"
                },
                new Action[]
                {
                    () => ChooseAuthorMenu(),
                    () => { }
                }
            );
        }

        static void WorkerMenu(Worker worker)
        {
            RunMenu(
                new string[] {
                    "Add Book",
                    "Remove Book",
                    "Back"
                },
                new Action[]
                {
                    () => worker.AddBook(AddBookMenu(), library),
                    () =>
                    {
                        Book? book = Select(library.Books, x => x.Title);
                        if(book != null) worker.RemoveBook(book, library);
                    },
                    () => { }
                }
            );
        }

        static void MemberMenu(Member member)
        {
            Worker? worker;
            Book? book;

            RunMenu(
                new string[] {
                    "Borrow Book",
                    "Return Book",
                    "Leave Review",
                    "Back"
                },
                new Action[]
                {
                    () =>
                    {
                        worker = Select(library.Workers, x => x.Name + " " + x.Surname);
                        book = Select(library.Books, x => x.Title);
                        if (worker != null && book != null)
                        {
                            if(member.BorrowBook(book, worker))
                            {
                                PrintColorMessage("\n\nPress any key to return back", wait: true);
                            }
                            else
                            {
                                PrintColorMessage("\n\nPress any key to return back", wait: true);
                            }
                        }
                    },
                    () =>
                    {
                        worker = Select(library.Workers, x => x.Name + " " + x.Surname);
                        book = Select(library.Books, x => x.Title);
                        if (worker != null && book != null)
                        {
                            if (member.ReturnBook(book, worker))
                            {
                                PrintColorMessage("\n\nPress any key to return back", wait: true);
                            }
                            else
                            {
                                PrintColorMessage("\n\nPress any key to return back", wait: true);
                            }
                        }
                    },
                    () =>
                    {
                        book = Select(library.Books, x => x.Title);
                        if(book != null)
                        {
                            int rating = EnterIntBetween(1, 5);
                            member.LeaveReview(book, rating);

                            PrintColorMessage("\n\nThe review was successfully added", ConsoleColor.DarkGreen);
                            PrintColorMessage("\n\nPress any key to return back", wait: true);
                        }
                    },
                    () => { }
                }
            );
        }

        static void MainMenu()
        {
            bool exit = false;

            while (!exit)
            {
                RunMenu(
                    new string[] {
                        "Books",
                        "Members",
                        "Authors",
                        "Workers",
                        "Exit"
                    },
                    new Action[]
                    {
                        () => BooksMenu(),
                        () =>
                        {
                            Member? member = Select(library.Members, x => x.Name + " " + x.Surname);
                            if (member != null) MemberMenu(member);
                        },
                        () => AuthorsMenu(),
                        () =>
                        {
                            Worker? worker = Select(library.Workers, x => x.Name + " " + x.Surname);
                            if (worker != null) WorkerMenu(worker);
                        },
                        () => exit = true
                    }
                );
            }
        }


        static void Initialize()
        {
            library.Books.Add(new Book("Harry Potter", new Genres[] { Genres.Adventure, Genres.Fantasy }));
            library.Books.Add(new Book("Tresure Island", new Genres[] { Genres.Adventure }));
            library.Books.Add(new Book("Sherlock Holmes", new Genres[] { Genres.Adventure, Genres.Detective }));

            library.Authors.Add(new Author("Diana", "Smith", "12.12.1990", "England"));
            library.Authors.Add(new Author("James", "Smith", "10.06.1886", "Canada"));

            library.Workers.Add(new Worker("John", "Smith"));
            library.Workers.Add(new Worker("Carl", "Smith"));

            library.Members.Add(new Member("Kate", "Smith"));
            library.Members.Add(new Member("Charles", "Smith"));
        }
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Initialize();

            Worker.NotifyGreen += msg => PrintColorMessage("\n\n" + msg, ConsoleColor.DarkGreen);
            Worker.NotifyRed += msg => PrintColorMessage("\n\n" + msg, ConsoleColor.DarkRed);

            try
            {
                MainMenu();
            }
            catch (Exception ex)
            {
                PrintColorMessage(ex.Message, ConsoleColor.DarkRed);
            }
        }
    }
}