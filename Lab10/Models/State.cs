using System;

namespace OopModels
{
    public interface IInit
    {
        void Init();
        void RandomInit();
    }

    public class StateNote
    {
        public string Text { get; set; }

        public StateNote(string text)
        {
            Text = text;
        }
    }

    public class State : IInit, IComparable, ICloneable
    {
        protected static readonly Random Generator = new Random();
        private string name;
        private string continent;
        private int population;
        private double area;

        public string Name
        {
            get { return name; }
            set { name = NonEmpty(value); }
        }

        public string Continent
        {
            get { return continent; }
            set { continent = NonEmpty(value); }
        }

        public int Population
        {
            get { return population; }
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Population));
                population = value;
            }
        }

        public double Area
        {
            get { return area; }
            set
            {
                if (value <= 0 || double.IsNaN(value) || double.IsInfinity(value))
                    throw new ArgumentOutOfRangeException(nameof(Area));
                area = value;
            }
        }

        public StateNote Note { get; private set; }

        public virtual string Form { get { return "Государство"; } }

        public State() : this("Не указано", "Не указано", 0) { }

        public State(string name, string continent, int population)
        {
            Name = name;
            Continent = continent;
            Population = population;
            Area = 1;
            Note = new StateNote("");
        }

        public State(State other) : this(other.Name, other.Continent, other.Population)
        {
            Area = other.Area;
            Note.Text = other.Note.Text;
        }

        protected static string NonEmpty(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Строка не может быть пустой.");
            return value.Trim();
        }

        internal static string ReadText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = Console.ReadLine();
                if (value == null)
                    throw new InvalidOperationException("Ввод завершён.");
                if (!string.IsNullOrWhiteSpace(value))
                    return value.Trim();
                Console.WriteLine("Введите непустую строку.");
            }
        }

        public virtual void Init()
        {
            Name = ReadText("Название: ");
            Continent = ReadText("Континент: ");
            int parsedPopulation;
            while (!int.TryParse(ReadText("Население: "), out parsedPopulation) || parsedPopulation < 0)
                Console.WriteLine("Введите целое число не меньше нуля.");
            Population = parsedPopulation;
            double parsedArea;
            while (!double.TryParse(ReadText("Площадь: "), out parsedArea)
                || parsedArea <= 0 || double.IsNaN(parsedArea) || double.IsInfinity(parsedArea))
                Console.WriteLine("Введите конечное положительное число.");
            Area = parsedArea;
        }

        public virtual void RandomInit()
        {
            string[] continents = { "Европа", "Азия", "Африка", "Северная Америка", "Южная Америка" };
            Name = "Страна " + Generator.Next(1000, 10000);
            Continent = continents[Generator.Next(continents.Length)];
            Population = Generator.Next(10000, 20000000);
            Area = Generator.Next(100, 1000000);
        }

        protected string BaseDescription()
        {
            return Name + ", " + Continent + ", население " + Population + ", площадь " + Area;
        }

        public virtual void Show()
        {
            Console.WriteLine(ToString());
        }

        public void ShowNormal()
        {
            Console.WriteLine("Государство: " + BaseDescription());
        }

        public override string ToString()
        {
            return Form + ": " + BaseDescription();
        }

        public override bool Equals(object obj)
        {
            State other = obj as State;
            return other != null && GetType() == other.GetType()
                && Name == other.Name && Continent == other.Continent
                && Population == other.Population && Area == other.Area;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(GetType(), Name, Continent, Population, Area);
        }

        public int CompareTo(object obj)
        {
            if (obj == null)
                return 1;
            State other = obj as State;
            if (other == null)
                throw new ArgumentException("Можно сравнить только государства.");
            int result = string.CompareOrdinal(Name, other.Name);
            if (result == 0)
                result = string.CompareOrdinal(Continent, other.Continent);
            if (result == 0)
                result = Population.CompareTo(other.Population);
            if (result == 0)
                result = Area.CompareTo(other.Area);
            return result;
        }

        public virtual object Clone()
        {
            return new State(this);
        }

        public State ShallowCopy()
        {
            return (State)MemberwiseClone();
        }

        public State BaseState
        {
            get { return new State(this); }
        }
    }
}
