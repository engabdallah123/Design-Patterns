using CommandAndMementoPattern.Core.Memento;
using CommandPattern.Core;
using CommandPattern.Core.Commands;
using System.Xml.Linq;

namespace CommandPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Product Labtop = new Product(1, "Labtop", 10000, 30);
            Product Keyboard = new Product(2, "Keyboard",500, 50);
            Product mouse = new Product(3, "Mouse", 100, 70);
            

            while (true) 
            {
                var order = new Order();
                var invoker = new CommandInvoker();
                var careTaker = new CareTaker();
                while (true) 
                {
                    Console.WriteLine("Select Product | Actions:");
                    Console.WriteLine("\t1. Labtop (10000$)");
                    Console.WriteLine("\t2. Keyboard (500$)");
                    Console.WriteLine("\t3. Mouse (100$)");
                    Console.WriteLine("\t4. Save Macro");
                    Console.WriteLine("\t5. Replay Macro");
                    Console.WriteLine("\t6. Undo");
                    Console.WriteLine("\t7. Redo");
                    Console.WriteLine("\t8. Save Memento");
                    Console.WriteLine("\t9. Restore Memento");
                    Console.WriteLine("\t0. Excute Your Selection");

                    var input = int.Parse(Console.ReadLine());                    
                    if (input == 1)
                    {
                        AddProductOne(Labtop, order, invoker);
                    }
                    else if (input == 2)
                    {
                        AddProductTwo(Keyboard, order, invoker);
                    }
                    else if (input == 3)
                    {
                       AddProductThree(mouse, order, invoker);
                    }
                    else if (input == 4)
                    {
                        SavingMacro(invoker);
                    }
                    else if (input == 5)
                    {
                        ReplayMacro();
                    }
                    else if (input == 6)
                    {
                        Undoing(invoker, order);
                    }
                    else if (input == 7)
                    {
                        Redoing(invoker, order);
                    }
                    else if (input == 8)
                    {
                        SavingMemento(careTaker, order);
                    }
                    else if (input == 9)
                    {
                        RestoringMemento(careTaker, order);
                    }
                    else if (input == 0)
                    {
                        ProcessingExcution(invoker, order);
                    }
                    else
                    {
                        Console.WriteLine("Invalid selection. Please try again.");
                    }
                }
            }
        }

        private static void AddProductOne(Product product, Order order, CommandInvoker invoker)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("#Product Added#");
            Console.ForegroundColor = ConsoleColor.White;
            invoker.AddCommand(new AddProductCommand(order, product, 1));
            invoker.AddCommand(new AddStockCommand(product, -1));
        }
        private static void AddProductTwo(Product product, Order order, CommandInvoker invoker)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("#Product Added#");
            Console.ForegroundColor = ConsoleColor.White;
            invoker.AddCommand(new AddProductCommand(order, product, 1));
            invoker.AddCommand(new AddStockCommand(product, -1));
        }
        private static void AddProductThree(Product product, Order order, CommandInvoker invoker)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("#Product Added#");
            Console.ForegroundColor = ConsoleColor.White;
            invoker.AddCommand(new AddProductCommand(order, product, 1));
            invoker.AddCommand(new AddStockCommand(product, -1));
        }
        private static void SavingMacro(CommandInvoker invoker)
        {
            MacroStorage.Instance.CreateMacro(invoker.GetCommands());
            invoker.ClearCommands();
        }

        private static void RestoringMemento(CareTaker careTaker, Order order)
        {
            Console.Write("Enter Memento Index: ");
            var index = int.Parse(Console.ReadLine());
            var memento = careTaker.GetMemento(index);
            if (memento != null)
            {
                order.RestoreStatFromMemento(memento);
                PrintLineOrder(order);

            }
            else
            {
                Console.WriteLine("Invalid memento index.");
            }
        }

        private static void SavingMemento(CareTaker careTaker, Order order)
        {
            var memento = order.SaveStateToMemento();
            var index = careTaker.AddMemento(memento);
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"Memento saved with index: #{index}");
            PrintLineOrder(order);
        }
        private static void ProcessingExcution(CommandInvoker invoker, Order order)
        {
            invoker.ExecuteCommands(); // execute all commands                      
            PrintLineOrder(order);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\tThank you for your order!");
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine();
        }

        private static void Redoing(CommandInvoker invoker, Order order)
        {
            invoker.Redo();
            invoker.Redo();
            var totalPrice = order.Lines.Sum(line => line.Quantity * line.UnitPrice);
            var totalQuantity = order.Lines.Sum(line => line.Quantity);
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine($"Order #{order.Id} Created: Quantity = {totalQuantity} , Total Price = {totalPrice}");
            Console.ForegroundColor = ConsoleColor.White;
        }

        private static void Undoing(CommandInvoker invoker, Order order)
        {
            invoker.Undo();
            invoker.Undo();
            var totalPrice = order.Lines.Sum(line => line.Quantity * line.UnitPrice);
            var totalQuantity = order.Lines.Sum(line => line.Quantity);
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine($"Order #{order.Id} Created: Quantity = {totalQuantity} , Total Price = {totalPrice}");
            Console.ForegroundColor = ConsoleColor.White;
        }

        private static void ReplayMacro()
        {
            Console.WriteLine("Enter Id Of Macro: ");
            Console.WriteLine("ALL MACROS:");
            foreach(var  macro in MacroStorage.Instance.GetMacros())
            {
                Console.WriteLine($"\t{macro.Id} [ Command Counts: {macro.Commands?.Count() ?? 0} , Created At: {macro.CreatedAt:yy-MM-dd HH:mm:ss} ]");
            }
            Console.WriteLine();
      
            var input = int.Parse(Console.ReadLine());
            var macroToReplay = MacroStorage.Instance.GetMacroById(input);
            
            
            var order = new Order();
            var invoker = new CommandInvoker();

            foreach(var command in macroToReplay.Commands)
            {
               if(command is AddProductCommand addProductCommand)
                    addProductCommand.Order = order; // set the order for each command in macro
                invoker.AddCommand(command);
            }
            invoker.ExecuteCommands(); // execute all commands in macro

        }
        private static void PrintLineOrder(Order order)
        {
            var totalPrice = order.Lines.Sum(line => line.Quantity * line.UnitPrice);
            var totalQuantity = order.Lines.Sum(line => line.Quantity);
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Order #{order.Id} Created: Quantity = {totalQuantity} , Total Price = {totalPrice}");
            Console.ForegroundColor = ConsoleColor.White;
        }
    }
}
