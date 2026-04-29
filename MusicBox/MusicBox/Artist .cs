using MusicBox;
using System;
using System.Collections.Generic;

public abstract class Artist : IPublitseeritav
{
    public string Nimi;
    public int Vanus;
    public int Kuulajaid;
    public List<string> Lood = new List<string>();

    public Artist(string nimi, int vanus, int kuulajaid)
    {
        Nimi = nimi;

        try
        {
            if (vanus < 0 || vanus > 120)
            {
                Console.WriteLine("Viga! Vanus ei ole korrektne! Määratakse: 0");
                Vanus = 0;
            }
            else
            {
                Vanus = vanus;
            }
        }
        catch
        {
            Vanus = 0;
        }

        try
        {
            if (kuulajaid < 0)
            {
                Console.WriteLine("Viga! Kuulajate arv ei saa olla negatiivne! Määratakse: 0");
                Kuulajaid = 0;
            }
            else
            {
                Kuulajaid = kuulajaid;
            }
        }
        catch
        {
            Kuulajaid = 0;
        }
    }

    public void Avalda(string lugu)
    {
        Lood.Add(lugu);
        Console.WriteLine($"[{Nimi}] avaldas uue loo: \"{lugu}\"");
    }

    public void ArvutaStatistika()
    {
        Console.WriteLine($"Statistika — kuulajaid: {Kuulajaid}, lugusid: {Lood.Count}");
    }

    public abstract void TeenaTulu();
    public abstract void TutvustaEnd();
}