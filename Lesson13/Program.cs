namespace Lesson13
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var t = new Thermometer();
            t.TemperatureCelsius = 25;
            t.TemperatureCelsius = -1555;
            Console.WriteLine(t.TemperatureFahrenheit);
        }

        public class Thermometer
        {
            private int _temperatureCelsius;
            public int TemperatureCelsius
            {
                get { return _temperatureCelsius; }
                set
                {
                    if (value >= -273)
                    {
                        _temperatureCelsius = value;
                    }
                    else
                    {
                        Console.WriteLine($"Значение должно быть больше -274");
                    }
                }
            }

            public int TemperatureFahrenheit
            {
                get
                {
                    return (_temperatureCelsius * 9 / 5) + 32;
                }
            }
        }

        public class BankAccount
        {
            private double _balance;

            public void Deposit(double amount)
            {
                _balance += amount;
            }

            public void WithDraw(double amount)
            {
                if (_balance >= amount)
                {
                    _balance -= amount;
                }
                else
                {
                    Console.WriteLine("Недостаточно средств.");
                }
            }

            public void ShowBalance()
            {
                Console.WriteLine(_balance);
            }
        }

        public class Person
        {
            private string _name;
            private int _age;

            public string Name { 
                get { return _name; }
                set
                {
                    if (!string.IsNullOrEmpty(value))
                    {
                        _name = value;
                    }
                    else
                    {
                        Console.WriteLine("Имя нельзя задать пустым.");
                    }   
                }
            }

            public int Age
            {
                get { return _age; }
                set
                {
                    if (value >= 0)
                    {
                        _age = value;
                    }
                    else
                    {
                        Console.WriteLine("Возраст не может быть отрицательным");
                    }
                }
            }
        }
    }
}
