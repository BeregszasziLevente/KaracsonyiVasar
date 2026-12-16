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

List<Arus> diszkiv = arusok.Where(x => x.Diszkiviligitas).ToList();
Console.WriteLine($"Díszkivilágítást kérő árusok száma: {diszkiv.LongCount()} db");

Console.WriteLine("\nGASZTRO kategóriájú árusok:");
List<Arus> gasztro = arusok.Where(x => x.Kategoria=="GASZTRO").ToList();
foreach (var sor in gasztro)
{
    Console.WriteLine($"{sor.StandNev} ({sor.BereltNapok} nap)");
}

Console.WriteLine("\nEldöntés:");
string dontes = "";
if (arusok.Any(x => x.FizetendoOsszeg() > 750000)) dontes = "Igen";
else dontes = "Nem";
Console.WriteLine($"Volt 750 000 Ft feletti bérleti díj: {dontes}");

Console.WriteLine("\nTop 3 leghosszabb ideig bérlő stand:");
List<Arus> top3 = arusok.OrderByDescending(x => x.BereltNapok).Take(3).ToList();
int sorszam = 0;
foreach (var sor in top3)
{
    sorszam++;
    Console.WriteLine($"{sorszam}. {sor.StandNev} - {sor.BereltNapok} nap");
}