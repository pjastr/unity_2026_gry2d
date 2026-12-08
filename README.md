# Podstawy gier 2D w Unity – sceny i przewodnik

Projekt Unity **6.3 LTS (6000.3.24f1)** do wykładu 9 „Podstawy tworzenia gier 2D w Unity”. Rozszerza materiał z prezentacji *2D a 3D* (widoki w grach, różnice 2D/3D) i case_2d (postać z patyczaka, Rigidbody 2D, Animator) o kolejne elementy gry 2D: sprite'y, kolejność rysowania, kamerę i PPU, animację poklatkową, fizykę 2D, sterowanie, Tilemapy, kamerę z paralaksą, przeciwników i kompletną mini-grę.

- **15 scen** (`01_…` – `15_…`), każda pokazuje jedno zagadnienie i działa w trybie **Play**,
- okno **Przewodnik krok po kroku** – jak zrobić to samo ręcznie w edytorze, ćwiczenie i **automatyczne sprawdzenie**,
- grafika postaci i trawy pochodzi z prezentacji (folder „sprity do prez 2d”), pozostałe grafiki są dorysowane w tym samym stylu,
- Render pipeline: **URP** (Universal Renderer), sprite'y z materiałem *Sprites-Default*,
- Pakiety: Input System, uGUI, **2D Sprite** (Sprite Editor) i **2D Tilemap Editor** (Tile Palette) – oba są częścią edytora (pakiety „core”, bez pobierania); moduły silnika Physics 2D i Tilemap.

---

## 1. Szybki start

1. Otwórz projekt w Unity Hub (wersja **6000.3.24f1**) albo uruchom `Narzedzia/Otworz_projekt_w_Unity.bat`.
2. Pytanie „Wygenerować teraz 15 scen?” – **Generuj** (import grafik i sceny, ok. 1 minuty). Otworzy się scena 01 i okno **Przewodnik**.
3. **Play**. Klawisze **1 / 2** – poprzednia / następna scena, **C** – opis, **przytrzymaj E** – od nowa.

> Jeżeli klawisze nie działają – **Gry 2D → Napraw ustawienia projektu** i uruchom ponownie edytor.

### Build Windows (opcjonalnie)
`Narzedzia/Generuj_sceny_i_zbuduj_Windows.bat` (edytor z tym projektem zamknięty) → `Builds/Windows/Gry2DDemo.exe`.

---

## 2. Menu „Gry 2D”

| Polecenie | Działanie |
|---|---|
| **Przewodnik krok po kroku** | opis lekcji, kod, instrukcja w edytorze, ćwiczenie ze sprawdzaniem, podpowiedzi |
| **Generuj wszystkie sceny** | import grafik (Sprite, PPU, pivot), kafelki, materiały fizyczne, animacje, 15 scen, Build Settings |
| **Panel scen** | Otwórz / ▶ (otwórz i Play) / ↻ (wygeneruj jedną scenę) |
| **Napraw ustawienia projektu** | Input System, Project-wide Actions, warstwy (Layers 6–10) i Sorting Layers, tryb 2D edytora |

---

## 3. Sterowanie

| Klawisz | Działanie |
|---|---|
| **A / D** (strzałki) | ruch postaci |
| **Spacja** | skok (krótkie naciśnięcie – niższy skok) |
| **↓ + Spacja** | zeskok z kładki jednokierunkowej |
| **Shift + A / D** | wybór parametru sceny (w scenach z postacią) |
| **Shift + W / S** | zmiana wartości parametru |
| **A / D / W / S** | parametry w scenach bez postaci (02, 04, 05, 06, 07) |
| **LPM / PPM** | akcje sceny (opis na pasku u dołu) |
| **C** – opis, **przytrzymaj E** – reset, **1 / 2** – sceny, **Esc** – wyjście (build) | |

---

## 4. Sceny

| Scena | Zagadnienie | Ćwiczenie (Przewodnik) |
|---|---|---|
| 01_Widoki_2D_i_2_5D | widok z boku, z góry, 2,5D (kamera perspektywiczna, warstwy na różnych Z) | Moj_gracz_z_gory |
| 02_Sprite_Renderer | Sprite, Color, Flip, Draw Mode: Simple / Sliced (9-slice) / Tiled | Moj_panel |
| 03_Kolejnosc_rysowania | Sorting Layer, Order in Layer, sortowanie po osi Y, Sprite Sort Point | Moje_drzewo |
| 04_Kamera_i_Pixels_Per_Unit | Orthographic Size, PPU, Filter Mode, „pixel perfect” | Moj_piksel |
| 05_Animacja_klatkowa | klipy z krzywą Sprite, Animator.speed, animacja w kodzie | Moj_animowany (Sprite Editor → Slice) |
| 06_Rigidbody2D | Static / Kinematic / Dynamic, masa, tłumienie, Discrete vs Continuous (tunelowanie) | Moj_pocisk |
| 07_Collidery_i_materialy | Box, Circle, Capsule, Polygon, Edge; Physics Material 2D | Moja_pilka |
| 08_Wyzwalacze_i_warstwy | OnTrigger…2D, OnCollision…2D, warstwy i macierz kolizji, Raycast, OverlapCircle | Moja_moneta |
| 09_Ruch_postaci | kod z case_2d (AddForce) kontra linearVelocity, sprawdzanie podłoża, v = √(2gh) | Moj_gracz |
| 10_Wyczucie_skoku | coyote time, bufor skoku, zmienna wysokość, szybsze opadanie, podwójny skok | Moj_gracz |
| 11_Animator_postaci | Idle / Walk / Jump / Fall, parametry isMoving, vspeed, grounded, jump | Moj_gracz (własny kontroler) |
| 12_Tilemap | Grid, Tilemap, Tile Palette, Tilemap Collider 2D + Composite, kładki (Platform Effector 2D), lód; SetTile myszą | Moja_tilemapa |
| 13_Kamera_i_paralaksa | podążanie, strefa martwa, wyprzedzanie, granice, paralaksa warstw tła | Moje_tlo |
| 14_Przeciwnicy_i_pulapki | patrol z Raycast, skok na głowę, kolce, trampolina, ruchoma platforma, checkpointy, życia | Moj_przeciwnik |
| 15_Mini_gra | kompletny poziom: monety, przeciwnicy, czas, życia, meta, ekran końca | Moja_meta |

Ćwiczenia: w Przewodniku **Utwórz obiekt ćwiczenia** → dodaj komponenty według instrukcji → **Sprawdź** (lista warunków ✔/✘). **Pokaż wzór w scenie** zaznacza gotowy obiekt do porównania. Ponowne wygenerowanie sceny usuwa ręczne zmiany w tej scenie – własne zasoby trzymaj w `Assets/Gry2D/Moje`.

---

## 5. Struktura

```
Assets/Gry2D/
  Grafika/            PNG: Postac (klatki patyczaka), Arkusze (oryginalne arkusze z prezentacji – do cięcia w Sprite Editor),
                      Teren, Obiekty, Ksztalty, Z_gory, Tlo, Piksel
  Animacje/           klipy (Gracz_Idle/Walk/Jump/Fall…) i Gracz.controller – tworzone przez generator
  Data/               Kafelki (Tile), Materialy_fizyczne (Physics Material 2D)
  Scripts/Core/       Lessons.cs (treść kursu), HUD, wejście, parametry, etykiety
  Scripts/Gra/        PlayerController2D, TopDownController2D, CameraFollow2D, Parallax2D, SpriteFrameAnimator,
                      Coin2D, PatrolEnemy2D, Hazard2D, JumpPad2D, MovingPlatform2D, Checkpoint2D, GoalFlag2D,
                      PlayerHealth2D, GameSession2D, Warstwy
  Scripts/Demo/       skrypty scen (parametry na żywo), ColliderOutline2D (obrysy colliderów w oknie Game)
  Editor/             generator scen, AssetFactory, Przewodnik (GuideWindow), LessonChecks
  Moje/               miejsce na własne zasoby
```

Warstwy fizyki: **6 Gracz, 7 Teren, 8 Przeciwnicy, 9 Znajdzki, 10 Duchy**. Warstwy sortowania: **Tlo, Default, Teren, Obiekty, Postacie, Pierwszy_plan**.
