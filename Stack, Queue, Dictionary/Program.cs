using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Stack__Queue__Dictionary
{
    

    class Program
    {
        static void Main(string[] args)
        {
            
            Stack<Document> documentStack = new Stack<Document>();

            Document d1 = new Document("Документ 1", "Текст документу 1");
            Document d2 = new Document("Документ 2", "Текст документу 2");
            Document d3 = new Document("Документ 3", "Текст документу 3");

            documentStack.Push(d1);
            documentStack.Push(d2);
            documentStack.Push(d3);

            Console.WriteLine("\n Стек документів ");
            ShowTopDocument(documentStack);

            Console.WriteLine("Видаляємо верхній документ...");
            documentStack.Pop();

            ShowTopDocument(documentStack);



            Queue<Order> orderQueue = new Queue<Order>();

            Order o1 = new Order(1, "Піцца");
            Order o2 = new Order(2, "Суші");
            Order o3 = new Order(3, "Бургер");

            orderQueue.Enqueue(o1);
            orderQueue.Enqueue(o2);
            orderQueue.Enqueue(o3);

            Console.WriteLine("\nЧерга замовлень");
            ShowFirstOrder(orderQueue);

            Console.WriteLine("Готуємо перше замовлення...");
            orderQueue.Dequeue();

            ShowFirstOrder(orderQueue);



            

            Dictionary<int, Book> bookStore = new Dictionary<int, Book>();

            Book b1 = new Book(101, "Майстер і Маргарита", "М. Булгаков");
            Book b2 = new Book(102, "1984", "Дж. Орвелл");
            Book b3 = new Book(103, "Тіні забутих предків", "М. Коцюбинський");

            bookStore.Add(b1.Id, b1);
            bookStore.Add(b2.Id, b2);
            bookStore.Add(b3.Id, b3);

            Console.WriteLine("\n Каталог книг ");
            ShowBook(bookStore, 102);

            Console.WriteLine("Видаляємо книгу з ID 101...");
            bookStore.Remove(101);

            ShowBook(bookStore, 101);
        }


       
        static void ShowTopDocument(Stack<Document> stack)
        {
            if (stack.Count > 0)
            {
                Console.WriteLine("Верхній документ:");
                Console.WriteLine(stack.Peek());
            }
            else
            {
                Console.WriteLine("Стек порожній!");
            }
        }


        
        static void ShowFirstOrder(Queue<Order> queue)
        {
            if (queue.Count > 0)
            {
                Console.WriteLine("Найстаріше замовлення:");
                Console.WriteLine(queue.Peek());
            }
            else
            {
                Console.WriteLine("Черга порожня!");
            }
        }


        
        static void ShowBook(Dictionary<int, Book> dict, int id)
        {
            if (dict.ContainsKey(id))
            {
                Console.WriteLine("Інформація про книгу:");
                Console.WriteLine(dict[id]);
            }
            else
            {
                Console.WriteLine($"Книга з ID {id} не знайдена!");
            }
        }
    }


   
    class Document
    {
        public string Title { get; set; }
        public string Content { get; set; }

        public Document(string title, string content)
        {
            Title = title;
            Content = content;
        }

        public override string ToString()
        {
            return $"Назва: {Title}, Текст: {Content}";
        }
    }

    class Order
    {
        public int OrderId { get; set; }
        public string Dish { get; set; }

        public Order(int id, string dish)
        {
            OrderId = id;
            Dish = dish;
        }

        public override string ToString()
        {
            return $"Замовлення #{OrderId}: {Dish}";
        }
    }

    class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(int id, string title, string author)
        {
            Id = id;
            Title = title;
            Author = author;
        }

        public override string ToString()
        {
            return $"ID: {Id}, Назва: {Title}, Автор: {Author}";
        }
    }


}
