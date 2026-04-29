using System;
using System.Collections.Generic;
using System.Text;

namespace MusicBox
{
        public class Bandiliige : Artist
        {
            public string BandiNimi { get; private set; }
            public int LiikmeteArv { get; private set; }

            public Bandiliige(string nimi, int vanus, int kuulajaid, string bandiNimi, int liikmeteArv)
                : base(nimi, vanus, kuulajaid)
            {
                BandiNimi = bandiNimi;
                LiikmeteArv = liikmeteArv > 0 ? liikmeteArv : 1;
            }

            public override void TeenaTulu()
            {
                double kogutulu = Kuulajaid * 0.003;
                double isiklikTulu = kogutulu / LiikmeteArv;
                Console.WriteLine($"  [{Nimi}] bändi kogutulu: {kogutulu:F2}€ " +
                                  $"÷ {LiikmeteArv} liiget = {isiklikTulu:F2}€");
            }

            public override void TutvustaEnd()
            {
                Console.WriteLine($"  Bändiliige {Nimi} | bänd: {BandiNimi} | vanus: {Vanus}");
            }
        }
    }
