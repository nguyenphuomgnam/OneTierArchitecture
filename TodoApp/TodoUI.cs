using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoApp
{
    public class TodoUI
    {
        private readonly TodoService _service = new();
        public void ShowTodos()
        { 
            var todos = _service.GetAll();
            Console.WriteLine("===DANH SACH CONG VIEC===");
            foreach (var todo in todos)
            {
                Console.WriteLine(todo.ToString());
            }
            if (todos.Count <= 0)
            {
                Console.WriteLine("KHONG CO CONG VIEC NAO");
            }
        }
        public void ShowMenu()
        {
            Console.WriteLine("\nChuc nang: ");
            Console.WriteLine("1. Them moi cong viec");
            Console.WriteLine("2. Danh dau da hoan thanh");
            Console.WriteLine("3. Sua cong viec");
            Console.WriteLine("4. Xoa cong viec");
            Console.WriteLine("5. Thoat");
        }
         
        private void AddTodo()
        {
            Console.WriteLine("Nhap noi dung cong viec: ");
            var input = Console.ReadLine();
            _service.AddTodo(input);
        }
        private void DeleteTodo()
        {
            Console.Write("Nhap Id cong viec muon xoa");
            int id = int.Parse(Console.ReadLine());
            _service.DeleteTodo(id);
        }
        private void ToggleTodo()
        {
            Console.Write("Nhap Id cong viec danh dau");
            int id = int.Parse(Console.ReadLine());
            _service.ToggleTodo(id);
        }
        private void UpdateTodo()
        {
            Console.Write("Nhap Id cong viec danh dau");
            int id = int.Parse(Console.ReadLine());
            Console.WriteLine("Nhap noi dung cong viec: ");
            string content = Console.ReadLine();
            _service.UpdateTodo(id, content);
        }
        public void Run()
        {
            while (true)
            {
                Console.Clear();
                ShowTodos();
                ShowMenu();
                Console.Write("Chon chuc nang: ");
                var input = Console.ReadLine();
                switch (input)
                {
                    case "1":
                        AddTodo();
                        break;
                    case "2":
                        ToggleTodo();
                        break;
                    case "3":
                        UpdateTodo();
                        break;
                    case "4":
                        DeleteTodo();
                        break;
                    case "5":
                        return;
                    default:
                        Console.WriteLine("Chuc nang khong hop le");
                        break;
                }
                Console.WriteLine(" \nNhan Enter de tiep tuc...");
                Console.ReadLine();
            }
        }
    }
}
