using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace KuhtinDanPZ1
{
    interface ISwitchable { void TurnOn(); void TurnOff(); bool IsOn { get; } }
    interface ISensor { string GetReading(); }

    abstract class Device
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public abstract string Type { get; }

        public Device() { }
        public Device(string id, string name) { Id = id; Name = name; }

        public override string ToString() => $"{Id}: {Type} \"{Name}\"";
    }

    class Light : Device, ISwitchable
    {
        public override string Type => "Лампа";
        public bool IsOn { get; private set; }
        public Light() { }
        public Light(string id, string name) : base(id, name) { }
        public void TurnOn() { IsOn = true; }
        public void TurnOff() { IsOn = false; }
        public override string ToString() => $"{Id}: {Type} \"{Name}\" ({(IsOn ? "Включена" : "Выключена")})";
    }

    class Thermostat : Device, ISwitchable, ISensor
    {
        public override string Type => "Термостат";
        public bool IsOn { get; private set; }
        public double Temp { get; private set; } = 22;
        public Thermostat() { }
        public Thermostat(string id, string name) : base(id, name) { }
        public void TurnOn() { IsOn = true; }
        public void TurnOff() { IsOn = false; }
        public void SetTemperature(double t) { Temp = t; }
        public string GetReading()
        {
            if (new Random().Next(0, 10) == 0) throw new Exception("Нет соединения с устройством");
            return $"Температура={Temp}°C";
        }
        public override string ToString() => $"{Id}: {Type} \"{Name}\" ({(IsOn ? "Включен" : "Выключен")}, Темп={Temp}°C)";
    }

    class Alarm : Device, ISwitchable
    {
        public override string Type => "Сигнализация";
        public bool IsOn { get; private set; }
        public Alarm() { }
        public Alarm(string id, string name) : base(id, name) { }
        public void TurnOn() { IsOn = true; }
        public void TurnOff() { IsOn = false; }
        public override string ToString() => $"{Id}: {Type} \"{Name}\" ({(IsOn ? "Включена" : "Выключена")})";
    }

    class MotionSensor : Device, ISensor
    {
        public override string Type => "Датчик движения";
        public MotionSensor() { }
        public MotionSensor(string id, string name) : base(id, name) { }
        public string GetReading()
        {
            if (new Random().Next(0, 10) == 0) throw new Exception("Нет соединения с устройством");
            return "Движение: нет";
        }
        public override string ToString() => $"{Id}: {Type} \"{Name}\" ({GetReading()})";
    }

    class Program
    {
        static List<Device> devices = new List<Device>();

        static void Main()
        {
            devices.Add(new Light("1", "Лампа в комнате"));
            devices.Add(new Thermostat("2", "Термостат на кухне"));
            devices.Add(new Alarm("3", "Сигнализация"));
            devices.Add(new MotionSensor("4", "Датчик коридора"));

            while (true)
            {
                Console.WriteLine("\n1-Показать устройства  2-Управление  3-Добавить  4-Удалить  5-Сортировать  6-Сохранить  7-Загрузить  8-Выход");
                Console.Write("Выберите действие: ");
                string c = Console.ReadLine();
                try
                {
                    if (c == "1") ShowDevices();
                    else if (c == "2") Control();
                    else if (c == "3") Add();
                    else if (c == "4") Remove();
                    else if (c == "5") SortDevices();
                    else if (c == "6") SaveConfig();
                    else if (c == "7") LoadConfig();
                    else if (c == "8") break;
                    else Console.WriteLine("Неверная команда");
                }
                catch (Exception ex) { Console.WriteLine("Ошибка: " + ex.Message); }
            }
        }

        static void ShowDevices()
        {
            Console.WriteLine("\nСписок устройств:");
            foreach (var d in devices) Console.WriteLine(d);
        }

        static void Control()
        {
            ShowDevices();
            Console.Write("Введите Id устройства: ");
            string id = Console.ReadLine();
            var d = devices.FirstOrDefault(x => x.Id == id);
            if (d == null) throw new Exception("Устройство не найдено");

            if (d is Thermostat t)
            {
                Console.WriteLine("1-Включить  2-Выключить  3-Показать температуру  4-Установить температуру");
                string cmd = Console.ReadLine();
                if (cmd == "1") t.TurnOn();
                else if (cmd == "2") t.TurnOff();
                else if (cmd == "3") Console.WriteLine(t.GetReading());
                else if (cmd == "4")
                {
                    Console.Write("Введите температуру: ");
                    if (double.TryParse(Console.ReadLine(), out double temp)) t.SetTemperature(temp);
                }
            }
            else if (d is Light l)
            {
                Console.WriteLine("1-Включить  2-Выключить");
                string cmd = Console.ReadLine();
                if (cmd == "1") l.TurnOn();
                else if (cmd == "2") l.TurnOff();
            }
            else if (d is Alarm a)
            {
                Console.WriteLine("1-Включить  2-Выключить");
                string cmd = Console.ReadLine();
                if (cmd == "1") a.TurnOn();
                else if (cmd == "2") a.TurnOff();
            }
            else if (d is MotionSensor m)
            {
                Console.WriteLine("1-Проверить движение");
                string cmd = Console.ReadLine();
                if (cmd == "1") Console.WriteLine(m.GetReading());
            }
        }

        static void Add()
        {
            Console.Write("Тип (Лампа/Термостат/Сигнализация/Датчик движения): ");
            string t = Console.ReadLine();

            string id;
            while (true)
            {
                Console.Write("Id: ");
                id = Console.ReadLine();
                if (devices.Any(x => x.Id == id))
                    Console.WriteLine("Id уже занят, введите другой");
                else break;
            }

            Console.Write("Название: ");
            string n = Console.ReadLine();
            Device d = null;
            if (t == "Лампа") d = new Light(id, n);
            else if (t == "Термостат") d = new Thermostat(id, n);
            else if (t == "Сигнализация") d = new Alarm(id, n);
            else if (t == "Датчик движения") d = new MotionSensor(id, n);
            else { Console.WriteLine("Неизвестный тип"); return; }
            devices.Add(d);
            Console.WriteLine($"Устройство '{d.Type} \"{d.Name}\"' добавлено!");
            ShowDevices();
        }

        static void Remove()
        {
            ShowDevices();
            Console.Write("Введите Id устройства для удаления: ");
            string id = Console.ReadLine();
            var d = devices.FirstOrDefault(x => x.Id == id);
            if (d == null) throw new Exception("Устройство не найдено");
            devices.Remove(d);
            Console.WriteLine("Удалено.");
            ShowDevices();
        }

        static void SortDevices()
        {
            devices = devices.OrderBy(d => d.Type).ToList();
            Console.WriteLine("Список отсортирован по алфавиту.");
            ShowDevices();
        }

        static void SaveConfig()
        {
            string json = JsonConvert.SerializeObject(devices, Newtonsoft.Json.Formatting.Indented);
            File.WriteAllText("devices.json", json);
            Console.WriteLine("Конфигурация сохранена в devices.json");
        }

        static void LoadConfig()
        {
            if (!File.Exists("devices.json"))
            {
                Console.WriteLine("Файл не найден");
                return;
            }
            string json = File.ReadAllText("devices.json");
            devices = JsonConvert.DeserializeObject<List<Device>>(json, new JsonSerializerSettings
            {
                TypeNameHandling = TypeNameHandling.All
            });
            Console.WriteLine("Конфигурация загружена из файла.");
            ShowDevices();
        }
    }
}