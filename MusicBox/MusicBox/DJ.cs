using System;
using System.Collections.Generic;
using System.Text;

namespace MusicBox
{
        public class DJ : Artist
        {
            public string Mikser { get; private set; }

            public DJ(string nimi, int vanus, int kuulajaid, string mikser)
                : base(nimi, vanus, kuulajaid)
            {
                Mikser = mikser;
            }

            public override void TeenaTulu()
            {
                double tulu = Kuulajaid * 0.005;
                Console.WriteLine($"  [{Nimi}] tulu: {tulu:F2}€  (kuulajad × 0.005€)");
            }

            public override void TutvustaEnd()
            {
                Console.WriteLine($"  DJ {Nimi} | mikser: {Mikser} | vanus: {Vanus}");
            }
        }
    }

