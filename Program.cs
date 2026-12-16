using KaracsonyiVasar;
using System.IO;

List<Arus> arusok = new List<Arus>();

foreach (var sor in File.ReadAllLines("arusok.txt").Skip(1))
{
    Arus peldany = new Arus(sor);
    arusok.Add(peldany);
}