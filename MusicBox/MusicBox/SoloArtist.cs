using System;
using System.Collections.Generic;
using System.Text;
public class SoloArtist : Artist
{
    public string Zanr { get; private set; }

    public SoloArtist(string nimi, int vanus, int kuulajaid, string zanr)
        : base(nimi, vanus, kuulajaid)
    {
        Zanr = zanr;
    }

    public override void TeenaTulu()
    {
        double tulu = Kuulajaid * 0.003;
        Console.WriteLine($"  [{Nimi}] tulu: {tulu:F2}€  (kuulajad × 0.003€)");
    }

    public override void TutvustaEnd()
    {
        Console.WriteLine($"  Sooloartist {Nimi} | žanr: {Zanr} | vanus: {Vanus}");
    }
}