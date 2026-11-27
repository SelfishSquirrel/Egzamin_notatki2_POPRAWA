using System;
using System.Collections.Generic;

namespace MainProgram
{
    public class Program
    {
        public static void Main(string[] argc)
        {
            Note ImportantNote = new Note("Kupic chleb", "Pojsc do sklepu i kupic chleb", true);
            Note UnnecessaryNote = new Note("Spacer z psem");

            ImportantNote.PrintInfo();

            UnnecessaryNote.PrintInfo();
        }
    }

    public class Note
    {
        public string Title;
        public string Desc;
        public bool IsImportant = false;
        public DateTime Date;

        public Note(string NewTitle, string NewDesc, bool NewImportant)
        {
            Title = NewTitle;
            Desc = NewDesc;
            IsImportant = NewImportant;
            Date = DateTime.Now;
        }

        public Note(string NewTitle)
        {
            Title = NewTitle;
            Desc = "";
            IsImportant = false;
            Date = DateTime.Now;
        }

        public void PrintInfo()
        {
            Console.WriteLine("________________");
            if (IsImportant)
            {
                Console.WriteLine($"Notatka WAZNA! {Title}");
            }
            else
            {
                Console.WriteLine($"Notatka {Title}");
            }

            Console.WriteLine(Date);
            Console.WriteLine("________________");

        }
    }
}