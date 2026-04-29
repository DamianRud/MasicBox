using System;
using System.Collections.Generic;
using System.Text;

namespace MusicBox
{
        public class Podcaster : Artist
        {
            public int EpisoodeArv { get; private set; }

            public Podcaster(string nimi, int vanus, int kuulajaid, int episoodeArv)
                : base(nimi, vanus, kuulajaid)
            {
                EpisoodeArv = episoodeArv;
            }

            public override void TeenaTulu()
            {
                double tulu = EpisoodeArv * 5.0;
                Console.WriteLine($"  [{Nimi}] tulu: {tulu:F2}€  ({EpisoodeArv} episoodi × 5€)");
            }

            public override void TutvustaEnd()
            {
                Console.WriteLine($"  Podcaster {Nimi} | episoode: {EpisoodeArv} | vanus: {Vanus}");
            }
        }
    }

