using System;

namespace OopModels
{
    public class Passport : IInit
    {
        private static readonly Random Generator = new Random();
        public string Number { get; private set; } = "Не задан";

        public void Init()
        {
            Number = State.ReadText("Номер паспорта: ");
        }

        public void RandomInit()
        {
            Number = Generator.Next(100000, 1000000).ToString();
        }

        public override string ToString()
        {
            return "Учебный паспорт: " + Number;
        }
    }
}
