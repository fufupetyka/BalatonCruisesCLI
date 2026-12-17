using BalatonCruisesCLI;

List<Cruise> Hajozasok = [];

#nullable disable
#region 
const string FilePath = "..\\..\\..\\data\\cruises.csv";
using StreamReader sr = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream) 
{
    var db = sr.ReadLine().Split(';');
    Hajozasok.Add(new()
    {
        Datum = DateTime.Parse(db[0]),
        Jarat = db[1],
        Kikoto = db[2],
        Tav_km = double.Parse(db[3].Replace(".", ",")),
        Ido_perc = int.Parse(db[4]),
        Utasok = int.Parse(db[5]),
        Kapitany = db[6]
    });
}
#endregion

//1.feladat
var f1 = Hajozasok.Count;
Console.WriteLine($"Járatok száma: {f1} db.");
//2.feladat
var f2 = Hajozasok.Sum(h => h.Utasok);
Console.WriteLine($"Összes utas: {f2} fő.");
//3.feladat
var f3 = Hajozasok.Max(h => h.Utasok);
foreach (var h in Hajozasok.Where(h => h.Utasok == f3))
{
    Console.WriteLine($"A legtöbb utast szállító járat: \n {h.Jarat}, {h.Datum}, {h.Tav_km} km, {h.Ido_perc} perc, {h.Utasok} utas, kapitány: {h.Kapitany}");
}
//4.feladat
var f4 = Hajozasok.Average(h => h.Tav_km);
Console.WriteLine($"Az átlagos táv: {Math.Round(f4,2)} km");
//5.feladat
var f5 = Hajozasok.Any(h => h.Ido_perc >= 180);
Console.WriteLine($"Van 180 percnél hosszabb járat: {f5}");
//6.feladat
var f6 = Hajozasok.Where(h => h.Tav_km >= 30).OrderByDescending(h => h.Tav_km);
Console.WriteLine("A legalább 30 km-es járatok: ");
foreach (var h in f6)
{
    Console.WriteLine($"\n {h.Jarat}: {h.Tav_km} km");
}
//7.feladat


//8.feladat

//9.feladat
