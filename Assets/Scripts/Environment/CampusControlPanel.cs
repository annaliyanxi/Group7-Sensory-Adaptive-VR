using UnityEngine;
using UnityEngine.Events;
#if UNITY_EDITOR
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Simulation;
#endif
using UnityEngine.UI;
using TMPro;
using UnityEngine.XR.Interaction.Toolkit.UI;

namespace Group7.Environment
{
    [RequireComponent(typeof(CampusConfiguration))]
    public sealed class CampusControlPanel : MonoBehaviour
    {
        [SerializeField] Transform entrance;
        [SerializeField] Vector3 offset = new Vector3(.86f, 1.58f, 2.15f);
        CampusConfiguration config;
        RectTransform root;
        [SerializeField] TMP_FontAsset font;
        TextMeshProUGUI lightValue, audioValue, muteLabel, status;
        readonly TextMeshProUGUI[] presets = new TextMeshProUGUI[3];
        static readonly Color Ink = new Color32(18, 41, 52, 255);
        static readonly Color Slate = new Color32(42, 69, 81, 255);
        static readonly Color Mint = new Color32(126, 228, 198, 255);

        void Start()
        {
            config = GetComponent<CampusConfiguration>();
            if (!entrance || !config.IsReady || !Camera.main)
            {
                Debug.LogWarning("Campus panel needs entrance, configuration and MainCamera.", this);
                enabled = false;
                return;
            }
            root = Place(transform, "Campus Controls", 0, 0, 720);
            root.position = entrance.TransformPoint(offset);
            root.rotation = Quaternion.LookRotation(entrance.TransformDirection(new Vector3(offset.x, 0, offset.z)));
            root.localScale = Vector3.one * .00166f;
            root.sizeDelta = new Vector2(720, 584);
            var canvas = root.gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.WorldSpace;
            canvas.worldCamera = Camera.main;
            root.gameObject.AddComponent<GraphicRaycaster>();
            root.gameObject.AddComponent<TrackedDeviceGraphicRaycaster>();
            var background = root.gameObject.AddComponent<Image>();
            background.color = Ink;
            background.raycastTarget = false;
            Label(root, "Environment", -125, 231, 400, 49, TextAlignmentOptions.Left);
            status = Label(root, "", 175, 231, 300, 28, TextAlignmentOptions.Right);
            status.color = Mint;
            for (int i = 0; i < 3; i++)
            {
                int level = i;
                presets[i] = Control(((EnvironmentComplexity)i).ToString(), (i - 1) * 222, 137, 206,
                    () => config.SetEnvironmentComplexity(level));
            }
            lightValue = Row("Lighting", 37, step => config.SetLightingIntensity(config.LightingTarget + step));
            audioValue = Row("Ambience", -55, step => config.SetAmbientVolume(config.GetAmbientVolume() + step));
            muteLabel = Control("Mute", -222, -168, 206, () => config.SetMuted(!config.IsMuted));
            Control("Use preset", 0, -168, 206, config.ClearOverrides);
            Control("Reset", 222, -168, 206, config.ResetEnvironment);
            Label(root, "Use preset clears overrides", 0, -244, 680, 28).color = Mint;
            Refresh();
        }

        TextMeshProUGUI Row(string title, int y, UnityAction<float> change)
        {
            Label(root, title, -217, y, 216, 35, TextAlignmentOptions.Left);
            Control(title + " down", 1, y, 105, () => change(-.1f)).text = "-";
            Control(title + " up", 272, y, 105, () => change(.1f)).text = "+";
            return Label(root, "", 137, y, 156, 36);
        }

        RectTransform Place(Transform parent, string title, int x, int y, int width)
        {
            var rect = new GameObject(title, typeof(RectTransform)).GetComponent<RectTransform>();
            rect.SetParent(parent, false);
            rect.sizeDelta = new Vector2(width, 76);
            rect.anchoredPosition = new Vector2(x, y);
            return rect;
        }

        TextMeshProUGUI Label(RectTransform parent, string title, int x, int y, int width, int size,
            TextAlignmentOptions align = TextAlignmentOptions.Center)
        {
            var label = Place(parent, "Label " + title, x, y, width).gameObject.AddComponent<TextMeshProUGUI>();
            if (font) label.font = font;
            label.enableWordWrapping = false;
            label.fontSize = size;
            label.alignment = align;
            label.raycastTarget = false;
            label.text = title;
            return label;
        }

        TextMeshProUGUI Control(string title, int x, int y, int width, UnityAction click)
        {
            var rect = Place(root, title, x, y, width);
            var image = rect.gameObject.AddComponent<Image>();
            image.color = Slate;
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            var colors = button.colors;
            colors.highlightedColor = new Color(.76f, 1f, .96f);
            colors.pressedColor = Color.gray;
            button.colors = colors;
            button.onClick.AddListener(click);
            return Label(rect, title, 0, 0, width, 33);
        }

        int lastLight = -1, lastVolume = -1, lastLevel = -1;
        void LateUpdate()
        {
            if (root && config.IsReady) Refresh();
        }

        void Refresh()
        {
            int level = config.GetEnvironmentComplexity();
            if (lastLevel != level)
            {
                for (int i = 0; i < presets.Length; i++)
                {
                    presets[i].transform.parent.GetComponent<Image>().color = i == level ? Mint : Slate;
                    presets[i].color = i == level ? Ink : Color.white;
                }
                lastLevel = level;
            }
            int light = Mathf.RoundToInt(config.LightingTarget * 100);
            int volume = Mathf.RoundToInt(config.GetAmbientVolume() * 100);
            if (lastLight != light) lightValue.text = (lastLight = light) + "%";
            if (lastVolume != volume) audioValue.text = (lastVolume = volume) + "%";
            muteLabel.text = config.IsMuted ? "Unmute" : "Mute";
            status.text = config.IsMuted ? "MUTED" :
                config.LightingOverridden || config.VolumeOverridden ? "OVERRIDE" : "PRESET";
        }

#if UNITY_EDITOR
        XRDeviceSimulator simulator;
        Vector4 sensitivity;
        bool pointerMode;

        void Update()
        {
            if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
                SetPointerMode(!pointerMode);
        }

        public void SetPointerMode(bool active)
        {
            if (pointerMode == active) return;
            if (active)
            {
                simulator = FindObjectOfType<XRDeviceSimulator>();
                if (!simulator) return;
                sensitivity = new Vector4(simulator.mouseXRotateSensitivity, simulator.mouseYRotateSensitivity,
                    simulator.mouseXTranslateSensitivity, simulator.mouseYTranslateSensitivity);
            }
            pointerMode = active;
            if (!simulator) return;
            var values = active ? Vector4.zero : sensitivity;
            simulator.mouseXRotateSensitivity = values.x;
            simulator.mouseYRotateSensitivity = values.y;
            simulator.mouseXTranslateSensitivity = values.z;
            simulator.mouseYTranslateSensitivity = values.w;
            Debug.Log(active ? "Panel pointer enabled. Press P to resume mouse look." : "Mouse look restored.");
        }
#endif

        void OnDisable()
        {
#if UNITY_EDITOR
            SetPointerMode(false);
#endif
            if (root) root.gameObject.SetActive(false);
        }
        void OnEnable() { if (root) root.gameObject.SetActive(true); }
    }
}
