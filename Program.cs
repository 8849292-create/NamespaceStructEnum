using System;
using LibraryBiblio.Library.Books;
using LibraryBiblio.Library.Members;
using LibraryBiblio.Library.Operations;
using MorseCodeAz;      
using MorseTranslate;
using System.Reflection.Emit;
using System.ComponentModel.Design;
using TodoList;
using System.Security.Cryptography.X509Certificates;
using TicTacGame;

//===========================
//      ЗАВДАННЯ 1-2
//===========================
namespace TicTacGame
{
    public class TicGame
    {
        public char[,] board = new char[3, 3];
        public char currentPlayer = 'X';
        private int movesCount = 0;

        public TicGame()
        {
            for(int i = 0;i < 3;i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    board[i, j] = ' ';
                }
            }
        }
        public void DisplayGame()
        {
            Console.WriteLine("1   2   3 ");
            for (int i = 0; i < 3; i++)
            {
                Console.Write((i + 1) + " ");
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(board[i, j]);
                    if(j < 2) Console.Write(" | ");                                         
                }
                Console.WriteLine();
                if (i < 2) Console.WriteLine("----+---+---");
            }
            Console.WriteLine();
        }
        public bool Makemove(int row, int col) 
        {
            if (row<0||row>2||col<0||col>2)
            {
                return false;
            }
                
            if(board[row,col] == ' ')
            {
                board[row, col] = currentPlayer;
                currentPlayer = (currentPlayer == 'X') ? 'O' : 'X';
                movesCount++;
                return true;
            }
            return false;
        }
        public void Pkmove()
        {
            Random rnd = new Random();
            bool moveMade = false;

            while (!moveMade)
            {
                int row = rnd.Next(3);
                int col = rnd.Next(3);

                if (board[row, col] == ' ')
                {
                    board[row, col] = currentPlayer;
                    currentPlayer = (currentPlayer == 'X') ? 'O':'X';
                    moveMade = true;
                    movesCount++;
                }
            }
        }
        public void Play()
        {                    

            while(true)
            {
                Console.WriteLine("\n\tИгра в крестики-нолики\n");
                //Console.Clear();
                Console.WriteLine($"Ходы: {movesCount}/9");
                Console.WriteLine($"Ход: {(currentPlayer == 'X' ? "Игрок X" : "Игрок 0")}");
                DisplayGame();
                if (currentPlayer == 'X')
                {
                    Console.WriteLine("Вводим: 1 2 (строка и столбец, через пробел)");
                    string rawinput = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(rawinput)) continue;
                    string[] input = rawinput.Split(new [] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    if(input.Length < 2 ||                    
                        !int.TryParse(input[0], out int userrow) ||
                        !int.TryParse(input[1], out int usercol))
                    {
                        Console.Clear();
                        Console.WriteLine("ERROR");
                        continue;
                    }
                    int row = userrow - 1;
                    int col = usercol - 1;                    

                    if (Makemove(row, col))
                    {
                        Console.Clear();
                    }
                    else
                    {
                        Console.Clear();
                        Console.WriteLine("клетка занята");
                        continue;
                    }
                }
                else
                {
                    Console.WriteLine("Move PK");
                    Pkmove();
                    Console.Clear();
                }
                if(ChekWin('X'))
                {
                    DisplayGame();
                    Console.WriteLine("VICTORIA  (X)");
                    break;
                }
                else if(ChekWin('O'))
                {
                    DisplayGame();
                    Console.WriteLine("PK VICTORIA  (O)");
                    break;
                }
                if (movesCount >= 9)
                {
                    DisplayGame();
                    Console.WriteLine("НИЧЬЯ");
                    break;
                }
            }
        }
        public bool ChekWin(char player)
        {
            //rows
           for(int i = 0; i< 3; i++)
            {
                if (board[i,0] == player && board[i,1] == player && board[i,2] == player )
                {  
                    return true;
                }
            }
           //cols
            for (int j = 0; j < 3; j++)
            {
                if (board[0, j] == player && board[1, j] == player && board[2, j] == player)
                {
                    return true;
                }
            }
            //diagonal
            if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player)
            {
                return true;
            }
            if (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player)
            {
                return true;
            }
            return false;
        }
    }
}
//===========================
//      ЗАВДАННЯ 3-4
//===========================
namespace MorseCodeAz
{ 
    public struct MorseSymbol
    {
        public char Character { get; set; }
        public string Morsecode { get; set; }
        public MorseSymbol(char character, string morsecode)
        {
            Character = character;
            Morsecode = morsecode;
        }   
    }
    public enum MorseType 
    {
        Space,
        Dot,   //(.)
        Dash  // (-)            
    }    
}
namespace MorseTranslate
{
    public class MorseTranslator
    {
        private static readonly MorseSymbol[] alphabet = new MorseSymbol[]
        {
            new MorseSymbol('A', ".-"),   new MorseSymbol('B', "-..."),
            new MorseSymbol('C', "-.-."), new MorseSymbol('D', "-.."),
            new MorseSymbol('E', "."),    new MorseSymbol('F', "..-."),
            new MorseSymbol('G', "--."),  new MorseSymbol('H', "...."),
            new MorseSymbol('I', ".."),   new MorseSymbol('J', ".---"),
            new MorseSymbol('K', "-.-"),  new MorseSymbol('L', ".-.."),
            new MorseSymbol('M', "--"),   new MorseSymbol('N', "-."),
            new MorseSymbol('O', "---"),  new MorseSymbol('P', ".--."),
            new MorseSymbol('Q', "--.-"), new MorseSymbol('R', ".-."),
            new MorseSymbol('S', "..."),  new MorseSymbol('T', "-"),
            new MorseSymbol('U', "..-"),  new MorseSymbol('V', "...-"),
            new MorseSymbol('W', ".--"),  new MorseSymbol('X', "-..-"),
            new MorseSymbol('Y', "-.--"), new MorseSymbol('Z', "--.."),
            new MorseSymbol('1', ".----"),new MorseSymbol('2', "..---"),
            new MorseSymbol('3', "...--"),new MorseSymbol('4', "....-"),
            new MorseSymbol('5', "....."),new MorseSymbol('6', "-...."),
            new MorseSymbol('7', "--..."),new MorseSymbol('8', "---.."),
            new MorseSymbol('9', "----."),new MorseSymbol('0', "-----")
        };
        public static MorseSymbol? FindSymbol(char ch)
        {
            char charupper = char.ToUpper(ch);
            foreach(var it in alphabet)
            {
                if (it.Character == charupper)
                {
                    return it;
                }                
            }
            return null;
        }
        // oбратный перевод
        public static MorseSymbol? FindText(string morse)
        {
            foreach (var it in alphabet)
            {
                if (it.Morsecode == morse)
                {
                    return it;
                }
            }
            return null;
        }
    }
}
//===========================
//      ЗАВДАННЯ 5
//===========================
namespace LibraryBiblio
{
    namespace Library.Books
    {
        public class Book
        {
            public string Title { get; set; }
            public string Author { get; set; }
            public string Ganre { get; set; }
            public bool IsBorrowed { get; set; }
            public Book(string title, string author, string ganre) 
            {
                Title = title;
                Author = author;
                Ganre = ganre;
                IsBorrowed = false;
            }
        }
    }
    namespace Library.Members
    {
        public class Member
        {
            public string Name { get; set; }
            public string NumberName { get; set; }
            public Member(string name, string numberName)
            {
                Name = name;
                NumberName = numberName;
            }
        }
    }
    namespace Library.Operations
    {
        public class Operation
        {
            public void BorrowBook(Member mb, Book bk)
            {
                if (bk.IsBorrowed)
                {
                    Console.WriteLine($"Книга \"{bk.Title}\" занята ");
                    return;
                }
                bk.IsBorrowed = true;
                Console.WriteLine($"Книга \"{bk.Title}\" находится у {mb.Name} за номером {mb.NumberName}");
            }
            public void ReturnBook(Member mb, Book bk)
            {
                if (!bk.IsBorrowed)
                {
                    Console.WriteLine($"Книга \"{bk.Title}\" в библиотеке ");
                    return;
                }
                bk.IsBorrowed = false;
                Console.WriteLine($"{mb.Name} вернул книгу \"{bk.Title}\"");
            }
        }
    }
}
//===========================
//      ЗАВДАННЯ 6
//===========================
namespace TodoList 
{
    public enum TaskStatus
    {
        NotStarted,
        InProgress,
        Completed,
        Deferred
    }

    public class Task
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public TaskStatus Status { get; set; }

        public Task(string title, string description, TaskStatus status = TaskStatus.NotStarted)
        {
            Title = title;
            Description = description;
            Status = status;
        }
        // change status
        public void ChangeStatus(TaskStatus newstatus)
        {
            if (Status != newstatus)
            {
                Status = newstatus;
                Console.WriteLine($"Задача: {Title} имеет новый статус: \"{newstatus}\"");
            }
            else
            {
                Console.WriteLine($"Задача: {Title} имеет статус: \"{Status}\"");
            }
        }        
    }
    //==========
    public class ManagerTask
    {
        private Task[] tasks;
        private int count;


        public ManagerTask(int size = 5)
        {
            tasks = new Task[size];
            count = 0;
        }
        public void AddTask(Task task)
        {
            if (count < tasks.Length)
            {
                tasks[count] = task;
                count++;
                Console.WriteLine($" Задача: \"{task.Title}\" - добавлена");
            }
            else
            {
                Console.WriteLine($"Limit only: {count} task");
            }            
        }
        //---
        public void ShowTask(TaskStatus status)
        {
            Console.WriteLine($"Список задач со статусом: {status}");
            for (int i = 0; i < count;i++)
            {
                if(tasks[i].Status == status)
                {                    
                    Console.WriteLine($" - {(tasks[i].Title)}: {(tasks[i].Description)}");
                }
            }
            Console.WriteLine();
        }
    }
}
//===========================
namespace NamespaceStructEnum
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //====== task 1-2 =====
            TicGame game = new TicGame();            
            game.Play();
            Console.WriteLine("\n------------------");

            //====== task 3-4 =====
            Console.WriteLine("=== АЗБУКА МОРЗЕ === ");
            Console.WriteLine("1 - перевод текста  в Морзе");
            Console.WriteLine("2 - перевод Морзе в текст");
            string choice = Console.ReadLine() ?? "";

            if (choice == "1") { 

            Console.WriteLine("Введите текст");
            string inputtext = Console.ReadLine()?.ToUpper()?? "";
            Console.WriteLine("\n Азбука Морзе");

                foreach (char ch in inputtext)
                {
                    if (ch == ' ')
                    {
                        Console.Write("|");
                        continue;
                    }
                    MorseSymbol? symbol = MorseTranslator.FindSymbol(ch);
                    if (symbol.HasValue)
                    {
                        Console.Write(symbol.Value.Morsecode + " ");
                    }                    
                }
                Console.WriteLine();
            }
            else if(choice == "2")
            {
                Console.WriteLine("\nВводим текст Морзе: слова разделяем через \"|\" , буквы через пробел");
                string inputmorse = Console.ReadLine() ?? "";
                Console.WriteLine("\nРезультат:");

                string[] words = inputmorse.Split(new char[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

                foreach (string word in words)
                {
                    string[] letters = word.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string letter in letters)
                    {
                        MorseSymbol? symbol = MorseTranslator.FindText(letter);
                        if (symbol.HasValue)
                        {
                            Console.Write(symbol.Value.Character);
                        }
                    }
                    Console.Write(" "); // пробел между словами
                }
                Console.WriteLine();
            }
            else
            {
                Console.WriteLine("Неверный выбор");
            }
            Console.WriteLine("------------------");
            
            //====== task 5 =====
            Book bk1 = new Book("Notre Dame de paris", "В.Гюго", "Paris");
            Book bk2 = new Book("Competencies Tool", "C. Covey", "Press");
            Member mb1 = new Member("Ivanov", "C- 235");
            Member mb2 = new Member("Sidorov", "L-369");

            Console.WriteLine("\n=== Работа приложения ===");
            Operation oper = new Operation();
            
            oper.BorrowBook(mb1, bk1);
            oper.BorrowBook(mb2,bk1);

            oper.ReturnBook(mb1, bk1);
            oper.BorrowBook(mb2, bk1);
            Console.WriteLine("------------------");

            //====== task 6 =====
            ManagerTask manager = new ManagerTask(5);
            Console.WriteLine("==== Список задач со статусом ====");
            TodoList.Task task1 = new TodoList.Task("Купить продукты", "Список: молоко, хлеб, мясо", TodoList.TaskStatus.NotStarted);
            TodoList.Task task2 = new TodoList.Task("Помыть машину", "Предварительно: заехать на заправку", TodoList.TaskStatus.Deferred);
            TodoList.Task task3 = new TodoList.Task("Написать статью", "Схема: подобрать книги, отсортировать материал", TodoList.TaskStatus.InProgress);
            manager.AddTask(task1);
            manager.AddTask(task2);
            manager.AddTask(task3);

            manager.ShowTask(TodoList.TaskStatus.NotStarted);
            manager.ShowTask(TodoList.TaskStatus.Deferred);
            manager.ShowTask(TodoList.TaskStatus.InProgress);

            task1.ChangeStatus(TodoList.TaskStatus.Completed);
            task2.ChangeStatus(TodoList.TaskStatus.InProgress);
            task3.ChangeStatus(TodoList.TaskStatus.Deferred);

            manager.ShowTask(TodoList.TaskStatus.NotStarted);
            manager.ShowTask(TodoList.TaskStatus.InProgress);
            manager.ShowTask(TodoList.TaskStatus.Completed);
            manager.ShowTask(TodoList.TaskStatus.Deferred);
        }
    }
}
