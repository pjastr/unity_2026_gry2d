using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Numery warstw (Layers) i nazwy warstw sortowania (Sorting Layers) używane w projekcie.
    /// Generator scen (menu Gry 2D) dopisuje je do Project Settings > Tags and Layers.
    /// </summary>
    public static class Warstwy
    {
        // warstwy fizyki (Layer) – macierz kolizji: Project Settings > Physics 2D > Layer Collision Matrix
        public const int Gracz = 6;
        public const int Teren = 7;
        public const int Przeciwnicy = 8;
        public const int Znajdzki = 9;
        public const int Duchy = 10;

        public static readonly string[] Nazwy = { "Gracz", "Teren", "Przeciwnicy", "Znajdzki", "Duchy" };

        /// <summary>Maska podłoża dla sprawdzania "czy stoję" – teren, skrzynie, przeciwnicy (można po nich skakać).</summary>
        public static int MaskaPodloza => (1 << Teren) | (1 << 0) | (1 << Przeciwnicy);

        // warstwy sortowania (Sorting Layer) – kolejność rysowania sprite'ów, od tyłu do przodu
        public const string SortTlo = "Tlo";
        public const string SortTeren = "Teren";
        public const string SortObiekty = "Obiekty";
        public const string SortPostacie = "Postacie";
        public const string SortPierwszyPlan = "Pierwszy_plan";

        public static readonly string[] Sortowanie = { SortTlo, SortTeren, SortObiekty, SortPostacie, SortPierwszyPlan };
    }
}
