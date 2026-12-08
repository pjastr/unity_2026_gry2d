using UnityEngine;
using UnityEngine.UI;

namespace Gry2D
{
    /// <summary>
    /// Stan rozgrywki jednego poziomu: monety, punkty, życia, czas, wygrana / przegrana.
    /// Interfejs (UI) – tekst u góry ekranu i panel końca gry – tworzy generator scen.
    /// Pozostałe skrypty wołają metody statyczne (AddCoins, Win…) – działają też, gdy sesji w scenie nie ma.
    /// </summary>
    public class GameSession2D : MonoBehaviour
    {
        public static GameSession2D Instance { get; private set; }

        public Text hudText;
        public GameObject endPanel;
        public Text endText;
        public bool showTimer = true;

        public int Coins { get; private set; }
        public int CoinsTotal { get; private set; }
        public int Score { get; private set; }
        public float ElapsedTime { get; private set; }
        public bool Finished { get; private set; }

        int m_Lives = -1, m_MaxLives = 3;

        void Awake()
        {
            Instance = this;
            if (endPanel != null) endPanel.SetActive(false);
        }

        void Start()
        {
            CoinsTotal = FindObjectsByType<Coin2D>(FindObjectsSortMode.None).Length;
            var hp = FindAnyObjectByType<PlayerHealth2D>();
            if (hp != null) { m_Lives = hp.Lives; m_MaxLives = hp.maxLives; }
            Refresh();
        }

        void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        void Update()
        {
            if (!Finished) ElapsedTime += Time.deltaTime;
            Refresh();
        }

        void Refresh()
        {
            if (hudText == null) return;
            string hearts = m_Lives >= 0 ? $"   Życia: <b>{m_Lives}/{m_MaxLives}</b>" : "";
            string time = showTimer ? $"   Czas: {ElapsedTime:0.0} s" : "";
            hudText.text = $"Monety: <b>{Coins}/{CoinsTotal}</b>   Punkty: <b>{Score}</b>{hearts}{time}";
        }

        public static void AddCoins(int n)
        {
            if (Instance == null) return;
            Instance.Coins += n;
            Instance.Score += n * 10;
        }

        public static void AddScore(int n)
        {
            if (Instance != null) Instance.Score += n * 10;
        }

        public static void LivesChanged(int lives, int max)
        {
            if (Instance == null) return;
            Instance.m_Lives = lives;
            Instance.m_MaxLives = max;
        }

        public static void Win()
        {
            if (Instance == null || Instance.Finished) { DemoHud.Log("Meta!"); return; }
            Instance.End($"<b>Poziom ukończony!</b>\nMonety: {Instance.Coins}/{Instance.CoinsTotal}   Punkty: {Instance.Score}   Czas: {Instance.ElapsedTime:0.0} s\n\n<size=20>przytrzymaj E – zagraj ponownie   2 – następna scena</size>");
        }

        public static void Lose()
        {
            if (Instance == null) { DemoHud.Log("Koniec żyć"); return; }
            Instance.End("<b>Koniec gry</b>\nSkończyły się życia.\n\n<size=20>przytrzymaj E – od nowa</size>");
        }

        void End(string text)
        {
            Finished = true;
            if (endPanel != null) endPanel.SetActive(true);
            if (endText != null) endText.text = text;
            foreach (var pc in FindObjectsByType<PlayerController2D>(FindObjectsSortMode.None))
                pc.inputEnabled = false;
        }
    }
}
