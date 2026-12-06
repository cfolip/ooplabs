using System;

namespace OopModels
{
    public class Kingdom : Monarchy
    {
        private string dynasty;

        public string Dynasty
        {
            get { return dynasty; }
            set { dynasty = NonEmpty(value); }
        }

        public override string Form { get { return "Королевство"; } }

        public Kingdom() : this("Королевство", "Не указано", 0, "Не указан", "Не указана") { }

        public Kingdom(string name, string continent, int population, string monarch, string dynasty)
            : base(name, continent, population, monarch)
        {
            Dynasty = dynasty;
        }

        public Kingdom(Kingdom other) : base(other)
        {
            Dynasty = other.Dynasty;
        }

        public override void Init()
        {
            base.Init();
            Dynasty = ReadText("Династия: ");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            string[] dynasties = { "Альфа", "Бета", "Гамма" };
            Dynasty = dynasties[Generator.Next(dynasties.Length)];
        }

        public override void Show()
        {
            Console.WriteLine(ToString());
        }

        public override string ToString()
        {
            return base.ToString() + ", династия: " + Dynasty;
        }

        public override bool Equals(object obj)
        {
            Kingdom other = obj as Kingdom;
            return other != null && base.Equals(other) && Dynasty == other.Dynasty;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), Dynasty);
        }

        public override object Clone()
        {
            return new Kingdom(this);
        }
    }
}
