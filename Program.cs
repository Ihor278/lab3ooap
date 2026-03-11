using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace DormitoryPrototype
{
    // Інтерфейс прототипу
    interface IPrototype
    {
        IPrototype Clone();
    }

    // Клас мешканця
    class Resident : IPrototype
    {
        public string Name { get; set; }
        public DateTime BirthDate { get; set; }
        public string Faculty { get; set; }
        public string Group { get; set; }
        public string StudyForm { get; set; }

        public Resident(string name, DateTime birthDate, string faculty, string group, string studyForm)
        {
            Name = name;
            BirthDate = birthDate;
            Faculty = faculty;
            Group = group;
            StudyForm = studyForm;
        }

        public IPrototype Clone()
        {
            return new Resident(Name, BirthDate, Faculty, Group, StudyForm);
        }
    }

    // Клас кімнати
    class Room : IPrototype
    {
        public string RoomType { get; set; }
        public List<Resident> Residents { get; set; } = new List<Resident>();

        public Room(string type)
        {
            RoomType = type;
        }

        public void AddResident(Resident resident)
        {
            Residents.Add(resident);
        }

        public IPrototype Clone()
        {
            Room newRoom = new Room(RoomType);

            foreach (var r in Residents)
            {
                newRoom.Residents.Add((Resident)r.Clone());
            }

            return newRoom;
        }
    }

    class Program
    {
        static List<Room> rooms = new List<Room>();

        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8; 
            Console.InputEncoding = Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n--- Меню гуртожитку ---");
                Console.WriteLine("1. Додати кімнату");
                Console.WriteLine("2. Додати мешканця в кімнату");
                Console.WriteLine("3. Клонувати кімнату (Prototype)");
                Console.WriteLine("4. Створити звіт");
                Console.WriteLine("0. Вихід");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddRoom();
                        break;

                    case "2":
                        AddResident();
                        break;

                    case "3":
                        CloneRoom();
                        break;

                    case "4":
                        CreateReport();
                        break;

                    case "0":
                        return;
                }
            }
        }

        static void AddRoom()
        {
            Console.WriteLine("Тип кімнати (2-місна / 3-місна):");
            string type = Console.ReadLine();

            rooms.Add(new Room(type));

            Console.WriteLine("Кімнату додано.");
        }

        static void AddResident()
        {
            if (rooms.Count == 0)
            {
                Console.WriteLine("Спочатку створіть кімнату.");
                return;
            }

            Console.WriteLine("Номер кімнати (індекс):");
            for (int i = 0; i < rooms.Count; i++)
            {
                Console.WriteLine($"{i} - {rooms[i].RoomType}");
            }

            int index = int.Parse(Console.ReadLine());

            Console.Write("ПІБ: ");
            string name = Console.ReadLine();

            Console.Write("Дата народження (yyyy-mm-dd): ");
            DateTime birth = DateTime.Parse(Console.ReadLine());

            Console.Write("Факультет: ");
            string faculty = Console.ReadLine();

            Console.Write("Група: ");
            string group = Console.ReadLine();

            Console.Write("Форма навчання (Держзамовлення/Контракт): ");
            string form = Console.ReadLine();

            Resident r = new Resident(name, birth, faculty, group, form);

            rooms[index].AddResident(r);

            Console.WriteLine("Мешканця додано.");
        }

        static void CloneRoom()
        {
            if (rooms.Count == 0)
            {
                Console.WriteLine("Немає кімнат для копіювання.");
                return;
            }

            Console.WriteLine("Яку кімнату клонувати?");
            for (int i = 0; i < rooms.Count; i++)
            {
                Console.WriteLine($"{i} - {rooms[i].RoomType}");
            }

            int index = int.Parse(Console.ReadLine());

            Room cloned = (Room)rooms[index].Clone();

            rooms.Add(cloned);

            Console.WriteLine("Кімнату клоновано.");
        }

        static void CreateReport()
        {
            string file = "report.txt";

            using (StreamWriter writer = new StreamWriter(file))
            {
                foreach (var room in rooms)
                {
                    writer.WriteLine("Тип кімнати: " + room.RoomType);
                    writer.WriteLine("Кількість мешканців: " + room.Residents.Count);

                    double rent = room.RoomType.Contains("2") ? 2000 : 800;

                    foreach (var r in room.Residents)
                    {
                        writer.WriteLine("ПІБ: " + r.Name);
                        writer.WriteLine("Дата народження: " + r.BirthDate.ToShortDateString());
                        writer.WriteLine("Факультет: " + r.Faculty);
                        writer.WriteLine("Група: " + r.Group);
                        writer.WriteLine("Форма навчання: " + r.StudyForm);
                        writer.WriteLine("Квартплата: " + rent);
                        writer.WriteLine();
                    }

                    writer.WriteLine("--------------------------");
                }
            }

            Console.WriteLine("Звіт створено у файлі report.txt");
        }
    }
}