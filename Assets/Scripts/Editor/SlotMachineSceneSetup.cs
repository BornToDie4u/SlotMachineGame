#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using SlotMachine.Audio;
using SlotMachine.Core;
using SlotMachine.Data;
using SlotMachine.Reels;
using SlotMachine.UI;

namespace SlotMachine.EditorTools
{
    /// <summary>
    /// One-click Editor utility to wire imported sprites into SymbolData ScriptableObjects,
    /// create the ReelSymbolView prefab, and assemble a playable 3-reel Slot Machine scene.
    /// Run via: Tools -> Slot Machine -> Build Complete Scene & Assets
    /// </summary>
    public static class SlotMachineSceneSetup
    {
        private const string DataFolder = "Assets/Data";
        private const string SymbolsDataFolder = "Assets/Data/Symbols";
        private const string PrefabsFolder = "Assets/Prefabs";
        private const string ScenesFolder = "Assets/Scenes";

        [MenuItem("Tools/Slot Machine/Build Complete Scene & Assets")]
        public static void BuildCompleteSceneAndAssets()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorUtility.DisplayDialog("Exit Play Mode", "Please stop Play mode before running Build Complete Scene & Assets.", "OK");
                return;
            }

            EnsureFolder(DataFolder);
            EnsureFolder(SymbolsDataFolder);
            EnsureFolder(PrefabsFolder);
            EnsureFolder(ScenesFolder);

            // 1. Ensure imported PNGs are configured as Sprites
            Sprite sevenSprite = LoadAsSprite("Assets/UI/Symbols/slot-symbol1.png");
            Sprite cherrySprite = LoadAsSprite("Assets/UI/Symbols/slot-symbol2.png");
            Sprite bellSprite = LoadAsSprite("Assets/UI/Symbols/slot-symbol3.png");
            Sprite barSprite = LoadAsSprite("Assets/UI/Symbols/slot-symbol4.png");
            Sprite bgSprite = LoadAsSprite("Assets/UI/Frame/bg_gradient.png");
            Sprite frameSprite = LoadAsSprite("Assets/UI/Frame/slot-machine1.png");
            Sprite glowSprite = LoadAsSprite("Assets/UI/Effects/SoftGlow.png");
            Sprite popupSprite = LoadAsSprite("Assets/UI/Frame/popup.png");
            Sprite hudPanelSprite = LoadAsSprite("Assets/UI/Frame/CasinoHudPanel.png", new Vector4(24f, 24f, 24f, 24f));
            Sprite spinBtnSprite = LoadAsSprite("Assets/UI/Buttons/CasinoSpinBtn.png", new Vector4(32f, 32f, 32f, 32f));
            Sprite secondaryBtnSprite = LoadAsSprite("Assets/UI/Buttons/CasinoSecondaryBtn.png", new Vector4(28f, 28f, 28f, 28f));

            // 2. Create SymbolData assets
            var symbols = new List<SymbolData>
            {
                CreateOrUpdateSymbol("Cherry", "cherry", "Cherry", SymbolCategory.Standard, cherrySprite, 35, 3, new Color(1f, 0.35f, 0.35f)),
                CreateOrUpdateSymbol("Bell", "bell", "Golden Bell", SymbolCategory.Standard, bellSprite, 25, 5, new Color(1f, 0.85f, 0.25f)),
                CreateOrUpdateSymbol("TripleBar", "bar", "Triple BAR", SymbolCategory.Standard, barSprite, 18, 10, new Color(0.6f, 0.85f, 1f)),
                CreateOrUpdateSymbol("Seven", "seven", "Lucky 7", SymbolCategory.BonusScatter, sevenSprite, 10, 25, new Color(1f, 0.5f, 0.1f))
            };

            // 3. Create SlotMachineConfig
            CreateOrUpdateConfig(symbols);

            // 4. Create ReelSymbolView prefab
            CreateOrUpdateSymbolPrefab(cherrySprite);
            AssetDatabase.SaveAssets();

            // 5. Build MainSlotScene
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            SlotMachineConfig config = AssetDatabase.LoadAssetAtPath<SlotMachineConfig>($"{DataFolder}/SlotMachineConfig.asset");
            GameObject symbolPrefabGo = AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabsFolder}/ReelSymbolView.prefab");
            BuildSceneHierarchy(config, symbolPrefabGo, bgSprite, frameSprite, glowSprite, popupSprite, hudPanelSprite, spinBtnSprite, secondaryBtnSprite);

            string scenePath = $"{ScenesFolder}/MainSlotScene.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log($"[SlotMachineSceneSetup] Successfully built assets, prefab, and scene at {scenePath}!");
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            string parent = Path.GetDirectoryName(path)?.Replace("\\", "/");
            string name = Path.GetFileName(path);
            if (!string.IsNullOrEmpty(parent) && !string.IsNullOrEmpty(name))
            {
                EnsureFolder(parent);
                AssetDatabase.CreateFolder(parent, name);
            }
        }

        private static Sprite LoadAsSprite(string assetPath, Vector4? border = null)
        {
            if (AssetImporter.GetAtPath(assetPath) is TextureImporter importer)
            {
                bool dirty = false;
                if (importer.textureType != TextureImporterType.Sprite)
                {
                    importer.textureType = TextureImporterType.Sprite;
                    importer.spriteImportMode = SpriteImportMode.Single;
                    dirty = true;
                }
                if (border.HasValue && importer.spriteBorder != border.Value)
                {
                    importer.spriteBorder = border.Value;
                    dirty = true;
                }
                if (dirty) importer.SaveAndReimport();
            }
            return AssetDatabase.LoadAssetAtPath<Sprite>(assetPath);
        }

        private static SymbolData CreateOrUpdateSymbol(
            string assetName,
            string id,
            string displayName,
            SymbolCategory category,
            Sprite sprite,
            int weight,
            int multiplier,
            Color highlightColor)
        {
            string path = $"{SymbolsDataFolder}/{assetName}.asset";
            SymbolData data = AssetDatabase.LoadAssetAtPath<SymbolData>(path);
            if (data == null)
            {
                data = ScriptableObject.CreateInstance<SymbolData>();
                AssetDatabase.CreateAsset(data, path);
            }

            var so = new SerializedObject(data);
            so.FindProperty("symbolId").stringValue = id;
            so.FindProperty("displayName").stringValue = displayName;
            so.FindProperty("category").enumValueIndex = (int)category;
            so.FindProperty("sprite").objectReferenceValue = sprite;
            so.FindProperty("weight").intValue = weight;
            so.FindProperty("payoutMultiplier").intValue = multiplier;
            so.FindProperty("highlightColor").colorValue = highlightColor;
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(data);
            return data;
        }

        private static SlotMachineConfig CreateOrUpdateConfig(List<SymbolData> symbols)
        {
            string path = $"{DataFolder}/SlotMachineConfig.asset";
            SlotMachineConfig config = AssetDatabase.LoadAssetAtPath<SlotMachineConfig>(path);
            if (config == null)
            {
                config = ScriptableObject.CreateInstance<SlotMachineConfig>();
                AssetDatabase.CreateAsset(config, path);
            }

            var so = new SerializedObject(config);
            var symbolsProp = so.FindProperty("symbols");
            symbolsProp.arraySize = symbols.Count;
            for (int i = 0; i < symbols.Count; i++)
            {
                symbolsProp.GetArrayElementAtIndex(i).objectReferenceValue = symbols[i];
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorUtility.SetDirty(config);
            return config;
        }

        private static ReelSymbolView CreateOrUpdateSymbolPrefab(Sprite defaultSprite)
        {
            string prefabPath = $"{PrefabsFolder}/ReelSymbolView.prefab";
            var root = new GameObject("ReelSymbolView", typeof(RectTransform), typeof(Image), typeof(ReelSymbolView));
            var rt = root.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(100f, 100f);

            var img = root.GetComponent<Image>();
            img.sprite = defaultSprite;
            img.preserveAspect = true;

            var view = root.GetComponent<ReelSymbolView>();
            var so = new SerializedObject(view);
            so.FindProperty("iconImage").objectReferenceValue = img;
            so.ApplyModifiedPropertiesWithoutUndo();

            GameObject savedPrefab = PrefabUtility.SaveAsPrefabAsset(root, prefabPath);
            Object.DestroyImmediate(root);
            return savedPrefab.GetComponent<ReelSymbolView>();
        }

        private static void BuildSceneHierarchy(
            SlotMachineConfig config,
            GameObject symbolPrefabGo,
            Sprite bgSprite,
            Sprite frameSprite,
            Sprite glowSprite,
            Sprite popupSprite,
            Sprite hudPanelSprite,
            Sprite spinBtnSprite,
            Sprite secondaryBtnSprite)
        {
            // Canvas
            var canvasGo = new GameObject("SlotCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;

            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            // EventSystem (using Input System package UI module)
            new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            // Background
            var bgGo = CreateUIImage("Background", canvasGo.transform, bgSprite, Color.white);
            StretchFull(bgGo.GetComponent<RectTransform>());

            // Background Stage / Bokeh Lights
            var bgLightsContainer = new GameObject("BackgroundLights", typeof(RectTransform));
            bgLightsContainer.transform.SetParent(canvasGo.transform, false);
            StretchFull(bgLightsContainer.GetComponent<RectTransform>());
            var bgLights = new List<Image>();
            Color[] palette =
            {
                new Color(1f, 0.78f, 0.2f, 0.35f),   // Gold
                new Color(0.85f, 0.25f, 0.95f, 0.3f), // Magenta
                new Color(0.2f, 0.8f, 1f, 0.3f),      // Cyan
                new Color(0.55f, 0.3f, 1f, 0.35f)     // Violet
            };
            Vector2[] bgLightPositions =
            {
                new Vector2(-780f, 360f), new Vector2(-620f, 180f), new Vector2(-820f, -60f), new Vector2(-640f, -310f),
                new Vector2(-460f, 290f), new Vector2(-490f, -150f), new Vector2(-720f, -420f), new Vector2(-540f, 420f),
                new Vector2(780f, 350f), new Vector2(610f, 160f), new Vector2(820f, -80f), new Vector2(630f, -320f),
                new Vector2(460f, 280f), new Vector2(490f, -160f), new Vector2(720f, -420f), new Vector2(540f, 410f),
                new Vector2(-22f, 390f), new Vector2(-22f, -390f)
            };
            float[] bgLightSizes =
            {
                260f, 190f, 300f, 220f, 150f, 210f, 240f, 170f,
                260f, 190f, 300f, 220f, 150f, 210f, 240f, 170f,
                340f, 280f
            };
            for (int i = 0; i < bgLightPositions.Length; i++)
            {
                var lGo = CreateUIImage($"BgLight_{i + 1}", bgLightsContainer.transform, glowSprite, palette[i % palette.Length]);
                var lRt = lGo.GetComponent<RectTransform>();
                lRt.sizeDelta = new Vector2(bgLightSizes[i], bgLightSizes[i]);
                lRt.anchoredPosition = bgLightPositions[i];
                var lImg = lGo.GetComponent<Image>();
                lImg.raycastTarget = false;
                bgLights.Add(lImg);
            }

            // Ambient Back Glow centered directly behind the cabinet body (offset -22 to account for right-side lever)
            var backGlowGo = CreateUIImage("AmbientBackGlow", canvasGo.transform, glowSprite, new Color(0.45f, 0.2f, 0.95f, 0.55f));
            var backGlowRt = backGlowGo.GetComponent<RectTransform>();
            backGlowRt.sizeDelta = new Vector2(1280f, 940f);
            backGlowRt.anchoredPosition = new Vector2(-22f, 80f);
            var ambientGlowImg = backGlowGo.GetComponent<Image>();
            ambientGlowImg.raycastTarget = false;

            // Cabinet Frame (native aspect 816:624 -> 820x627 for generous breathing room)
            var frameGo = CreateUIImage("MachineFrame", canvasGo.transform, frameSprite, Color.white);
            var frameRt = frameGo.GetComponent<RectTransform>();
            frameRt.sizeDelta = new Vector2(820f, 627f);
            frameRt.anchoredPosition = new Vector2(0f, 80f);
            frameGo.GetComponent<Image>().preserveAspect = true;

            // Reels Container parented to MachineFrame so reels stay locked to the 3 window cutouts
            var reelsContainer = new GameObject("ReelsContainer", typeof(RectTransform));
            reelsContainer.transform.SetParent(frameGo.transform, false);
            StretchFull(reelsContainer.GetComponent<RectTransform>());

            var reels = new List<Reel>();
            // Normalized X bounds aligned to the 3 white reel windows inside slot-machine1.png
            float[] reelMinX = { 0.250f, 0.409f, 0.569f };
            float[] reelMaxX = { 0.378f, 0.538f, 0.697f };
            const float windowMinY = 0.280f;
            const float windowMaxY = 0.595f;
            float cellHeight = 95f;

            for (int r = 0; r < 3; r++)
            {
                var reelGo = new GameObject($"Reel_{r + 1}", typeof(RectTransform), typeof(RectMask2D), typeof(Reel));
                reelGo.transform.SetParent(reelsContainer.transform, false);
                var rRt = reelGo.GetComponent<RectTransform>();
                rRt.anchorMin = new Vector2(reelMinX[r], windowMinY);
                rRt.anchorMax = new Vector2(reelMaxX[r], windowMaxY);
                rRt.offsetMin = Vector2.zero;
                rRt.offsetMax = Vector2.zero;

                var cells = new List<ReelSymbolView>();
                for (int c = 0; c < 3; c++)
                {
                    var cellGo = (GameObject)PrefabUtility.InstantiatePrefab(symbolPrefabGo, reelGo.transform);
                    var cellObj = cellGo.GetComponent<ReelSymbolView>();
                    cellObj.name = $"SymbolCell_{c}";
                    var cRt = cellObj.GetComponent<RectTransform>();
                    cRt.sizeDelta = new Vector2(86f, 86f);
                    cRt.anchoredPosition = new Vector2(0f, (1 - c) * cellHeight);
                    cells.Add(cellObj);
                }

                var reel = reelGo.GetComponent<Reel>();
                var reelSo = new SerializedObject(reel);
                var cellsProp = reelSo.FindProperty("symbolCells");
                cellsProp.arraySize = cells.Count;
                for (int c = 0; c < cells.Count; c++)
                {
                    cellsProp.GetArrayElementAtIndex(c).objectReferenceValue = cells[c];
                }
                reelSo.FindProperty("cellHeight").floatValue = cellHeight;
                reelSo.FindProperty("centerCellIndex").intValue = 1;
                reelSo.ApplyModifiedPropertiesWithoutUndo();

                reels.Add(reel);
            }

            // Center Payline Glow Bar across the 3 reel windows
            var paylineGo = CreateUIImage("PaylineGlow", frameGo.transform, glowSprite, new Color(1f, 0.85f, 0.25f, 0.1f));
            var paylineRt = paylineGo.GetComponent<RectTransform>();
            paylineRt.anchorMin = new Vector2(0.24f, 0.42f);
            paylineRt.anchorMax = new Vector2(0.71f, 0.455f);
            paylineRt.offsetMin = Vector2.zero;
            paylineRt.offsetMax = Vector2.zero;
            var paylineImg = paylineGo.GetComponent<Image>();
            paylineImg.raycastTarget = false;

            // Marquee Bulbs centered around the cabinet arch & side rails (centerX = -22 due to right-side lever)
            var marqueeBulbs = new List<Image>();
            Vector2[] bulbPositions =
            {
                new Vector2(-242f, 165f), new Vector2(-195f, 218f), new Vector2(-132f, 256f),
                new Vector2(-60f, 276f),  new Vector2(16f, 276f),   new Vector2(88f, 256f),
                new Vector2(151f, 218f),  new Vector2(198f, 165f),
                new Vector2(-258f, 85f),  new Vector2(-258f, 10f),  new Vector2(-258f, -65f), new Vector2(-258f, -140f),
                new Vector2(214f, 85f),   new Vector2(214f, 10f),   new Vector2(214f, -65f),  new Vector2(214f, -140f)
            };
            for (int b = 0; b < bulbPositions.Length; b++)
            {
                var bulbGo = CreateUIImage($"MarqueeBulb_{b + 1}", frameGo.transform, glowSprite, new Color(1f, 0.9f, 0.35f, 0.85f));
                var bRt = bulbGo.GetComponent<RectTransform>();
                bRt.sizeDelta = new Vector2(32f, 32f);
                bRt.anchoredPosition = bulbPositions[b];
                var bImg = bulbGo.GetComponent<Image>();
                bImg.raycastTarget = false;
                marqueeBulbs.Add(bImg);
            }

            // Professional Casino HUD Plaques (Credits, Bet, Free Spins)
            TMP_Text creditsText = CreateCasinoHudPlaque("CreditsPanel", "CreditsText", canvasGo.transform, hudPanelSprite, "<size=52%><color=#FFD24A>CREDITS</color></size>\n1,000", new Vector2(-460f, 455f), new Vector2(300f, 84f), out _);
            TMP_Text betText = CreateCasinoHudPlaque("BetPanel", "BetText", canvasGo.transform, hudPanelSprite, "<size=52%><color=#7CE8FF>BET</color></size>\n10", new Vector2(0f, 455f), new Vector2(240f, 84f), out _);
            TMP_Text freeSpinsText = CreateCasinoHudPlaque("FreeSpinsPanel", "FreeSpinsText", canvasGo.transform, hudPanelSprite, "<size=52%><color=#6BFF9E>FREE SPINS</color></size>\n0", new Vector2(460f, 455f), new Vector2(300f, 84f), out GameObject freeSpinsPanel);
            TMP_Text statusBanner = CreateTMPText("StatusBannerText", canvasGo.transform, "Place your bet and press SPIN!", 32, new Vector2(0f, -295f));
            statusBanner.GetComponent<RectTransform>().sizeDelta = new Vector2(1400f, 60f);

            // Symmetric Casino Control Bar (BET -/+ on left, Hero SPIN centered, AUTO on right)
            Button betDownBtn = CreateButton("BetDownButton", canvasGo.transform, "BET -", new Vector2(-380f, -405f), new Vector2(125f, 76f), secondaryBtnSprite, Color.white, 24);
            Button betUpBtn = CreateButton("BetUpButton", canvasGo.transform, "BET +", new Vector2(-240f, -405f), new Vector2(125f, 76f), secondaryBtnSprite, Color.white, 24);
            Button spinBtn = CreateButton("SpinButton", canvasGo.transform, "SPIN", new Vector2(0f, -405f), new Vector2(280f, 92f), spinBtnSprite, Color.white, 38);
            Button autoBtn = CreateButton("AutoSpinButton", canvasGo.transform, "AUTO: OFF", new Vector2(315f, -405f), new Vector2(230f, 76f), secondaryBtnSprite, new Color(0.65f, 1f, 0.8f), 25);

            // Jackpot Celebration Popup
            var popupGo = CreateUIImage("JackpotPopup", canvasGo.transform, popupSprite, Color.white);
            var popupRt = popupGo.GetComponent<RectTransform>();
            popupRt.sizeDelta = new Vector2(680f, 260f);
            popupRt.anchoredPosition = new Vector2(0f, 60f);
            popupGo.GetComponent<Image>().preserveAspect = true;
            popupGo.AddComponent<CanvasGroup>();
            var jackpotPopup = popupGo.AddComponent<JackpotPopupView>();
            TMP_Text popupText = CreateTMPText("JackpotMessageText", popupGo.transform, "CONGRATULATIONS!\nJACKPOT!", 42, Vector2.zero);
            popupText.color = new Color(1f, 0.92f, 0.35f);
            var popupSo = new SerializedObject(jackpotPopup);
            popupSo.FindProperty("messageText").objectReferenceValue = popupText;
            popupSo.ApplyModifiedPropertiesWithoutUndo();

            // Managers
            var managersGo = new GameObject("GameManagers");
            var controller = managersGo.AddComponent<SlotMachineController>();
            var uiManager = managersGo.AddComponent<UIManager>();
            var lightingController = managersGo.AddComponent<CasinoLightingController>();
            var audioSource = managersGo.AddComponent<AudioSource>();
            audioSource.playOnAwake = false;
            var audioManager = managersGo.AddComponent<AudioManager>();

            // Wire Controller
            var ctrlSo = new SerializedObject(controller);
            ctrlSo.FindProperty("config").objectReferenceValue = config;
            var reelsProp = ctrlSo.FindProperty("reels");
            reelsProp.arraySize = reels.Count;
            for (int i = 0; i < reels.Count; i++)
            {
                reelsProp.GetArrayElementAtIndex(i).objectReferenceValue = reels[i];
            }
            ctrlSo.ApplyModifiedPropertiesWithoutUndo();

            // Wire UIManager
            var uiSo = new SerializedObject(uiManager);
            uiSo.FindProperty("machineController").objectReferenceValue = controller;
            uiSo.FindProperty("creditsText").objectReferenceValue = creditsText;
            uiSo.FindProperty("betText").objectReferenceValue = betText;
            uiSo.FindProperty("freeSpinsText").objectReferenceValue = freeSpinsText;
            uiSo.FindProperty("freeSpinsContainer").objectReferenceValue = freeSpinsPanel;
            uiSo.FindProperty("statusBannerText").objectReferenceValue = statusBanner;
            uiSo.FindProperty("jackpotPopup").objectReferenceValue = jackpotPopup;
            uiSo.FindProperty("spinButton").objectReferenceValue = spinBtn;
            uiSo.FindProperty("increaseBetButton").objectReferenceValue = betUpBtn;
            uiSo.FindProperty("decreaseBetButton").objectReferenceValue = betDownBtn;
            uiSo.FindProperty("autoSpinButton").objectReferenceValue = autoBtn;
            uiSo.FindProperty("autoSpinButtonLabel").objectReferenceValue = autoBtn.GetComponentInChildren<TMP_Text>();
            uiSo.ApplyModifiedPropertiesWithoutUndo();

            // Wire CasinoLightingController
            var lightSo = new SerializedObject(lightingController);
            lightSo.FindProperty("machineController").objectReferenceValue = controller;
            lightSo.FindProperty("ambientBackGlow").objectReferenceValue = ambientGlowImg;
            lightSo.FindProperty("paylineGlow").objectReferenceValue = paylineImg;
            var bulbsProp = lightSo.FindProperty("marqueeBulbs");
            bulbsProp.arraySize = marqueeBulbs.Count;
            for (int i = 0; i < marqueeBulbs.Count; i++)
            {
                bulbsProp.GetArrayElementAtIndex(i).objectReferenceValue = marqueeBulbs[i];
            }
            var bgLightsProp = lightSo.FindProperty("backgroundLights");
            bgLightsProp.arraySize = bgLights.Count;
            for (int i = 0; i < bgLights.Count; i++)
            {
                bgLightsProp.GetArrayElementAtIndex(i).objectReferenceValue = bgLights[i];
            }
            lightSo.ApplyModifiedPropertiesWithoutUndo();

            // Wire AudioManager
            var audioSo = new SerializedObject(audioManager);
            audioSo.FindProperty("machineController").objectReferenceValue = controller;
            audioSo.ApplyModifiedPropertiesWithoutUndo();
        }

        private static GameObject CreateUIImage(string name, Transform parent, Sprite sprite, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.color = color;
            return go;
        }

        private static void StretchFull(RectTransform rt)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        private static TMP_Text CreateCasinoHudPlaque(
            string panelName,
            string textName,
            Transform parent,
            Sprite panelSprite,
            string initialText,
            Vector2 pos,
            Vector2 size,
            out GameObject panelObj)
        {
            panelObj = CreateUIImage(panelName, parent, panelSprite, Color.white);
            var panelRt = panelObj.GetComponent<RectTransform>();
            panelRt.sizeDelta = size;
            panelRt.anchoredPosition = pos;
            var img = panelObj.GetComponent<Image>();
            img.type = Image.Type.Sliced;
            img.raycastTarget = false;

            var textGo = new GameObject(textName, typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(panelObj.transform, false);
            var textRt = textGo.GetComponent<RectTransform>();
            StretchFull(textRt);
            textRt.offsetMin = new Vector2(14f, 6f);
            textRt.offsetMax = new Vector2(-14f, -6f);

            var tmp = textGo.GetComponent<TextMeshProUGUI>();
            tmp.text = initialText;
            tmp.fontSize = 34;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.fontStyle = FontStyles.Bold;
            tmp.lineSpacing = -8f;
            return tmp;
        }

        private static TMP_Text CreateTMPText(string name, Transform parent, string text, float fontSize, Vector2 pos)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = new Vector2(700f, 60f);
            rt.anchoredPosition = pos;

            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.fontStyle = FontStyles.Bold;
            return tmp;
        }

        private static Button CreateButton(string name, Transform parent, string label, Vector2 pos, Vector2 size, Sprite sprite, Color tint, float fontSize = 28f)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
            go.transform.SetParent(parent, false);
            var rt = go.GetComponent<RectTransform>();
            rt.sizeDelta = size;
            rt.anchoredPosition = pos;

            var img = go.GetComponent<Image>();
            img.sprite = sprite;
            img.type = Image.Type.Sliced;
            img.color = tint;

            var btn = go.GetComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            colors.pressedColor = new Color(0.78f, 0.78f, 0.78f, 1f);
            colors.disabledColor = new Color(0.55f, 0.55f, 0.55f, 0.75f);
            btn.colors = colors;

            var textGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            textGo.transform.SetParent(go.transform, false);
            StretchFull(textGo.GetComponent<RectTransform>());
            var tmp = textGo.GetComponent<TextMeshProUGUI>();
            tmp.text = label;
            tmp.fontSize = fontSize;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.fontStyle = FontStyles.Bold;
            tmp.outlineWidth = 0.2f;
            tmp.outlineColor = new Color32(18, 10, 42, 255);

            return btn;
        }
    }
}
#endif
