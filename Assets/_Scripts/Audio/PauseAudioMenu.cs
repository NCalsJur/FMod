using FMOD.Studio;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace PruebaSonido.Audio
{
    // Leemos Esc antes del jugador para que la pausa bloquee la entrada de ese fotograma.
    [DefaultExecutionOrder(-150)]
    [DisallowMultipleComponent]
    public sealed class PauseAudioMenu : MonoBehaviour
    {
        [System.Serializable]
        private sealed class Row
        {
            public AudioLevels.Channel channel;
            public Slider slider;
            public TMP_Text percentage;

            public void Initialize()
            {
                int value = AudioLevels.Load(channel);
                slider.SetValueWithoutNotify(value);
                percentage.text = value + "%";
                slider.onValueChanged.AddListener(Change);
            }

            private void Change(float value)
            {
                int percent = Mathf.RoundToInt(value);
                AudioLevels.Set(channel, percent);
                percentage.text = percent + "%";
            }
        }

        [SerializeField] private GameObject overlay;
        [SerializeField] private Canvas hud;
        [SerializeField] private Row[] rows;
        [SerializeField] private Button reset;
        [SerializeField] private Button resume;

        private EventInstance snapshot;
        private GameObject previousSelection;
        private float previousScale;
        private bool hudWasEnabled, resumeRequested;
        public bool IsOpen { get; private set; }

        private bool HasValidControls()
        {
            if (!overlay || !hud || !resume || !reset || rows == null || rows.Length != 4) return false;
            foreach (var row in rows)
                if (row == null || !row.slider || !row.percentage) return false;
            return true;
        }

        private void Awake()
        {
            if (!HasValidControls())
            {
                Debug.LogError("Check PauseAudioMenu references.", this);
                enabled = false;
                return;
            }

            overlay.SetActive(false);
            foreach (var row in rows) row.Initialize();
            reset.onClick.AddListener(ResetLevels);
            resume.onClick.AddListener(RequestResume);
        }

        private void Update()
        {
            if (Keyboard.current == null || !Keyboard.current.escapeKey.wasPressedThisFrame) return;
            if (IsOpen) RequestResume();
            else Open();
        }

        public void Open()
        {
            if (IsOpen || !isActiveAndEnabled) return;
            IsOpen = true;
            previousScale = Time.timeScale;
            Time.timeScale = 0f;
            hudWasEnabled = hud.enabled;
            hud.enabled = false;
            overlay.SetActive(true);
            FocusFirstSlider();
            snapshot = GameAudio.Start(GameAudio.Events.pause);
            GameAudio.PlayOneShot(GameAudio.Events.openMenu, default);
        }

        private void FocusFirstSlider()
        {
            var events = EventSystem.current;
            if (!events) return;
            previousSelection = events.currentSelectedGameObject;
            events.SetSelectedGameObject(rows[0].slider.gameObject);
        }

        public void ResetLevels()
        {
            foreach (var row in rows) row.slider.value = AudioLevels.MaxPercent;
        }

        public void RequestResume() => resumeRequested = IsOpen;

        private void LateUpdate()
        {
            // Al cerrar después de procesar la interfaz, el clic en Continuar no lanza un ataque.
            if (resumeRequested) Close(true);
        }

        private void Close(bool playSound)
        {
            if (!IsOpen) return;
            IsOpen = resumeRequested = false;
            Time.timeScale = previousScale;
            if (hud) hud.enabled = hudWasEnabled;
            if (overlay) overlay.SetActive(false);
            if (EventSystem.current) EventSystem.current.SetSelectedGameObject(previousSelection);
            GameAudio.Stop(ref snapshot, playSound);
            if (playSound) GameAudio.PlayOneShot(GameAudio.Events.closeMenu, default);
            AudioLevels.Save();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused && IsOpen) AudioLevels.Save();
        }

        private void OnDisable() => Close(false);
    }
}
