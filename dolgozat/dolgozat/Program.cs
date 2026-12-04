using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using dolgozat;
namespace dolgozatcsn
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Jatek> Jatekok = new List<Jatek>();
            FileStream fs = new FileStream("videogames.csv", FileMode.Open);
            StreamReader sr = new StreamReader(fs, Encoding.UTF8);
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                Jatek j = new Jatek(sr.ReadLine());
                Jatekok.Add(j);
            }
            var elso = Jatekok.Where(i => i.Ertekeles > 4.5).Select(i => i.Ertekeles);
            Console.WriteLine($"1.feladat: {elso.Count()} db jatek van melynek az ertekelese nagyobb mint 4.5");

            var masodik = Jatekok.OrderBy(i => i.AktivJatekosok).Select(i => i.Cim).Last();
            Console.WriteLine($"2.feladat: {masodik} nevu jatekkal jatszanak a legtobben");

            var harmadik = Jatekok.Any(i => i.KiadasDatum < new DateTime(2020 - 01 - 01));
            Console.WriteLine("3.feladat:");
            Console.WriteLine(harmadik ? "$3.feladat: Nincs ilyen" : "Van ilyen");

            var negyedik = Jatekok.Average(i => i.Ertekeles);
            Console.WriteLine($"4.feladat: A jatekok ertekeleseinek atlaga: {Math.Round(negyedik, 2)}");

            var otodik = Jatekok.FirstOrDefault(i => i.Cim == "Cyber City 2077");
            Console.WriteLine($"5.feladat: {otodik.Cim}");

            Console.WriteLine("6.feldat: RPG játékok: ");
            var hatodik = Jatekok.Where(i => i.Mufaj == "RPG").OrderByDescending(i => i.KiadasDatum);
            foreach (var r in hatodik)
            {
                Console.WriteLine($"\t- {r.Cim}");
            }
            var hetedik = Jatekok.OrderByDescending(i => i.Ertekeles).Take(3);
            Console.WriteLine("7.feladat: A 3 legjobban ertekelt játék: ");
            foreach (var l in hetedik)
            {
                Console.WriteLine($"\t- {l.Cim} | {l.Ertekeles}");
            }
        }
    }
}