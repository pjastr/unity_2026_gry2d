using UnityEngine;

namespace Gry2D
{
    /// <summary>
    /// Scena 01: widoki w grach – 2D z boku (side-scrolling), 2D z góry (top-down) i 2,5D.
    /// LPM przełącza widok. W trybie 2,5D rozgrywka pozostaje dwuwymiarowa (X, Y),
    /// ale kamera jest perspektywiczna, a warstwy tła leżą na różnych głębokościach Z – paralaksa „za darmo”.
    /// </summary>
    public class ViewModesDemo : DemoActionBase
    {
        public GameObject sideWorld;
        public GameObject topWorld;
        public PlayerController2D sidePlayer;
        public TopDownController2D topPlayer;
        public Camera cam;
        public float orthoSize = 6f;
        public float perspectiveFov = 40f;
        public float perspectiveDistance = 16f;

        static readonly string[] k_Names = { "2D – widok z boku (side-scrolling)", "2D – widok z góry (top-down)", "2,5D – świat 2D, kamera perspektywiczna" };
        int m_Mode;
        ParamPanel m_Params;

        void Start()
        {
            m_Params = new ParamPanel { requireShift = true };
            m_Params.AddOptions("Widok", () => m_Mode, SetMode, k_Names);
            SetMode(0);
        }

        public override void OnSecondaryAction() => SetMode((m_Mode + 1) % 3);

        void SetMode(int mode)
        {
            m_Mode = mode;
            bool top = mode == 1;
            sideWorld.SetActive(!top);
            topWorld.SetActive(top);
            cam.orthographic = mode != 2;
            cam.orthographicSize = orthoSize;
            cam.fieldOfView = perspectiveFov;
            var follow = cam.GetComponent<CameraFollow2D>();
            follow.target = top ? topPlayer.transform : sidePlayer.transform;
            follow.useBounds = mode == 0;
            var p = cam.transform.position;
            p.z = mode == 2 ? -perspectiveDistance : -10f;
            cam.transform.position = p;
            follow.SnapToTarget();
            DemoHud.Log("Widok: " + k_Names[mode]);
        }

        void Update()
        {
            m_Params.Update();
            string dof;
            if (m_Mode == 0)
                dof = "Ruch: oś X (lewo / prawo) + oś Y tylko przez skok i grawitację.\nKamera Orthographic – brak perspektywy, rozmiar obiektu nie zależy od odległości.";
            else if (m_Mode == 1)
                dof = "Ruch: osie X i Y w 8 kierunkach, grawitacja wyłączona (Rigidbody2D.gravityScale = 0).\nGłębię udaje kolejność rysowania (obiekty niżej na ekranie są bliżej).";
            else
                dof = "Rozgrywka nadal w osiach X i Y, ale kamera Perspective (FOV " + perspectiveFov + "°).\nWarstwy tła leżą dalej w osi Z – przesuwają się wolniej (paralaksa bez skryptu).";
            DemoHud.SetStatus("1", m_Params.Describe() + "\n" + dof +
                              $"\n\nKamera: {(cam.orthographic ? $"Orthographic, Size = {cam.orthographicSize:0.0}" : $"Perspective, FOV = {cam.fieldOfView:0}°")}, z = {cam.transform.position.z:0}");
        }
    }
}
