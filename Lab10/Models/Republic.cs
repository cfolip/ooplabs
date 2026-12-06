using System;

namespace OopModels
{
    public class Republic : State
    {
        private string president;

        public string President
        {
            get { return president; }
            set { president = NonEmpty(value); }
        }

        public override string Form { get { return "Республика"; } }

        public Republic() : this("Республика", "Не указано", 0, "Не указан") { }

        public Republic(string name, string continent, int population, string president)
            : base(name, continent, population)
        {
            President = president;
        }

        public Republic(Republic other) : base(other)
        {
            President = other.President;
        }

        public override void Init()
        {
            base.Init();
            President = ReadText("Президент: ");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            string[] names = { "Александр", "Виктор", "Анна", "Ирина" };
            President = names[Generator.Next(names.Length)];
        }

        public override void Show()
        {
            Console.WriteLine(ToString());
        }

        public override string ToString()
        {
            return base.ToString() + ", президент: " + President;
        }

        public override bool Equals(object obj)
        {
            Republic other = obj as Republic;
            return other != null && base.Equals(other) && President == other.President;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), President);
        }

        public override object Clone()
        {
            return new Republic(this);
        }
    }
}
