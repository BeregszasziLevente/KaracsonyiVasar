using KaracsonyiVasar;
using System.IO;

List<Arus> arusok = new List<Arus>();

Console.WriteLine("Rögzített karácsonyi árusok:");

foreach (var sor in File.ReadAllLines("arusok.txt").Skip(1))
{
    Arus peldany = new Arus(sor);
    arusok.Add(peldany);
    Console.WriteLine(peldany);
}

Console.WriteLine("\nÖsszesített statisztika:");
Console.WriteLine($"Karácsonyi vásár teljes bevétele: {arusok.Sum(x=>x.FizetendoOsszeg())} Ft");
Console.WriteLine($"Legrövidebb bérlés: {arusok.Min(x=>x.BereltNapok)} nap, leghosszabb bérlés: {arusok.Max(x => x.BereltNapok)} nap");
Console.WriteLine($"Átlagos standméret: {Math.Round(arusok.Average(x=>x.MeretNm),1)} nm");
Console.WriteLine($"Legtöbbet fizető stand: {arusok.MaxBy(x=>x.FizetendoOsszeg()).StandNev} ({arusok.Max(x => x.FizetendoOsszeg())} Ft)");

