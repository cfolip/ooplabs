using System;

namespace OopModels
{
    public class Monarchy : State
    {
        private string monarch;

        public string Monarch
        {
            get { return monarch; }
            set { monarch = NonEmpty(value); }
        }

        public override string Form { get { return "Монархия"; } }

        public Monarchy() : this("Монархия", "Не указано", 0, "Не указан") { }

        public Monarchy(string name, string continent, int population, string monarch)
            : base(name, continent, population)
        {
            Monarch = monarch;
        }

        public Monarchy(Monarchy other) : base(other)
        {
            Monarch = other.Monarch;
        }

        public override void Init()
        {
            base.Init();
            Monarch = ReadText("Монарх: ");
        }

        public override void RandomInit()
        {
            base.RandomInit();
            string[] names = { "Александр I", "Виктор II", "Анна III", "Ирина I" };
            Monarch = names[Generator.Next(names.Length)];
        }

        public override void Show()
        {
            Console.WriteLine(ToString());
        }

        public override string ToString()
        {
            return base.ToString() + ", монарх: " + Monarch;
        }

        public override bool Equals(object obj)
        {
            Monarchy other = obj as Monarchy;
            return other != null && base.Equals(other) && Monarch == other.Monarch;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(base.GetHashCode(), Monarch);
        }

        public override object Clone()
        {
            return new Monarchy(this);
        }
    }
}
