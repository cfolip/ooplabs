using System;
using System.Text.RegularExpressions;

namespace Lab05_06.Text
{
    static class StringTasks
    {
        internal static void ShowMenu()
        {
            string text = "";
            string[] examples =
            {
                "static void PrintUpper string info12346: WriteLine ToUpper info, 1234info.",
                "int _name; alpha123, gamma456! 9bad?",
                "123, 77; static void."
            };

            int choice;
            do
            {
                choice = Program.ReadMenu("Выбрать готовую строку",
                    "Найти самые длинные идентификаторы");
                switch (choice)
                {
                    case 1:
                        Console.Write("Введите строку: ");
                        text = Console.ReadLine();
                        if (text == null)
                            return;
                        Program.Print(text);
                        break;
                    case 2:
                        for (int i = 0; i < examples.Length; i++)
                            Console.WriteLine("{0}. {1}", i + 1, examples[i]);
                        int number = Program.ReadInt("Номер примера: ", 1, examples.Length);
                        text = examples[number - 1];
                        Program.Print(text);
                        break;
                    case 3:
                        Program.Print(text);
                        break;
                    case 4:
                        if (text.Trim().Length == 0)
                            Program.Print(text);
                        else if (!Regex.IsMatch(text.Trim(), @"\A([^.!?]+[.!?])+\z"))
                            Console.WriteLine(
                                "Каждое предложение должно заканчиваться знаком . ! или ?");
                        else
                        {
                            string result = FindLongestIdentifiers(text);
                            if (result.Length == 0)
                                Console.WriteLine("Идентификаторы не найдены.");
                            else
                                Console.WriteLine("Самые длинные идентификаторы: {0}",
                                    result);
                        }
                        break;
                }
            } while (choice != 0);
        }

        static string FindLongestIdentifiers(string text)
        {
            char[] separators = { ' ', '\t', ',', ';', ':', '.', '!', '?' };
            string[] words = text.Split(separators);
            string[] keywords = (
                "abstract as base bool break byte case catch char checked class " +
                "const continue decimal default delegate do double else enum event " +
                "explicit extern false finally fixed float for foreach goto if " +
                "implicit in int interface internal is lock long namespace new null " +
                "object operator out override params private protected public " +
                "readonly ref return sbyte sealed short sizeof stackalloc static " +
                "string struct switch this throw true try typeof uint ulong " +
                "unchecked unsafe ushort using virtual void volatile while").Split(' ');

            int longest = 0;
            int count = 0;
            string[] names = new string[words.Length];

            for (int i = 0; i < words.Length; i++)
            {
                string word = words[i];
                if (!Regex.IsMatch(word, @"\A[\p{L}_][\p{L}\p{Nd}]*\z") ||
                    Array.IndexOf(keywords, word) >= 0)
                    continue;

                if (word.Length > longest)
                {
                    longest = word.Length;
                    count = 0;
                }

                if (word.Length == longest && Array.IndexOf(names, word, 0, count) < 0)
                {
                    names[count] = word;
                    count++;
                }
            }

            return string.Join(", ", names, 0, count);
        }
    }
}
