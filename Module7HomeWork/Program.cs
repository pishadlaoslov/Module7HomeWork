using System;
using System.Collections.Generic;

namespace SmartHomeCommandPattern
{
    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public class Light
    {
        public void TurnOn() => Console.WriteLine("Свет включен.");
        public void TurnOff() => Console.WriteLine("Свет выключен.");
    }

    public class Door
    {
        public void Open() => Console.WriteLine("Дверь открыта.");
        public void Close() => Console.WriteLine("Дверь закрыта.");
    }

    public class Thermostat
    {
        private int temperature = 22;
        public void IncreaseTemperature()
        {
            temperature++;
            Console.WriteLine($"Температура увеличена до {temperature}°C.");
        }
        public void DecreaseTemperature()
        {
            temperature--;
            Console.WriteLine($"Температура уменьшена до {temperature}°C.");
        }
    }

    public class LightOnCommand : ICommand
    {
        private readonly Light _light;
        public LightOnCommand(Light light) => _light = light;
        public void Execute() => _light.TurnOn();
        public void Undo() => _light.TurnOff();
    }

    public class LightOffCommand : ICommand
    {
        private readonly Light _light;
        public LightOffCommand(Light light) => _light = light;
        public void Execute() => _light.TurnOff();
        public void Undo() => _light.TurnOn();
    }

    public class DoorOpenCommand : ICommand
    {
        private readonly Door _door;
        public DoorOpenCommand(Door door) => _door = door;
        public void Execute() => _door.Open();
        public void Undo() => _door.Close();
    }

    public class DoorCloseCommand : ICommand
    {
        private readonly Door _door;
        public DoorCloseCommand(Door door) => _door = door;
        public void Execute() => _door.Close();
        public void Undo() => _door.Open();
    }

    public class TemperatureUpCommand : ICommand
    {
        private readonly Thermostat _thermostat;
        public TemperatureUpCommand(Thermostat thermostat) => _thermostat = thermostat;
        public void Execute() => _thermostat.IncreaseTemperature();
        public void Undo() => _thermostat.DecreaseTemperature();
    }

    public class TemperatureDownCommand : ICommand
    {
        private readonly Thermostat _thermostat;
        public TemperatureDownCommand(Thermostat thermostat) => _thermostat = thermostat;
        public void Execute() => _thermostat.DecreaseTemperature();
        public void Undo() => _thermostat.IncreaseTemperature();
    }

    public class TV
    {
        public void TurnOn() => Console.WriteLine("Телевизор включен.");
        public void TurnOff() => Console.WriteLine("Телевизор выключен.");
    }

    public class TVOnCommand : ICommand
    {
        private readonly TV _tv;
        public TVOnCommand(TV tv) => _tv = tv;
        public void Execute() => _tv.TurnOn();
        public void Undo() => _tv.TurnOff();
    }

    public class TVOffCommand : ICommand
    {
        private readonly TV _tv;
        public TVOffCommand(TV tv) => _tv = tv;
        public void Execute() => _tv.TurnOff();
        public void Undo() => _tv.TurnOn();
    }

    public class RemoteControl
    {
        private readonly Stack<ICommand> _commandHistory = new();

        public void ExecuteCommand(ICommand command)
        {
            command.Execute();
            _commandHistory.Push(command);
        }

        public void UndoLastCommand()
        {
            if (_commandHistory.Count == 0)
            {
                Console.WriteLine("Нет команд для отмены.");
                return;
            }
            ICommand lastCommand = _commandHistory.Pop();
            lastCommand.Undo();
        }
    }

    public class Program
    {
        public static void Main()
        {
            Light light = new();
            Door door = new();
            Thermostat thermostat = new();
            TV tv = new();

            ICommand lightOn = new LightOnCommand(light);
            ICommand lightOff = new LightOffCommand(light);
            ICommand doorOpen = new DoorOpenCommand(door);
            ICommand doorClose = new DoorCloseCommand(door);
            ICommand tempUp = new TemperatureUpCommand(thermostat);
            ICommand tempDown = new TemperatureDownCommand(thermostat);
            ICommand tvOn = new TVOnCommand(tv);
            ICommand tvOff = new TVOffCommand(tv);

            RemoteControl remote = new();

            remote.ExecuteCommand(lightOn);
            remote.ExecuteCommand(doorOpen);
            remote.ExecuteCommand(tempUp);
            remote.ExecuteCommand(tvOn);

            Console.WriteLine("\n--- Отмена последних двух команд ---");
            remote.UndoLastCommand();
            remote.UndoLastCommand();

            Console.WriteLine("\n--- Продолжение работы ---");
            remote.ExecuteCommand(lightOff);
            remote.ExecuteCommand(doorClose);
            remote.ExecuteCommand(tempDown);
            remote.ExecuteCommand(tvOff);

            Console.WriteLine("\n--- Попытка отменить все команды ---");
            for (int i = 0; i < 10; i++)
                remote.UndoLastCommand();
        }
    }
}
