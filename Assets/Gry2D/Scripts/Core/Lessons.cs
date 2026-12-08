using UnityEngine;

namespace Gry2D
{
    /// <summary>Jedna lekcja = jedna scena: opis w grze (HUD) i treść okna „Przewodnik krok po kroku”.</summary>
    public class Lesson
    {
        public string scene;            // nazwa pliku sceny (bez .unity)
        public string title;            // tytuł w HUD i w Przewodniku
        public string summary;          // opis w panelu HUD (klawisz C)
        public string sceneHint;        // co robią Spacja / LPM / PPM
        public string controls;         // sterowanie postacią
        public bool spaceIsGameplay;    // Spacja = skok (nie akcja sceny)
        public string code;             // najważniejszy kod / ustawienia
        public string[] steps;          // „zrób sam w edytorze” – krok po kroku
        public string[] hints;
        public string exercise;
        public string exerciseObject;   // nazwa obiektu ćwiczenia sprawdzanego automatycznie
        public string solutionObject;   // gotowy obiekt w scenie (wzór)
        public Vector3 exerciseSpot;
    }

    /// <summary>
    /// Treść kursu „Podstawy gier 2D w Unity” – 15 scen. Teksty po polsku, kod i nazwy w Unity po angielsku.
    /// </summary>
    public static class Lessons
    {
        const string Walk = "<b>A / D</b> – ruch   <b>Spacja</b> – skok";
        const string WalkShift = Walk + "   <b>Shift + A/D/W/S</b> – parametry";

        public static readonly Lesson[] All =
        {
            // ------------------------------------------------------------------ 01
            new Lesson
            {
                scene = "01_Widoki_2D_i_2_5D",
                title = "01. Widoki w grach: 2D z boku, 2D z góry, 2,5D",
                summary =
                    "Widok określa, jak gracz widzi świat i w ilu kierunkach (osiach) porusza się postać.\n" +
                    "• <b>2D z boku</b> (side-scrolling, np. Super Mario Bros.) – ruch w osi X, oś Y przez skok i grawitację.\n" +
                    "• <b>2D z góry</b> (top-down, np. The Legend of Zelda) – ruch w osiach X i Y, bez grawitacji.\n" +
                    "• <b>2,5D</b> – rozgrywka w dwóch osiach, ale grafika z głębią (kamera perspektywiczna, modele 3D lub rzut izometryczny).\n" +
                    "W Unity gra 2D to nadal świat 3D: sprite'y leżą w płaszczyźnie XY, kamera patrzy wzdłuż osi Z.",
                sceneHint = "<b>LPM</b> – następny widok",
                controls = "<b>WASD</b> – ruch   <b>Spacja</b> – skok (widok z boku)   <b>Shift + A/D/W/S</b> – parametry",
                spaceIsGameplay = true,
                code =
                    "// widok z boku – grawitacja działa w osi Y\n" +
                    "rb.gravityScale = 3f;\n" +
                    "rb.linearVelocityX = input.x * speed;\n\n" +
                    "// widok z góry – grawitacja wyłączona, ruch w 8 kierunkach\n" +
                    "rb.gravityScale = 0f;\n" +
                    "rb.linearVelocity = Vector2.ClampMagnitude(input, 1f) * speed;\n\n" +
                    "// 2,5D – ta sama rozgrywka, kamera perspektywiczna\n" +
                    "cam.orthographic = false;   // warstwy tła na różnych Z = paralaksa",
                steps = new[]
                {
                    "Otwórz scenę i naciśnij Play. LPM przełącza widoki – zwróć uwagę, co się zmienia w ruchu postaci, a co w kamerze.",
                    "Zatrzymaj Play. W Hierarchy zaznacz Main Camera – w Inspectorze pole <b>Projection</b>: Orthographic (2D) lub Perspective (3D, 2,5D).",
                    "Zaznacz <b>Swiat_z_boku/Gracz</b>: Rigidbody2D ma Gravity Scale = 3, a <b>Swiat_z_gory/Gracz_z_gory</b> – Gravity Scale = 0. To jedyna różnica fizyki między widokami.",
                    "Zaznacz warstwy tła w Swiat_z_boku/Tlo – mają różne pozycje Z (np. 6, 12). Przy kamerze Orthographic Z nie zmienia rozmiaru, przy Perspective – dalsze warstwy są mniejsze i wolniej się przesuwają.",
                    "Ćwiczenie: kliknij „Utwórz obiekt ćwiczenia” (powstanie <b>Moj_gracz_z_gory</b> w ogrodzie). Przeciągnij na niego z Project sprite Grafika/Postac/Gracz_stoi_0 (pole Sprite w Sprite Renderer – dodaj komponent Add Component → Sprite Renderer).",
                    "Dodaj Add Component → <b>Rigidbody 2D</b>: Gravity Scale = 0, Constraints → Freeze Rotation Z ✓.",
                    "Dodaj Add Component → <b>Capsule Collider 2D</b> i skrypt <b>TopDownController2D</b>. Kliknij „Sprawdź”, potem Play i włącz widok z góry.",
                },
                hints = new[]
                {
                    "Stopnie swobody: ile niezależnych kierunków ruchu ma obiekt. W 2D: przesunięcia X, Y i obrót wokół Z.",
                    "Freeze Rotation Z – postać nie przewraca się po zderzeniu (obrót wokół osi Z jest wtedy zablokowany).",
                    "W widoku z góry ruch po przekątnej trzeba znormalizować (ClampMagnitude), inaczej byłby √2 razy szybszy.",
                },
                exercise = "Zbuduj postać do widoku z góry: <b>Moj_gracz_z_gory</b> ze Sprite Renderer, Rigidbody 2D (Gravity Scale 0, Freeze Rotation Z), Collider 2D i skryptem TopDownController2D.",
                exerciseObject = "Moj_gracz_z_gory",
                solutionObject = "Gracz_z_gory",
                exerciseSpot = new Vector3(2f, 102f, 0f),
            },

            // ------------------------------------------------------------------ 02
            new Lesson
            {
                scene = "02_Sprite_Renderer",
                title = "02. Sprite i Sprite Renderer",
                summary =
                    "<b>Sprite</b> to obrazek 2D (tekstura PNG zaimportowana jako Texture Type = Sprite).\n" +
                    "<b>Sprite Renderer</b> rysuje sprite: <b>Sprite</b>, <b>Color</b> (mnożony przez kolor obrazka), <b>Flip X/Y</b>, " +
                    "<b>Draw Mode</b>: Simple (skalowanie), Sliced (9-slice – rogi nie są rozciągane, wymaga Border w Sprite Editor), Tiled (powtarzanie).\n" +
                    "Rozmiar w świecie = piksele / <b>Pixels Per Unit</b>; punkt zaczepienia – <b>Pivot</b>.",
                sceneHint = "<b>Spacja</b> – następny sprite postaci",
                controls = "<b>A / D</b> – wybór parametru   <b>W / S</b> – zmiana",
                code =
                    "var sr = GetComponent<SpriteRenderer>();\n" +
                    "sr.sprite = frames[1];          // podmiana obrazka (tak działa animacja klatkowa)\n" +
                    "sr.flipX = input.x < 0f;        // odwrócenie w lewo – bez ujemnej skali\n" +
                    "sr.color = new Color(1, 1, 1, 0.4f);  // półprzezroczystość\n\n" +
                    "// 9-slice: Draw Mode = Sliced + rozmiar w jednostkach\n" +
                    "sr.drawMode = SpriteDrawMode.Sliced;\n" +
                    "sr.size = new Vector2(4f, 2f);",
                steps = new[]
                {
                    "W Project zaznacz <b>Grafika/Ksztalty/Panel_9slice</b>. W Inspectorze: Texture Type = <b>Sprite (2D and UI)</b>, Sprite Mode = Single, Pixels Per Unit = 96, Mesh Type = <b>Full Rect</b>.",
                    "Kliknij <b>Sprite Editor</b> (wymaga pakietu 2D Sprite) – w polu Border wpisz L/R/T/B = 30. Zielone linie dzielą obrazek na 9 części. Apply.",
                    "Przeciągnij Panel_9slice z Project do sceny – powstaje obiekt z komponentem Sprite Renderer.",
                    "W Sprite Renderer ustaw <b>Draw Mode = Sliced</b> i zmień Size (np. 4 × 2). Porównaj ze zmianą Scale w Transform (Draw Mode = Simple).",
                    "Zmień obiekt na <b>Tiled</b> i użyj sprite'a Wzor_cegly – wzór się powtarza zamiast rozciągać.",
                    "Na postaci zaznacz Flip X, zmień Color (np. alfa 0,4). Zwróć uwagę: kolor mnoży kolory obrazka – biały sprite można barwić na dowolny kolor.",
                    "Ćwiczenie: „Utwórz obiekt ćwiczenia” → <b>Moj_panel</b>. Dodaj Sprite Renderer z Panel_9slice, Draw Mode = Sliced, Size szerokość ≥ 3. Sprawdź.",
                },
                hints = new[]
                {
                    "Bez Border w Sprite Editor tryb Sliced działa jak Simple – Unity ostrzega w Inspectorze.",
                    "Mesh Type = Full Rect jest potrzebny w trybach Sliced i Tiled (Tight tnie siatkę po kształcie obrazka).",
                    "Pivot ustawiamy w Sprite Editor (np. Bottom dla postaci – stopy w punkcie (0,0) obiektu).",
                },
                exercise = "Utwórz <b>Moj_panel</b>: Sprite Renderer z Panel_9slice w trybie Sliced, szerokość co najmniej 3 jednostki.",
                exerciseObject = "Moj_panel",
                solutionObject = "Panel_Sliced",
                exerciseSpot = new Vector3(4f, -3.5f, 0f),
            },

            // ------------------------------------------------------------------ 03
            new Lesson
            {
                scene = "03_Kolejnosc_rysowania",
                title = "03. Kolejność rysowania: Sorting Layer, Order in Layer, oś Y",
                summary =
                    "Sprite'y są półprzezroczyste – nie zapisują głębi, więc o tym, co jest z przodu, decyduje <b>kolejność rysowania</b>:\n" +
                    "1) <b>Sorting Layer</b> (lista w Project Settings > Tags and Layers),\n2) <b>Order in Layer</b> (większy = bliżej),\n" +
                    "3) odległość od kamery albo <b>oś sortowania</b>.\n" +
                    "W widoku z góry ustawia się sortowanie po osi Y (Transparency Sort Mode = Custom Axis (0, 1, 0)) " +
                    "i <b>Sprite Sort Point = Pivot</b> z pivotem u podstawy obiektu – postać chowa się za drzewem, gdy jest wyżej na ekranie.",
                sceneHint = "<b>LPM</b> – następna warstwa postaci (lewa część)",
                controls = "<b>WASD</b> – ruch w ogrodzie   <b>Shift + A/D/W/S</b> – parametry",
                spaceIsGameplay = true,
                code =
                    "sr.sortingLayerName = \"Postacie\";\n" +
                    "sr.sortingOrder = 2;                       // Order in Layer\n" +
                    "sr.spriteSortPoint = SpriteSortPoint.Pivot; // sortuj wg pivota, nie środka\n\n" +
                    "// widok z góry: niżej na ekranie = bliżej widza\n" +
                    "cam.transparencySortMode = TransparencySortMode.CustomAxis;\n" +
                    "cam.transparencySortAxis = new Vector3(0, 1, 0);\n" +
                    "// (globalnie: Project Settings > Graphics > Transparency Sort Mode;\n" +
                    "//  w URP z 2D Renderer – ustawienie w Renderer 2D Data)",
                steps = new[]
                {
                    "Edit → Project Settings → <b>Tags and Layers</b> → Sorting Layers: zobacz listę Tlo, Default, Teren, Obiekty, Postacie, Pierwszy_plan. Kolejność na liście = kolejność rysowania (niżej = bliżej).",
                    "Zaznacz <b>Warstwy/Postac</b> i w Sprite Renderer zmieniaj Sorting Layer i Order in Layer – postać przechodzi przed / za górami, ziemią i krzakiem.",
                    "Zaznacz drzewo w ogrodzie. W Project (Grafika/Z_gory/Drzewo) w Sprite Editor pivot jest u podstawy pnia (Custom, y = 0,05).",
                    "W Sprite Renderer drzewa i postaci w ogrodzie: Sorting Layer = <b>Obiekty</b> (wspólna warstwa!), <b>Sprite Sort Point = Pivot</b>.",
                    "Kamera ogrodu sortuje po osi Y: w grze ustawia to skrypt (cam.transparencySortMode). W projekcie bez skryptu: Project Settings → Graphics → Transparency Sort Mode = Custom Axis, Axis (0, 1, 0).",
                    "Play: chodź wokół drzew – przy wyłączonym sortowaniu po Y (Shift + W/S na parametrze) postać zawsze jest przed albo zawsze za drzewem.",
                    "Ćwiczenie: „Utwórz obiekt ćwiczenia” → <b>Moje_drzewo</b> w ogrodzie: Sprite Renderer ze sprite'em Drzewo, Sorting Layer Obiekty, Sprite Sort Point = Pivot. Sprawdź.",
                },
                hints = new[]
                {
                    "Order in Layer działa tylko w obrębie jednej Sorting Layer – warstwa ma zawsze pierwszeństwo.",
                    "Obiekt złożony z kilku sprite'ów (np. postać z częściami) sortuje się jako całość z komponentem Sorting Group.",
                    "Pozycja Z ma znaczenie tylko wtedy, gdy warstwa i order są równe (i tryb sortowania używa odległości).",
                },
                exercise = "Dodaj <b>Moje_drzewo</b> do ogrodu: sprite Drzewo (pivot u podstawy), Sorting Layer = Obiekty, Sprite Sort Point = Pivot.",
                exerciseObject = "Moje_drzewo",
                solutionObject = "Drzewo_1",
                exerciseSpot = new Vector3(7f, -1f, 0f),
            },

            // ------------------------------------------------------------------ 04
            new Lesson
            {
                scene = "04_Kamera_i_Pixels_Per_Unit",
                title = "04. Kamera ortograficzna i Pixels Per Unit",
                summary =
                    "<b>Orthographic Size</b> = połowa wysokości widoku w jednostkach świata (Size 6 → widać 12 j w pionie).\n" +
                    "<b>Pixels Per Unit</b> (import tekstury) – ile pikseli obrazka to 1 jednostka (1 j = 1 m dla fizyki).\n" +
                    "Piksele ekranu na jednostkę = wysokość ekranu / (2·Size). Grafika pikselowa jest równa, gdy to / PPU jest liczbą całkowitą, " +
                    "a tekstura ma <b>Filter Mode = Point</b> i Compression = None.\n" +
                    "Zasada: jeden PPU dla wszystkich grafik gry – wtedy rozmiary i fizyka są spójne.",
                sceneHint = "<b>Spacja</b> – Size „pixel perfect” dla bieżącego PPU",
                controls = "<b>A / D</b> – wybór parametru   <b>W / S</b> – zmiana",
                code =
                    "cam.orthographic = true;\n" +
                    "cam.orthographicSize = 6f;          // połowa wysokości widoku [j]\n\n" +
                    "float pxPerUnit = Screen.height / (2f * cam.orthographicSize);\n" +
                    "float pxPerTexel = pxPerUnit / ppu;  // całkowite = ostre piksele\n" +
                    "cam.orthographicSize = Screen.height / (2f * k * ppu); // k = 1, 2, 3…\n\n" +
                    "// sprite z kodu: ten sam obrazek, inny rozmiar w świecie\n" +
                    "Sprite.Create(tex, new Rect(0, 0, 16, 16), new Vector2(0.5f, 0f), ppu);",
                steps = new[]
                {
                    "Zaznacz Main Camera: Projection = <b>Orthographic</b>, Size = 6. W oknie Game ustaw rozdzielczość 1920×1080 i obserwuj, ile kratek (1 j) mieści się w pionie.",
                    "W Project zaznacz <b>Grafika/Piksel/Ludek_16px</b>: Texture Type = Sprite, <b>Pixels Per Unit = 16</b>, <b>Filter Mode = Point (no filter)</b>, Compression = None. Apply.",
                    "Zmień Filter Mode na Bilinear i porównaj ludka w oknie Game – krawędzie pikseli się rozmywają.",
                    "Zmień Pixels Per Unit na 8 – ludek jest dwa razy większy (16 px / 8 = 2 j). Przywróć 16.",
                    "Play: parametrem zmieniaj Size – przy wartościach ułamkowych piksele ludka mają różne szerokości. Spacja dobiera Size tak, by skala była całkowita.",
                    "Dla gier pikselowych istnieje komponent <b>Pixel Perfect Camera</b> (URP) – liczy Size automatycznie i przyciąga sprite'y do siatki pikseli.",
                    "Ćwiczenie: „Utwórz obiekt ćwiczenia” → <b>Moj_piksel</b>: Sprite Renderer z Ludek_16px (PPU 16, Filter Mode Point). Sprawdź.",
                },
                hints = new[]
                {
                    "Szerokość widoku = 2 · Size · aspect (np. 16:9 → Size 6 daje 21,3 j szerokości).",
                    "PPU nie zmienia jakości obrazka, tylko jego rozmiar w świecie. Za mały PPU = ogromne sprite'y i ciężka fizyka (masa, prędkości).",
                    "Compression psuje grafikę pikselową (artefakty) – dla małych obrazków ustaw None.",
                },
                exercise = "Utwórz <b>Moj_piksel</b> ze spritem Ludek_16px zaimportowanym z PPU = 16 i Filter Mode = Point.",
                exerciseObject = "Moj_piksel",
                solutionObject = "Ludek_pikselowy",
                exerciseSpot = new Vector3(5f, -2f, 0f),
            },

            // ------------------------------------------------------------------ 05
            new Lesson
            {
                scene = "05_Animacja_klatkowa",
                title = "05. Animacja poklatkowa (frame-by-frame)",
                summary =
                    "Animacja poklatkowa = szybka podmiana sprite'ów (jak w kreskówce).\n" +
                    "1) Arkusz (sprite sheet) importujemy z <b>Sprite Mode = Multiple</b> i tniemy w Sprite Editor (Slice → Grid By Cell Size).\n" +
                    "2) Zaznaczone klatki przeciągnięte do sceny tworzą obiekt, <b>Animation Clip</b> i <b>Animator Controller</b>.\n" +
                    "3) Klip ma krzywą <b>Sprite Renderer.Sprite</b> z kluczami co 1/Samples s; <b>Loop Time</b> – zapętlenie.\n" +
                    "Ostatnia postać animuje się w kodzie (SpriteFrameAnimator) – ten sam mechanizm bez Animatora.",
                sceneHint = "<b>Spacja</b> – pauza / wznowienie",
                controls = "<b>A / D</b> – wybór parametru   <b>W / S</b> – zmiana",
                code =
                    "// animacja w kodzie – podmiana sprite'a co 1/fps sekundy\n" +
                    "time += Time.deltaTime;\n" +
                    "int frame = (int)(time * fps) % frames.Length;\n" +
                    "sr.sprite = frames[frame];\n\n" +
                    "// Animator: szybkość wszystkich klipów\n" +
                    "animator.speed = 0.5f;",
                steps = new[]
                {
                    "W Project zaznacz <b>Grafika/Arkusze/PlayerWalk</b> (oryginalny arkusz z prezentacji). Texture Type = Sprite, <b>Sprite Mode = Multiple</b>, Pixels Per Unit = 256. Apply.",
                    "Otwórz <b>Sprite Editor</b> → Slice → Type: <b>Grid By Cell Size</b>, Pixel Size 400 × 400 → Slice → Apply. Pod arkuszem w Project pojawią się klatki PlayerWalk_0…_2 (pusty kwadrat jest pomijany – opcja Keep Empty Rects wyłączona).",
                    "Zaznacz klatki PlayerWalk_0…_2 (Shift) i przeciągnij je razem do sceny. Unity zapyta o nazwę klipu – zapisz jako <b>Moje/Moj_walk.anim</b>. Powstanie obiekt z Animatorem i kontrolerem.",
                    "Zmień nazwę obiektu na <b>Moj_animowany</b>. Otwórz Window → Animation → <b>Animation</b> (Ctrl+6): klucze sprite'ów na osi czasu, pole <b>Samples</b> (klatki na sekundę) – ustaw 10.",
                    "Zaznacz plik klipu: Loop Time ✓ (domyślnie włączone dla klipów z przeciągniętych klatek).",
                    "Play – porównaj z postaciami w scenie (klipy Gracz_Idle, Gracz_Walk, Gracz_Jump, Gracz_Fall w Animacje/).",
                    "Kliknij „Sprawdź” – sprawdzany jest Animator z kontrolerem i klip z krzywą Sprite.",
                },
                hints = new[]
                {
                    "Grid By Cell Count (2 × 2) daje te same klatki co Grid By Cell Size 400 × 400 dla arkusza 800 × 800.",
                    "Pivot klatek ustaw wspólny (np. Bottom albo Custom) – inaczej postać „skacze” między klatkami.",
                    "Więcej klatek ≠ lepiej: animacje 2D często mają 6–12 klatek na sekundę.",
                },
                exercise = "Potnij arkusz PlayerWalk w Sprite Editor i zrób z klatek animowany obiekt <b>Moj_animowany</b> (Animator + klip z krzywą Sprite).",
                exerciseObject = "Moj_animowany",
                solutionObject = "Animator_Walk",
                exerciseSpot = new Vector3(6f, -4f, 0f),
            },

            // ------------------------------------------------------------------ 06
            new Lesson
            {
                scene = "06_Rigidbody2D",
                title = "06. Rigidbody 2D: Static, Kinematic, Dynamic",
                summary =
                    "Fizyka 2D w Unity (Box2D) działa w płaszczyźnie XY. <b>Rigidbody 2D</b> – Body Type:\n" +
                    "• <b>Dynamic</b> – grawitacja, siły, zderzenia (skrzynie, postać),\n" +
                    "• <b>Kinematic</b> – ruch tylko z kodu (MovePosition), nie reaguje na siły, popycha ciała Dynamic (ruchome platformy),\n" +
                    "• <b>Static</b> – nieruchome (podłoże; collider bez Rigidbody2D też jest statyczny).\n" +
                    "Ważne pola: Mass, Linear Damping, Gravity Scale, <b>Collision Detection</b> (Discrete / Continuous), <b>Interpolate</b>, Constraints.",
                sceneHint = "<b>Spacja</b> – skrzynie   <b>LPM</b> – pocisk w cienką ścianę",
                controls = "<b>A / D</b> – wybór parametru   <b>W / S</b> – zmiana",
                code =
                    "rb.bodyType = RigidbodyType2D.Dynamic;\n" +
                    "rb.gravityScale = 1f;          // mnożnik Physics2D.gravity (0, -9,81)\n" +
                    "rb.linearDamping = 0.5f;       // tłumienie ruchu\n" +
                    "rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; // szybkie obiekty\n" +
                    "rb.interpolation = RigidbodyInterpolation2D.Interpolate;  // płynny ruch między krokami\n\n" +
                    "// Kinematic – ruch w FixedUpdate\n" +
                    "kinematicRb.MovePosition(target);",
                steps = new[]
                {
                    "Zaznacz <b>Blok_Dynamic</b>, <b>Platforma_Kinematic</b>, <b>Blok_Static</b> – porównaj Body Type w Rigidbody 2D.",
                    "Play, Spacja: skrzynie spadają. Kinematic platforma unosi skrzynie, ale sama nie spada pod ich ciężarem.",
                    "Zmieniaj Gravity Scale i Linear Damping (parametry) – działa na skrzynie już w scenie.",
                    "LPM wystrzeliwuje pocisk 60 j/s w ścianę grubości 0,1 j. Ustaw Collision Detection = Discrete i prędkość 120+ – pocisk przelatuje (tunelowanie). Continuous – zawsze trafia.",
                    "Edit → Project Settings → <b>Physics 2D</b>: Gravity (0, -9,81), Simulation Mode = Fixed Update; Edit → Project Settings → Time: Fixed Timestep 0,02 s (50 Hz).",
                    "Ćwiczenie: „Utwórz obiekt ćwiczenia” → <b>Moj_pocisk</b>: Sprite Renderer (Ksztalty/Kolo, skala 0,2), Rigidbody 2D (Dynamic, Collision Detection = Continuous, Interpolate = Interpolate), Circle Collider 2D.",
                    "Kliknij „Sprawdź”.",
                },
                hints = new[]
                {
                    "Ciała, które długo się nie ruszają, „zasypiają” (Sleeping Mode) – fizyka ich nie liczy, dopóki coś ich nie trąci.",
                    "Nie przesuwaj ciała Dynamic przez transform.position – omija to fizykę (przenikanie). Używaj prędkości, sił albo MovePosition.",
                    "Interpolate wygładza ruch obiektów śledzonych kamerą (fizyka 50 Hz, ekran np. 144 Hz).",
                },
                exercise = "Zbuduj <b>Moj_pocisk</b>: Dynamic Rigidbody 2D z Collision Detection = Continuous i Interpolate oraz Circle Collider 2D.",
                exerciseObject = "Moj_pocisk",
                solutionObject = "Wzor_pocisku",
                exerciseSpot = new Vector3(-2f, 3f, 0f),
            },

            // ------------------------------------------------------------------ 07
            new Lesson
            {
                scene = "07_Collidery_i_materialy",
                title = "07. Collidery 2D i materiały fizyczne",
                summary =
                    "Kształt kolizji określa <b>Collider 2D</b>: Box, Circle, Capsule, Polygon (z obrysu sprite'a), Edge (łamana), " +
                    "Composite (łączy kilka) i Tilemap Collider 2D.\n" +
                    "<b>Physics Material 2D</b>: <b>Friction</b> (tarcie) i <b>Bounciness</b> (sprężystość 0–1). " +
                    "Przypisuje się go do collidera lub do Rigidbody 2D (wtedy dotyczy wszystkich jego colliderów).\n" +
                    "Pochylnie: Lód, Zwykły, Guma. Obrysy colliderów rysuje skrypt w oknie Game.",
                sceneHint = "<b>Spacja</b> – zrzuć bryły",
                controls = "<b>A / D</b> – wybór parametru   <b>W / S</b> – zmiana",
                code =
                    "var mat = new PhysicsMaterial2D(\"Guma\");\n" +
                    "mat.friction = 0.4f;\n" +
                    "mat.bounciness = 0.85f;\n" +
                    "GetComponent<Collider2D>().sharedMaterial = mat;\n\n" +
                    "// zmiana wartości materiału w trakcie gry – przypisz ponownie\n" +
                    "col.sharedMaterial = col.sharedMaterial;",
                steps = new[]
                {
                    "Zaznacz bryły-wzorce w <b>Wzorce</b>: każda ma inny collider (Box, Circle, Capsule, Polygon). W Scene zielone obrysy to collidery.",
                    "Zaznacz <b>Podloze</b> – Edge Collider 2D: „Edit Collider” pozwala przesuwać punkty łamanej.",
                    "Project: + → 2D → <b>Physics Material 2D</b> – utwórz materiał <b>Moja_guma</b> w Moje/: Friction 0,4, Bounciness 0,9.",
                    "Zaznacz Data/Materialy_fizyczne: Lod (Friction 0,02), Zwykly (0,4), Guma (Bounciness 0,85).",
                    "Play: Spacja zrzuca bryły na każdą pochylnię. Koła toczą się, kwadraty zsuwają (lód) lub zatrzymują (tarcie).",
                    "Ćwiczenie: „Utwórz obiekt ćwiczenia” → <b>Moja_pilka</b>: Sprite Renderer (Kolo), Rigidbody 2D (Dynamic), Circle Collider 2D z materiałem Moja_guma (Bounciness ≥ 0,7).",
                    "Kliknij „Sprawdź”, potem Play – piłka powinna wyraźnie się odbijać.",
                },
                hints = new[]
                {
                    "Polygon Collider 2D dodany do obiektu ze sprite'em sam tworzy obrys z kształtu obrazka (Physics Shape w Sprite Editor).",
                    "Każdy collider to koszt – złożone poligony zastąp kilkoma prostymi kształtami.",
                    "Postać gracza zwykle ma materiał bez tarcia (Friction 0) – inaczej „przykleja się” do ścian przy skoku.",
                },
                exercise = "Zrób odbijającą się <b>Moja_pilka</b>: Circle Collider 2D z własnym Physics Material 2D (Bounciness ≥ 0,7) i Dynamic Rigidbody 2D.",
                exerciseObject = "Moja_pilka",
                solutionObject = "Wzor_kolo",
                exerciseSpot = new Vector3(0f, 3.5f, 0f),
            },

            // ------------------------------------------------------------------ 08
            new Lesson
            {
                scene = "08_Wyzwalacze_i_warstwy",
                title = "08. Kolizje, wyzwalacze (trigger), warstwy i zapytania",
                summary =
                    "Collider z <b>Is Trigger</b> nie blokuje ruchu – zgłasza <b>OnTriggerEnter2D / Stay2D / Exit2D</b> (monety, strefy).\n" +
                    "Zwykłe zderzenie zgłasza <b>OnCollisionEnter2D</b> (Collision2D: prędkość względna, punkty kontaktu).\n" +
                    "Zdarzenia wymagają Rigidbody 2D na co najmniej jednym z obiektów.\n" +
                    "<b>Warstwy</b> (Layer) i macierz kolizji (Physics 2D > Layer Collision Matrix) decydują, co z czym koliduje.\n" +
                    "Zapytania: <b>Physics2D.Raycast</b>, <b>OverlapCircle</b>, BoxCast – „co jest przede mną / wokół mnie”.",
                sceneHint = "monety i strefa – wyzwalacze, skrzynie – kolizje, bloki „Duchy” – warstwa Duchy",
                controls = WalkShift,
                spaceIsGameplay = true,
                code =
                    "void OnTriggerEnter2D(Collider2D other) {\n" +
                    "    if (other.CompareTag(\"Player\")) { score++; Destroy(gameObject); }\n" +
                    "}\n" +
                    "void OnCollisionEnter2D(Collision2D c) {\n" +
                    "    Debug.Log(c.relativeVelocity.magnitude);\n" +
                    "}\n\n" +
                    "Physics2D.IgnoreLayerCollision(graczLayer, duchyLayer, true);\n" +
                    "RaycastHit2D hit = Physics2D.Raycast(origin, Vector2.right, 6f, mask);\n" +
                    "if (hit.collider != null) Debug.Log(hit.distance);",
                steps = new[]
                {
                    "Zaznacz monetę: Circle Collider 2D z <b>Is Trigger ✓</b>, Layer = Znajdzki, skrypt Coin2D z metodą OnTriggerEnter2D.",
                    "Zaznacz Gracz: Layer = <b>Gracz</b>. Edit → Project Settings → Tags and Layers: warstwy 6–10 (Gracz, Teren, Przeciwnicy, Znajdzki, Duchy).",
                    "Edit → Project Settings → <b>Physics 2D</b> → Layer Collision Matrix: odznacz przecięcie Gracz × Duchy – gracz przenika bloki Duchy (w grze robi to skrypt, parametr pozwala to przełączyć).",
                    "Play: wejdź w żółtą strefę – dziennik pokazuje Enter/Exit; uderz skrzynię – OnCollisionEnter2D z prędkością i normalną.",
                    "Czerwona linia to Raycast przed postacią, okrąg – OverlapCircle zliczający monety (tylko warstwa Znajdzki).",
                    "Ćwiczenie: „Utwórz obiekt ćwiczenia” → <b>Moja_moneta</b>: Sprite Renderer (Obiekty/Moneta_0), Circle Collider 2D z Is Trigger, Layer = Znajdzki, skrypt Coin2D.",
                    "Kliknij „Sprawdź”, potem Play i zbierz własną monetę.",
                },
                hints = new[]
                {
                    "OnTrigger…2D / OnCollision…2D (z „2D” w nazwie!) – wersje bez „2D” dotyczą fizyki 3D i w 2D się nie wywołają.",
                    "Wyzwalacz bez Rigidbody2D wykrywa tylko obiekty, które mają Rigidbody2D (np. gracza).",
                    "LayerMask w kodzie: 1 << numerWarstwy; LayerMask.GetMask(\"Teren\", \"Przeciwnicy\").",
                },
                exercise = "Dodaj <b>Moja_moneta</b>: wyzwalacz (Is Trigger) na warstwie Znajdzki ze skryptem reagującym na OnTriggerEnter2D (np. Coin2D).",
                exerciseObject = "Moja_moneta",
                solutionObject = "Moneta_1",
                exerciseSpot = new Vector3(1.5f, -2.5f, 0f),
            },

            // ------------------------------------------------------------------ 09
            new Lesson
            {
                scene = "09_Ruch_postaci",
                title = "09. Sterowanie postacią – case_2d i poprawki",
                summary =
                    "Postać: Sprite Renderer + <b>Rigidbody 2D</b> (Dynamic, Freeze Rotation Z) + <b>Capsule Collider 2D</b> (materiał bez tarcia) + skrypt.\n" +
                    "Wejście (Input System) czytamy w Update, fizykę zmieniamy w <b>FixedUpdate</b>.\n" +
                    "Kod z case_2d używał <b>AddForce</b> – postać się rozpędza i ślizga, a skok działał też w powietrzu (brak sprawdzania podłoża).\n" +
                    "Poprawki: prędkość ustawiana wprost (linearVelocityX), sprawdzanie podłoża (OverlapBox pod stopami), skok o zadanej wysokości v = √(2·g·h).",
                sceneHint = "porównaj sposoby ruchu parametrem „Sposób ruchu”",
                controls = WalkShift,
                spaceIsGameplay = true,
                code =
                    "void Update() {\n" +
                    "    moveX = moveAction.ReadValue<Vector2>().x;\n" +
                    "    if (jumpAction.WasPressedThisFrame()) jumpPressed = true;\n" +
                    "}\n" +
                    "void FixedUpdate() {\n" +
                    "    bool grounded = Physics2D.OverlapBox(feet, new Vector2(0.45f, 0.12f), 0, groundMask);\n" +
                    "    rb.linearVelocityX = moveX * speed;\n" +
                    "    if (jumpPressed && grounded)\n" +
                    "        rb.linearVelocityY = Mathf.Sqrt(2f * g * jumpHeight);\n" +
                    "    jumpPressed = false;\n" +
                    "    sprite.flipX = moveX < 0;\n" +
                    "}",
                steps = new[]
                {
                    "Zaznacz <b>Gracz</b> i przejrzyj komponenty od góry: Sprite Renderer (Sorting Layer Postacie), Rigidbody 2D (Gravity Scale 3, Collision Detection Continuous, Interpolate, Freeze Rotation Z), Capsule Collider 2D (materiał Bez_tarcia), PlayerController2D.",
                    "Play. Parametrem „Sposób ruchu” wybierz <b>AddForce (jak w case_2d)</b> i wyłącz „Sprawdzanie podłoża” – postać przyspiesza powoli, ślizga się i skacze w powietrzu bez końca.",
                    "Włącz sprawdzanie podłoża – skok tylko z ziemi. Przełącz na <b>linearVelocity</b> – natychmiastowy start i stop.",
                    "Ćwiczenie: „Utwórz obiekt ćwiczenia” → <b>Moj_gracz</b>. Sprite Renderer: sprite Gracz_stoi_0, Sorting Layer = Postacie.",
                    "Add Component → Rigidbody 2D: Gravity Scale 3, Constraints → <b>Freeze Rotation Z ✓</b>.",
                    "Add Component → Capsule Collider 2D: Size (0,5; 1,15), Offset (0; 0,6), Material = Data/Materialy_fizyczne/Bez_tarcia. Layer obiektu = Gracz.",
                    "Add Component → PlayerController2D (Ground Mask: Default, Teren, Przeciwnicy). Sprawdź, potem wyłącz zwykłego Gracza i zagraj własnym.",
                },
                hints = new[]
                {
                    "W case_2d wejście przychodziło przez komponent Player Input (Behavior = Send Messages) do metod OnMove(InputValue) i OnJump(InputValue). Tu akcje czytamy bezpośrednio z InputSystem.actions.",
                    "Bez Freeze Rotation Z postać przewraca się na krawędziach (kapsuła się toczy).",
                    "velocity z Unity 2022 nazywa się w Unity 6 linearVelocity (stara nazwa jest przestarzała).",
                },
                exercise = "Złóż od zera <b>Moj_gracz</b>: Sprite Renderer, Dynamic Rigidbody 2D z Freeze Rotation Z, Capsule Collider 2D bez tarcia, warstwa Gracz i PlayerController2D.",
                exerciseObject = "Moj_gracz",
                solutionObject = "Gracz",
                exerciseSpot = new Vector3(-3f, -2f, 0f),
            },

            // ------------------------------------------------------------------ 10
            new Lesson
            {
                scene = "10_Wyczucie_skoku",
                title = "10. Wyczucie skoku: coyote time, bufor, zmienna wysokość",
                summary =
                    "Sterowanie „dobrze się czuje”, gdy gra wybacza drobne spóźnienia gracza:\n" +
                    "• <b>Coyote time</b> – skok możliwy jeszcze ~0,1 s po zejściu z krawędzi,\n" +
                    "• <b>bufor skoku</b> – Spacja wciśnięta ~0,1 s przed lądowaniem wykona skok po dotknięciu ziemi,\n" +
                    "• <b>zmienna wysokość</b> – puszczenie Spacji w trakcie wznoszenia ucina prędkość (niski skok),\n" +
                    "• <b>szybsze opadanie</b> – większa grawitacja przy spadaniu (mniej „księżycowy” skok),\n" +
                    "• <b>podwójny skok</b> – licznik skoków zerowany po lądowaniu.\n" +
                    "Ślad pokazuje tor lotu postaci.",
                sceneHint = "przepaści i półki – sprawdź, kiedy skok się udaje",
                controls = WalkShift,
                spaceIsGameplay = true,
                code =
                    "if (grounded) lastGroundedTime = Time.time;\n" +
                    "if (jumpPressed) lastJumpPressedTime = Time.time;\n\n" +
                    "bool buffered = Time.time - lastJumpPressedTime <= jumpBuffer;\n" +
                    "bool coyote   = Time.time - lastGroundedTime   <= coyoteTime;\n" +
                    "if (buffered && (grounded || coyote)) Jump();\n\n" +
                    "if (rb.linearVelocityY < 0) rb.gravityScale = baseGravity * fallMultiplier;\n" +
                    "else if (!jumpHeld && rising) rb.linearVelocityY *= 0.45f; // krótki skok",
                steps = new[]
                {
                    "Play z wyłączonym coyote time (Shift + W/S): zejdź z półki i spróbuj skoczyć tuż po – skok się nie udaje.",
                    "Włącz coyote time 0,10 s – ten sam ruch działa. Dziennik pisze „skok w coyote time (0,06 s …)”.",
                    "Bufor: przy wyłączonym wciśnij Spację tuż przed lądowaniem – nic się nie dzieje. Z buforem – skok wykonuje się po dotknięciu ziemi.",
                    "Zmienna wysokość: stuknij Spację krótko i przytrzymaj długo – porównaj ślady.",
                    "Zmień mnożnik grawitacji przy opadaniu 1,0 → 2,5 i obserwuj kształt toru (wznoszenie bez zmian, opadanie szybsze).",
                    "Ćwiczenie: „Utwórz obiekt ćwiczenia” → <b>Moj_gracz</b> (zbuduj jak w scenie 09 albo skopiuj Gracza Ctrl+D i zmień nazwę). W PlayerController2D ustaw Coyote Time > 0, Jump Buffer > 0, Variable Jump ✓, Fall Gravity Multiplier > 1.",
                    "Kliknij „Sprawdź”.",
                },
                hints = new[]
                {
                    "Te same techniki opisuje wiele poradników „game feel”: zwykle 0,08–0,15 s dla coyote time i bufora.",
                    "Coyote time nie może pozwalać na drugi skok w powietrzu – licz skoki od ostatniego lądowania.",
                    "Wysokość skoku przy zmiennym skoku zależy od tego, jak długo trzymasz klawisz – maksimum to jumpHeight.",
                },
                exercise = "Skonfiguruj <b>Moj_gracz</b> z coyote time, buforem skoku, zmienną wysokością skoku i szybszym opadaniem.",
                exerciseObject = "Moj_gracz",
                solutionObject = "Gracz",
                exerciseSpot = new Vector3(-6f, -2f, 0f),
            },

            // ------------------------------------------------------------------ 11
            new Lesson
            {
                scene = "11_Animator_postaci",
                title = "11. Animator postaci: Idle, Walk, Jump, Fall",
                summary =
                    "<b>Animator Controller</b> to maszyna stanów: każdy stan odtwarza klip, przejścia (Transitions) zależą od parametrów.\n" +
                    "Parametry (jak w case_2d): <b>isMoving</b> (Bool), <b>vspeed</b> (Float – prędkość pionowa), <b>jump</b> (Trigger) + <b>grounded</b> (Bool).\n" +
                    "Skrypt postaci ustawia parametry: SetBool, SetFloat, SetTrigger.\n" +
                    "Przejścia w grach 2D: <b>Has Exit Time = wył.</b>, <b>Transition Duration = 0</b> (sprite'ów się nie miesza).",
                sceneHint = "obserwuj stan i parametry Animatora w panelu",
                controls = WalkShift,
                spaceIsGameplay = true,
                code =
                    "anim.SetBool(\"isMoving\", moveX != 0);\n" +
                    "anim.SetFloat(\"vspeed\", rb.linearVelocityY);\n" +
                    "anim.SetBool(\"grounded\", grounded);\n" +
                    "if (jumped) anim.SetTrigger(\"jump\");\n\n" +
                    "// przejścia (Animator):\n" +
                    "// Idle → Walk: isMoving == true     Walk → Idle: isMoving == false\n" +
                    "// Any State → Jump: jump            Jump → Fall: vspeed < 0\n" +
                    "// Fall → Idle: grounded == true",
                steps = new[]
                {
                    "Zaznacz Gracz i otwórz Window → Animation → <b>Animator</b>. W Play widać aktywny stan (niebieski pasek postępu).",
                    "Zakładka <b>Parameters</b>: isMoving, vspeed, grounded, jump. Kliknij przejście (strzałkę) Idle → Walk: Conditions isMoving = true, Has Exit Time ✗, Transition Duration 0.",
                    "Ćwiczenie: Project → + → <b>Animator Controller</b> w Moje/ → nazwa Moj_gracz. Otwórz go w Animatorze.",
                    "Przeciągnij klipy z Animacje/: Gracz_Idle (pierwszy = stan domyślny, pomarańczowy), Gracz_Walk, Gracz_Jump, Gracz_Fall.",
                    "Parameters → +: Bool isMoving, Float vspeed, Bool grounded, Trigger jump.",
                    "Przejścia (PPM na stanie → Make Transition): Idle↔Walk (isMoving), Any State → Jump (jump), Jump → Fall (vspeed Less 0), Fall → Idle (grounded true), Idle → Fall i Walk → Fall (grounded false, vspeed Less -1). Wszędzie Has Exit Time ✗, Duration 0.",
                    "„Utwórz obiekt ćwiczenia” → <b>Moj_gracz</b> (kopia Gracza: Ctrl+D) i w Animator → Controller wstaw Moj_gracz. Sprawdź i zagraj.",
                },
                hints = new[]
                {
                    "Trigger „zużywa się” po jednym przejściu – idealny do jednorazowych zdarzeń (skok, atak).",
                    "Any State → Jump: odznacz „Can Transition To Self”, inaczej trigger może restartować stan.",
                    "Nazwy parametrów w kodzie muszą być identyczne jak w Animatorze (wielkość liter!).",
                },
                exercise = "Zbuduj własny Animator Controller z 4 stanami i parametrami isMoving, vspeed, grounded, jump; podepnij go do <b>Moj_gracz</b>.",
                exerciseObject = "Moj_gracz",
                solutionObject = "Gracz",
                exerciseSpot = new Vector3(-4f, -2f, 0f),
            },

            // ------------------------------------------------------------------ 12
            new Lesson
            {
                scene = "12_Tilemap",
                title = "12. Tilemap – poziom z kafelków",
                summary =
                    "<b>Grid</b> (siatka komórek) → <b>Tilemap</b> (kafelki w komórkach) + <b>Tilemap Renderer</b>.\n" +
                    "Kafelki maluje się w oknie <b>Tile Palette</b> (pakiet 2D Tilemap Editor) – przeciągnięcie sprite'ów tworzy zasoby Tile.\n" +
                    "Kolizje: <b>Tilemap Collider 2D</b> (kwadrat na kafelek) + <b>Composite Collider 2D</b> (Composite Operation = Merge – jeden obrys) " +
                    "i Rigidbody 2D Static.\n" +
                    "Kładki: osobna Tilemapa z <b>Platform Effector 2D</b> (Used By Effector ✓) – kolizja tylko od góry.\n" +
                    "W kodzie: Grid.WorldToCell, Tilemap.SetTile / GetTile / HasTile.",
                sceneHint = "<b>LPM</b> – postaw kafelek   <b>PPM</b> – usuń   <b>↓ + Spacja</b> – zeskok z kładki",
                controls = WalkShift,
                spaceIsGameplay = true,
                code =
                    "Vector3 mouse = cam.ScreenToWorldPoint(pointer);\n" +
                    "Vector3Int cell = grid.WorldToCell(mouse);\n" +
                    "tilemap.SetTile(cell, grassTile);   // null = usuń\n" +
                    "TileBase t = tilemap.GetTile(cell);\n\n" +
                    "// kolizje: jeden obrys zamiast setek kwadratów\n" +
                    "tilemapCollider.compositeOperation = Collider2D.CompositeOperation.Merge;\n" +
                    "// + CompositeCollider2D i Rigidbody2D (Static) na tym samym obiekcie",
                steps = new[]
                {
                    "Hierarchy: + → 2D Object → <b>Tilemap → Rectangular</b> – powstaje Grid z dzieckiem Tilemap. Zmień nazwę Tilemap na <b>Moja_tilemapa</b>.",
                    "Window → 2D → <b>Tile Palette</b> → Create New Palette (Moje/Moja_paleta). Przeciągnij do palety sprite'y Teren/Kafelek_trawa, Kafelek_ziemia, Kafelek_kamien – Unity zapyta, gdzie zapisać zasoby Tile.",
                    "W palecie wybierz pędzel (B), kafelek i maluj w scenie (Active Tilemap = Moja_tilemapa). Gumka – D, wypełnianie – G, prostokąt – U.",
                    "Na Moja_tilemapa: Add Component → <b>Tilemap Collider 2D</b>, ustaw <b>Composite Operation = Merge</b>.",
                    "Add Component → <b>Composite Collider 2D</b> (doda Rigidbody 2D) → w Rigidbody 2D ustaw <b>Body Type = Static</b>.",
                    "Zobacz w scenie zielony obrys – jeden kształt zamiast kwadratu na kafelek. Play: parametr „Kolizje terenu” pokazuje różnicę liczby kształtów.",
                    "Pomaluj co najmniej 10 kafelków i kliknij „Sprawdź”.",
                },
                hints = new[]
                {
                    "Kafelki z kolizją Sprite/Grid ustawia się w zasobie Tile (Collider Type). Tła nie potrzebują kolizji – zrób dla nich osobną Tilemapę bez collidera.",
                    "Rule Tile i Animated Tile (automatyczny dobór kafelka do sąsiadów, animacje) są w pakiecie 2D Tilemap Extras.",
                    "Grid ma też układ izometryczny i heksagonalny (Hierarchy: 2D Object → Tilemap → Isometric / Hexagonal).",
                },
                exercise = "Zbuduj <b>Moja_tilemapa</b> (≥ 10 kafelków) z Tilemap Collider 2D (Composite Operation = Merge), Composite Collider 2D i Static Rigidbody 2D.",
                exerciseObject = "Moja_tilemapa",
                solutionObject = "Teren",
                exerciseSpot = new Vector3(0f, 0f, 0f),
            },

            // ------------------------------------------------------------------ 13
            new Lesson
            {
                scene = "13_Kamera_i_paralaksa",
                title = "13. Kamera podążająca i paralaksa",
                summary =
                    "Kamera 2D zwykle podąża za postacią z: <b>wygładzaniem</b> (SmoothDamp), <b>strefą martwą</b> (dead zone – małe ruchy nie przesuwają kamery), " +
                    "<b>wyprzedzaniem</b> (więcej widać w kierunku ruchu) i <b>granicami poziomu</b>.\n" +
                    "W dużych projektach robi to pakiet Cinemachine (Position Composer, Confiner 2D) – tu prosty skrypt bez dodatków.\n" +
                    "<b>Paralaksa</b>: warstwy tła przesuwają się wolniej niż kamera – pozycja = start + przesunięcie_kamery × factor.",
                sceneHint = "idź w prawo – poziom ma 80 jednostek",
                controls = WalkShift,
                spaceIsGameplay = true,
                code =
                    "void LateUpdate() {   // po ruchu postaci\n" +
                    "    Vector3 goal = target.position + offset;\n" +
                    "    goal.x = Mathf.Clamp(goal.x, minX, maxX);\n" +
                    "    transform.position = Vector3.SmoothDamp(\n" +
                    "        transform.position, goal, ref vel, smoothTime);\n" +
                    "}\n\n" +
                    "// paralaksa (warstwa tła)\n" +
                    "Vector3 d = cam.position - camStart;\n" +
                    "transform.position = start + new Vector3(d.x * factorX, d.y * factorY, 0);",
                steps = new[]
                {
                    "Zaznacz Main Camera – skrypt <b>CameraFollow2D</b>: Target = Gracz, Smooth Time, Dead Zone, Look Ahead, Bounds (żółty i niebieski prostokąt w Scene).",
                    "Zaznacz warstwy w <b>Tlo</b>: Niebo (factor 1 – stoi względem kamery), Chmury 0,9, Gory 0,7, Wzgorza 0,45; teren ma 0 (zwykły obiekt).",
                    "Każda warstwa ma trzy kopie sprite'a obok siebie – skrypt przesuwa je o szerokość, gdy kamera odjedzie (nieskończone tło).",
                    "Play: zmieniaj parametry kamery i wyłącz paralaksę – tło staje się „płaskie”.",
                    "Ćwiczenie: „Utwórz obiekt ćwiczenia” → <b>Moje_tlo</b>: Sprite Renderer z Tlo/Wzgorza (Sorting Layer = Tlo, Order 5), skrypt Parallax2D z Factor X = 0,3.",
                    "Pole Cam w Parallax2D – przeciągnij Main Camera (albo zostaw puste – weźmie Camera.main).",
                    "Kliknij „Sprawdź” i zagraj – Twoje wzgórza przesuwają się wolniej niż teren.",
                },
                hints = new[]
                {
                    "Kamera w LateUpdate – inaczej może poruszać się przed postacią i obraz drga.",
                    "Postać z Interpolate + kamera w LateUpdate = płynny obraz przy dowolnej liczbie FPS.",
                    "factor bliski 1 = daleko (porusza się razem z kamerą), bliski 0 = blisko (jak teren).",
                },
                exercise = "Dodaj warstwę tła <b>Moje_tlo</b> ze skryptem Parallax2D (0 < Factor X < 1).",
                exerciseObject = "Moje_tlo",
                solutionObject = "Wzgorza",
                exerciseSpot = new Vector3(0f, -1f, 0f),
            },

            // ------------------------------------------------------------------ 14
            new Lesson
            {
                scene = "14_Przeciwnicy_i_pulapki",
                title = "14. Przeciwnicy, pułapki i życia",
                summary =
                    "Typowe elementy platformówki:\n" +
                    "• <b>przeciwnik patrolujący</b> – Raycast w dół przed nim wykrywa krawędź, Raycast w przód – ścianę; zawraca,\n" +
                    "• <b>skok na głowę</b> – kontakt od góry pokonuje przeciwnika i odbija postać, z boku – obrażenia,\n" +
                    "• <b>kolce</b>, <b>trampolina</b>, <b>ruchoma platforma</b> (Kinematic + MovePosition),\n" +
                    "• <b>życia</b> z chwilową nietykalnością, odrzut, <b>punkty kontrolne</b> i odrodzenie po upadku.",
                sceneHint = "skocz na przeciwnika, omiń kolce, użyj trampoliny",
                controls = WalkShift,
                spaceIsGameplay = true,
                code =
                    "// patrol – zawróć na krawędzi lub przy ścianie\n" +
                    "bool edge = !Physics2D.Raycast(frontFoot, Vector2.down, 0.5f, ground);\n" +
                    "bool wall = Physics2D.Raycast(front, Vector2.right * dir, 0.3f, ground);\n" +
                    "if (edge || wall) dir = -dir;\n" +
                    "rb.linearVelocityX = dir * speed;\n\n" +
                    "void OnCollisionEnter2D(Collision2D c) {\n" +
                    "    bool fromAbove = c.collider.bounds.min.y > col.bounds.center.y;\n" +
                    "    if (fromAbove) { player.Bounce(11f); Die(); }\n" +
                    "    else player.Damage(1, transform.position);\n" +
                    "}",
                steps = new[]
                {
                    "Zaznacz przeciwnika: Rigidbody 2D (Dynamic, Freeze Rotation), Capsule Collider 2D, Layer = Przeciwnicy, PatrolEnemy2D (Speed, Probe Ahead/Down, Ground Mask), SpriteFrameAnimator (2 klatki).",
                    "Play z widocznymi promieniami – na krawędzi platformy promień w dół robi się czerwony i przeciwnik zawraca.",
                    "Zaznacz <b>Kolce</b>: Box Collider 2D + Hazard2D. <b>Trampolina</b>: JumpPad2D (Launch Speed). <b>Platforma_ruchoma</b>: Rigidbody 2D Kinematic + MovingPlatform2D.",
                    "Zaznacz flagę <b>Checkpoint</b>: Box Collider 2D (Is Trigger) + Checkpoint2D. Spadnij w przepaść – odradzasz się przy ostatniej fladze.",
                    "Ćwiczenie: „Utwórz obiekt ćwiczenia” → <b>Moj_przeciwnik</b>: Sprite Renderer (Obiekty/Przeciwnik_0, Sorting Layer Postacie), Rigidbody 2D (Freeze Rotation Z), Capsule Collider 2D (Direction Horizontal), Layer = Przeciwnicy.",
                    "Add Component → PatrolEnemy2D, Ground Mask = Teren + Default. Postaw go na platformie.",
                    "Kliknij „Sprawdź” i zagraj.",
                },
                hints = new[]
                {
                    "Promień „w dół” startuje przed przeciwnikiem – tuż za krawędzią collidera w kierunku ruchu.",
                    "Maska promieni nie może zawierać warstwy samego przeciwnika – inaczej trafi we własny collider.",
                    "Nietykalność po trafieniu (miganie) chroni przed utratą kilku żyć w jednej chwili.",
                },
                exercise = "Dodaj <b>Moj_przeciwnik</b> patrolujący platformę: Rigidbody 2D, Collider 2D, warstwa Przeciwnicy i PatrolEnemy2D.",
                exerciseObject = "Moj_przeciwnik",
                solutionObject = "Przeciwnik_1",
                exerciseSpot = new Vector3(14f, 0.5f, 0f),
            },

            // ------------------------------------------------------------------ 15
            new Lesson
            {
                scene = "15_Mini_gra",
                title = "15. Mini-gra: wszystko razem",
                summary =
                    "Kompletny poziom platformówki: Tilemapa, postać z Animatorem i „wyczuciem” skoku, kamera z paralaksą, " +
                    "monety, przeciwnicy, kolce, trampoliny, ruchome platformy, punkty kontrolne, życia, czas i meta.\n" +
                    "Pętla rozgrywki: <b>zbieraj monety → omijaj zagrożenia → dojdź do mety</b>.\n" +
                    "Stan gry (monety, punkty, życia, czas) trzyma GameSession2D; interfejs to Canvas z tekstem u góry ekranu.",
                sceneHint = "zbierz monety i dojdź do mety (flaga po prawej)",
                controls = Walk + "   <b>↓ + Spacja</b> – zeskok z kładki",
                spaceIsGameplay = true,
                code =
                    "public static void AddCoins(int n) {\n" +
                    "    Instance.Coins += n;\n" +
                    "    Instance.Score += n * 10;\n" +
                    "}\n" +
                    "public static void Win() {\n" +
                    "    Instance.Finished = true;\n" +
                    "    endPanel.SetActive(true);   // ekran końca poziomu\n" +
                    "}\n" +
                    "// ponowne wczytanie sceny:\n" +
                    "SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);",
                steps = new[]
                {
                    "Zagraj i ukończ poziom. Przytrzymaj E, aby zacząć od nowa.",
                    "Przejrzyj Hierarchy: Grid (Teren, Kladki, Lod), Gracz, Kamera z CameraFollow2D, Tlo (paralaksa), Monety, Przeciwnicy, Pulapki, Meta, UI_Gra.",
                    "Zaznacz <b>GameSession</b>: referencje do tekstu HUD i panelu końca gry.",
                    "Zrób z monety <b>prefab</b>: przeciągnij Moneta_1 z Hierarchy do folderu Moje/ w Project. Teraz możesz stawiać kolejne monety przeciągając prefab do sceny.",
                    "Dodaj trzy monety z prefabu w trudno dostępnych miejscach i sprawdź licznik „Monety x/y” (liczy obiekty Coin2D na starcie).",
                    "Ćwiczenie: „Utwórz obiekt ćwiczenia” → <b>Moja_meta</b>: Sprite Renderer (Obiekty/Meta_0), Box Collider 2D z Is Trigger, skrypt GoalFlag2D. Postaw ją wcześniej na trasie.",
                    "Kliknij „Sprawdź” i zagraj – poziom kończy się na Twojej mecie.",
                },
                hints = new[]
                {
                    "Prefab = szablon obiektu; zmiany w prefabie przenoszą się na wszystkie jego wystąpienia w scenach.",
                    "Kolejne poziomy: osobne sceny dodane w File → Build Profiles (Scene List) i SceneManager.LoadScene.",
                    "Zapis rekordu (najlepszy czas) – PlayerPrefs albo serializacja do JSON (wykład 6).",
                },
                exercise = "Dodaj własną metę <b>Moja_meta</b> (wyzwalacz + GoalFlag2D) i kilka monet z prefabu.",
                exerciseObject = "Moja_meta",
                solutionObject = "Meta",
                exerciseSpot = new Vector3(20f, 0f, 0f),
            },
        };

        public static int IndexOf(string sceneName)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].scene == sceneName) return i;
            return -1;
        }

        public static Lesson Find(string sceneName)
        {
            int i = IndexOf(sceneName);
            return i >= 0 ? All[i] : null;
        }
    }
}
