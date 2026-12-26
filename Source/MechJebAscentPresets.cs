using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using KSP.UI.Screens;
using MuMech;
using UnityEngine;

namespace MechJebAscentPresets
{
    public class AscentPreset
    {
        public string name = "未命名预设";
        public string description = "";
        public int ascentType = 0; // 0 = Classic, 1 = PVG

        public bool forceRoll = false;
        public double verticalRoll = 0.0;
        public double turnRoll = 0.0;
        public double rollAltitude = 200.0;

        public double desiredOrbitAltitude = 150000.0;
        public double desiredApoapsis = 150000.0;
        public bool attachAltFlag = false;
        public double desiredAttachAlt = 110000.0;
        public double desiredInclination = 0.0;

        public bool skipCircularization = false;
        public bool autostage = true;
        public int autostageLimit = 0;

        public bool limitAoA = true;
        public double maxAoA = 5.0;

        // Classic params
        public bool autoPath = false;
        public double turnStartAltitude = 1000.0;
        public double turnStartVelocity = 80.0;
        public double turnEndAltitude = 85000.0;
        public double turnEndAngle = 0.0;
        public double turnShapeExponent = 0.50;

        // PVG params
        public double pitchStartVelocity = 50.0;
        public double pitchRate = 0.5;
        public bool limitQaEnabled = true;
        public double limitQa = 2000.0;
        public bool stagingTriggerFlag = false;
        public int stagingTrigger = 0;
        public int lastStage = 0;
        public bool optimizeStageFlag = false;
        public int optimizeStageInternal = 0;

        public ConfigNode ToConfigNode()
        {
            var n = new ConfigNode("PRESET");
            n.AddValue("name", name);
            n.AddValue("description", description);
            n.AddValue("ascentType", ascentType);

            n.AddValue("forceRoll", forceRoll);
            n.AddValue("verticalRoll", verticalRoll.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("turnRoll", turnRoll.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("rollAltitude", rollAltitude.ToString("R", CultureInfo.InvariantCulture));

            n.AddValue("desiredOrbitAltitude", desiredOrbitAltitude.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("desiredApoapsis", desiredApoapsis.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("attachAltFlag", attachAltFlag);
            n.AddValue("desiredAttachAlt", desiredAttachAlt.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("desiredInclination", desiredInclination.ToString("R", CultureInfo.InvariantCulture));

            n.AddValue("skipCircularization", skipCircularization);
            n.AddValue("autostage", autostage);
            n.AddValue("autostageLimit", autostageLimit);

            n.AddValue("limitAoA", limitAoA);
            n.AddValue("maxAoA", maxAoA.ToString("R", CultureInfo.InvariantCulture));

            n.AddValue("autoPath", autoPath);
            n.AddValue("turnStartAltitude", turnStartAltitude.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("turnStartVelocity", turnStartVelocity.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("turnEndAltitude", turnEndAltitude.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("turnEndAngle", turnEndAngle.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("turnShapeExponent", turnShapeExponent.ToString("R", CultureInfo.InvariantCulture));

            n.AddValue("pitchStartVelocity", pitchStartVelocity.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("pitchRate", pitchRate.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("limitQaEnabled", limitQaEnabled);
            n.AddValue("limitQa", limitQa.ToString("R", CultureInfo.InvariantCulture));
            n.AddValue("stagingTriggerFlag", stagingTriggerFlag);
            n.AddValue("stagingTrigger", stagingTrigger);
            n.AddValue("lastStage", lastStage);
            n.AddValue("optimizeStageFlag", optimizeStageFlag);
            n.AddValue("optimizeStageInternal", optimizeStageInternal);
            return n;
        }

        public static AscentPreset FromConfigNode(ConfigNode n)
        {
            var p = new AscentPreset();
            if (n == null) return p;

            p.name = n.GetValue("name") ?? p.name;
            p.description = n.GetValue("description") ?? "";
            p.ascentType = ReadInt(n, "ascentType", p.ascentType);

            p.forceRoll = ReadBool(n, "forceRoll", p.forceRoll);
            p.verticalRoll = ReadDouble(n, "verticalRoll", p.verticalRoll);
            p.turnRoll = ReadDouble(n, "turnRoll", p.turnRoll);
            p.rollAltitude = ReadDouble(n, "rollAltitude", p.rollAltitude);

            p.desiredOrbitAltitude = ReadDouble(n, "desiredOrbitAltitude", p.desiredOrbitAltitude);
            p.desiredApoapsis = ReadDouble(n, "desiredApoapsis", p.desiredApoapsis);
            p.attachAltFlag = ReadBool(n, "attachAltFlag", p.attachAltFlag);
            p.desiredAttachAlt = ReadDouble(n, "desiredAttachAlt", p.desiredAttachAlt);
            p.desiredInclination = ReadDouble(n, "desiredInclination", p.desiredInclination);

            p.skipCircularization = ReadBool(n, "skipCircularization", p.skipCircularization);
            p.autostage = ReadBool(n, "autostage", p.autostage);
            p.autostageLimit = ReadInt(n, "autostageLimit", p.autostageLimit);

            p.limitAoA = ReadBool(n, "limitAoA", p.limitAoA);
            p.maxAoA = ReadDouble(n, "maxAoA", p.maxAoA);

            p.autoPath = ReadBool(n, "autoPath", p.autoPath);
            p.turnStartAltitude = ReadDouble(n, "turnStartAltitude", p.turnStartAltitude);
            p.turnStartVelocity = ReadDouble(n, "turnStartVelocity", p.turnStartVelocity);
            p.turnEndAltitude = ReadDouble(n, "turnEndAltitude", p.turnEndAltitude);
            p.turnEndAngle = ReadDouble(n, "turnEndAngle", p.turnEndAngle);
            p.turnShapeExponent = ReadDouble(n, "turnShapeExponent", p.turnShapeExponent);

            p.pitchStartVelocity = ReadDouble(n, "pitchStartVelocity", p.pitchStartVelocity);
            p.pitchRate = ReadDouble(n, "pitchRate", p.pitchRate);
            p.limitQaEnabled = ReadBool(n, "limitQaEnabled", p.limitQaEnabled);
            p.limitQa = ReadDouble(n, "limitQa", p.limitQa);
            p.stagingTriggerFlag = ReadBool(n, "stagingTriggerFlag", p.stagingTriggerFlag);
            p.stagingTrigger = ReadInt(n, "stagingTrigger", p.stagingTrigger);
            p.lastStage = ReadInt(n, "lastStage", p.lastStage);
            p.optimizeStageFlag = ReadBool(n, "optimizeStageFlag", p.optimizeStageFlag);
            p.optimizeStageInternal = ReadInt(n, "optimizeStageInternal", p.optimizeStageInternal);
            return p;
        }

        private static bool ReadBool(ConfigNode n, string key, bool def)
        {
            string v = n.GetValue(key);
            return bool.TryParse(v, out bool r) ? r : def;
        }

        private static int ReadInt(ConfigNode n, string key, int def)
        {
            string v = n.GetValue(key);
            return int.TryParse(v, NumberStyles.Integer, CultureInfo.InvariantCulture, out int r) ? r : def;
        }

        private static double ReadDouble(ConfigNode n, string key, double def)
        {
            string v = n.GetValue(key);
            return double.TryParse(v, NumberStyles.Float, CultureInfo.InvariantCulture, out double r) ? r : def;
        }

        public string GetBadge()
        {
            string mode = ascentType == 1 ? "PVG" : "Classic";
            string roll = forceRoll ? $"滚转 {verticalRoll:F0}°→{turnRoll:F0}°@{rollAltitude:F0}m" : "无滚转";
            string orbit = ascentType == 1
                ? $"{desiredOrbitAltitude / 1000.0:F0}×{desiredApoapsis / 1000.0:F0}km 倾{desiredInclination:F0}°"
                : $"{desiredOrbitAltitude / 1000.0:F0}km 倾{desiredInclination:F0}°";
            string stg = autostage ? $"分停#{autostageLimit}" : "手分级";
            return $"{mode} | {roll} | {orbit} | {stg}";
        }
    }

    [KSPAddon(KSPAddon.Startup.FlightAndEditor, false)]
    public class MechJebAscentPresetsAddon : MonoBehaviour
    {
        private const int WindowId = 749201;
        private const float BaseWinWidth = 470f;
        private const float BaseWinHeight = 520f;

        private ApplicationLauncherButton appButton;
        private Texture2D iconTex;
        private bool windowVisible = false;

        private float uiScale = 1.35f;
        private Rect windowRect = new Rect(180f, 120f, BaseWinWidth, BaseWinHeight);
        private Vector2 scrollPos = Vector2.zero;
        private string newPresetName = "";

        private readonly List<AscentPreset> presets = new List<AscentPreset>();

        private GUIStyle headerStyle;
        private GUIStyle subStyle;
        private GUIStyle cardStyle;
        private GUIStyle nameStyle;
        private GUIStyle badgeStyle;
        private GUIStyle btnStyle;
        private bool stylesReady = false;

        private string ConfigPath =>
            Path.Combine(KSPUtil.ApplicationRootPath, "GameData", "MechJebAscentPresets", "Presets.cfg");

        private void Start()
        {
            LoadConfig();
            iconTex = CreateBadgeTexture();
            GameEvents.onGUIApplicationLauncherReady.Add(OnAppLauncherReady);
            if (ApplicationLauncher.Ready)
            {
                OnAppLauncherReady();
            }
        }

        private void OnDestroy()
        {
            SaveConfig();
            GameEvents.onGUIApplicationLauncherReady.Remove(OnAppLauncherReady);
            if (appButton != null && ApplicationLauncher.Instance != null)
            {
                ApplicationLauncher.Instance.RemoveModApplication(appButton);
                appButton = null;
            }
            if (iconTex != null)
            {
                Destroy(iconTex);
                iconTex = null;
            }
        }

        private void OnAppLauncherReady()
        {
            if (appButton != null || ApplicationLauncher.Instance == null)
                return;

            appButton = ApplicationLauncher.Instance.AddModApplication(
                () => { windowVisible = true; },
                () => { windowVisible = false; SaveConfig(); },
                null, null, null, null,
                ApplicationLauncher.AppScenes.FLIGHT |
                ApplicationLauncher.AppScenes.VAB |
                ApplicationLauncher.AppScenes.SPH,
                iconTex);
        }

        private static Texture2D CreateBadgeTexture()
        {
            const int size = 38;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var bg = new Color32(18, 34, 56, 255);
            var border = new Color32(64, 210, 255, 255);
            var glyph = new Color32(235, 250, 255, 255);

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    bool isBorder = x < 2 || x >= size - 2 || y < 2 || y >= size - 2;
                    tex.SetPixel(x, y, isBorder ? border : bg);
                }
            }

            // Crisp upward rocket arrow + twin preset bars
            for (int y = 10; y <= 30; y++)
            {
                int half = y > 22 ? Math.Max(0, (30 - y) / 2) : (y < 14 ? 4 : 2);
                for (int x = 19 - half; x <= 19 + half; x++)
                {
                    if (x >= 0 && x < size) tex.SetPixel(x, y, glyph);
                }
            }
            // Three preset list lines on bottom-left/right
            for (int row = 0; row < 3; row++)
            {
                int yy = 12 + row * 6;
                for (int x = 6; x <= 12; x++)
                {
                    tex.SetPixel(x, yy, border);
                    tex.SetPixel(x, yy + 1, border);
                }
                for (int x = 26; x <= 32; x++)
                {
                    tex.SetPixel(x, yy, border);
                    tex.SetPixel(x, yy + 1, border);
                }
            }

            tex.Apply();
            return tex;
        }

        private List<AscentPreset> BuildDefaultPresets()
        {
            return new List<AscentPreset>
            {
                new AscentPreset
                {
                    name = "常规火箭 (不滚转 / Classic)",
                    description = "JNSQ 2.7× 通用对称火箭，150 km 圆轨自动圆轨",
                    ascentType = 0,
                    forceRoll = false,
                    verticalRoll = 0,
                    turnRoll = 0,
                    rollAltitude = 200,
                    desiredOrbitAltitude = 150000,
                    desiredApoapsis = 150000,
                    desiredAttachAlt = 110000,
                    desiredInclination = 0,
                    skipCircularization = false,
                    autostage = true,
                    autostageLimit = 0,
                    limitAoA = true,
                    maxAoA = 5,
                    autoPath = false,
                    turnStartAltitude = 1000,
                    turnStartVelocity = 80,
                    turnEndAltitude = 85000,
                    turnEndAngle = 0,
                    turnShapeExponent = 0.50,
                },
                new AscentPreset
                {
                    name = "常规火箭 (不滚转 / PVG)",
                    description = "JNSQ 2.7× 对称火箭 PVG 闭环入轨",
                    ascentType = 1,
                    forceRoll = false,
                    verticalRoll = 0,
                    turnRoll = 0,
                    rollAltitude = 200,
                    desiredOrbitAltitude = 150000,
                    desiredApoapsis = 150000,
                    desiredAttachAlt = 110000,
                    desiredInclination = 0,
                    skipCircularization = true,
                    autostage = true,
                    autostageLimit = 0,
                    limitAoA = true,
                    maxAoA = 5,
                    pitchStartVelocity = 50,
                    pitchRate = 0.5,
                    limitQaEnabled = true,
                    limitQa = 2000,
                    stagingTriggerFlag = false,
                    stagingTrigger = 0,
                    lastStage = 0,
                    optimizeStageFlag = false,
                    optimizeStageInternal = 0,
                },
                new AscentPreset
                {
                    name = "OV-100 航天飞机 (PVG / 90°滚转)",
                    description = "离塔 200 m 后单向 270°→180° 滚转，固推后切 PVG 至 MECO",
                    ascentType = 1,
                    forceRoll = true,
                    verticalRoll = 270,
                    turnRoll = 180,
                    rollAltitude = 200,
                    desiredOrbitAltitude = 60000,
                    desiredApoapsis = 200000,
                    attachAltFlag = true,
                    desiredAttachAlt = 110000,
                    desiredInclination = 0,
                    skipCircularization = true,
                    autostage = true,
                    autostageLimit = 3,
                    limitAoA = true,
                    maxAoA = 5,
                    pitchStartVelocity = 50,
                    pitchRate = 0.55,
                    limitQaEnabled = true,
                    limitQa = 2000,
                    stagingTriggerFlag = true,
                    stagingTrigger = 3,
                    lastStage = 3,
                    optimizeStageFlag = true,
                    optimizeStageInternal = 3,
                },
                new AscentPreset
                {
                    name = "OV-100 空间站任务 (50°倾角 / PVG)",
                    description = "莫比乌斯号空间站交会：60×300 km 倾角 50° MECO",
                    ascentType = 1,
                    forceRoll = true,
                    verticalRoll = 270,
                    turnRoll = 180,
                    rollAltitude = 200,
                    desiredOrbitAltitude = 60000,
                    desiredApoapsis = 300000,
                    attachAltFlag = true,
                    desiredAttachAlt = 110000,
                    desiredInclination = 50,
                    skipCircularization = true,
                    autostage = true,
                    autostageLimit = 3,
                    limitAoA = true,
                    maxAoA = 5,
                    pitchStartVelocity = 50,
                    pitchRate = 0.55,
                    limitQaEnabled = true,
                    limitQa = 2000,
                    stagingTriggerFlag = true,
                    stagingTrigger = 3,
                    lastStage = 3,
                    optimizeStageFlag = true,
                    optimizeStageInternal = 3,
                },
                new AscentPreset
                {
                    name = "重型载人火箭 (低动压 / 不滚转)",
                    description = "高推重比/大头锥火箭稳妥爬升，更晚转弯降低 Max-Q",
                    ascentType = 0,
                    forceRoll = false,
                    verticalRoll = 0,
                    turnRoll = 0,
                    rollAltitude = 200,
                    desiredOrbitAltitude = 150000,
                    desiredApoapsis = 150000,
                    desiredAttachAlt = 110000,
                    desiredInclination = 0,
                    skipCircularization = false,
                    autostage = true,
                    autostageLimit = 0,
                    limitAoA = true,
                    maxAoA = 5,
                    autoPath = false,
                    turnStartAltitude = 1500,
                    turnStartVelocity = 90,
                    turnEndAltitude = 85000,
                    turnEndAngle = 0,
                    turnShapeExponent = 0.55,
                },
            };
        }

        private void LoadConfig()
        {
            presets.Clear();
            try
            {
                if (File.Exists(ConfigPath))
                {
                    ConfigNode root = ConfigNode.Load(ConfigPath);
                    if (root != null)
                    {
                        if (float.TryParse(root.GetValue("uiScale"), NumberStyles.Float, CultureInfo.InvariantCulture, out float sc))
                            uiScale = Mathf.Clamp(sc, 1.0f, 2.5f);
                        if (float.TryParse(root.GetValue("winX"), NumberStyles.Float, CultureInfo.InvariantCulture, out float wx))
                            windowRect.x = wx;
                        if (float.TryParse(root.GetValue("winY"), NumberStyles.Float, CultureInfo.InvariantCulture, out float wy))
                            windowRect.y = wy;

                        ConfigNode[] nodes = root.GetNodes("PRESET");
                        for (int i = 0; i < nodes.Length; i++)
                        {
                            presets.Add(AscentPreset.FromConfigNode(nodes[i]));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[MechJebAscentPresets] LoadConfig error: {ex.Message}");
            }

            if (presets.Count == 0)
            {
                presets.AddRange(BuildDefaultPresets());
                SaveConfig();
            }
        }

        private void SaveConfig()
        {
            try
            {
                string dir = Path.GetDirectoryName(ConfigPath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                var root = new ConfigNode("MECHJEB_ASCENT_PRESETS");
                root.AddValue("uiScale", uiScale.ToString("F2", CultureInfo.InvariantCulture));
                root.AddValue("winX", windowRect.x.ToString("F1", CultureInfo.InvariantCulture));
                root.AddValue("winY", windowRect.y.ToString("F1", CultureInfo.InvariantCulture));
                for (int i = 0; i < presets.Count; i++)
                {
                    root.AddNode(presets[i].ToConfigNode());
                }
                root.Save(ConfigPath);
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[MechJebAscentPresets] SaveConfig error: {ex.Message}");
            }
        }

        private MechJebCore GetActiveMechJeb()
        {
            try
            {
                if (HighLogic.LoadedSceneIsFlight && FlightGlobals.ActiveVessel != null)
                {
                    List<MechJebCore> cores = FlightGlobals.ActiveVessel.FindPartModulesImplementing<MechJebCore>();
                    if (cores != null)
                    {
                        MechJebCore fallback = null;
                        for (int i = 0; i < cores.Count; i++)
                        {
                            MechJebCore c = cores[i];
                            if (c == null || c.AscentSettings == null)
                                continue;
                            if (c.MasterMechJeb == c)
                                return c;
                            if (fallback == null)
                                fallback = c;
                        }
                        return fallback;
                    }
                }
                else if (HighLogic.LoadedSceneIsEditor && EditorLogic.fetch != null && EditorLogic.fetch.ship != null && EditorLogic.fetch.ship.parts != null)
                {
                    List<Part> parts = EditorLogic.fetch.ship.parts;
                    for (int i = 0; i < parts.Count; i++)
                    {
                        Part p = parts[i];
                        if (p == null) continue;
                        MechJebCore c = p.FindModuleImplementing<MechJebCore>();
                        if (c != null && c.AscentSettings != null)
                            return c;
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.LogWarning($"[MechJebAscentPresets] GetActiveMechJeb error: {ex.Message}");
            }
            return null;
        }

        private void ApplyPreset(MechJebCore core, AscentPreset p)
        {
            if (core == null || core.AscentSettings == null || p == null)
                return;

            MechJebModuleAscentSettings s = core.AscentSettings;
            s.AscentType = (AscentType)Mathf.Clamp(p.ascentType, 0, 1);

            s.ForceRoll = p.forceRoll;
            s.VerticalRoll.Val = p.verticalRoll;
            s.TurnRoll.Val = p.turnRoll;
            s.RollAltitude.Val = p.rollAltitude;

            s.DesiredOrbitAltitude.Val = p.desiredOrbitAltitude;
            s.DesiredApoapsis.Val = p.desiredApoapsis;
            s.AttachAltFlag = p.attachAltFlag;
            s.DesiredAttachAlt.Val = p.desiredAttachAlt;
            s.DesiredInclination.Val = p.desiredInclination;

            s.SkipCircularization = p.skipCircularization;
            s.Autostage = p.autostage;
            if (core.Staging != null)
            {
                core.Staging.AutostageLimit.Val = p.autostageLimit;
            }

            s.LimitAoA = p.limitAoA;
            s.MaxAoA.Val = p.maxAoA;

            // Classic
            s.AutoPath = p.autoPath;
            s.TurnStartAltitude.Val = p.turnStartAltitude;
            s.TurnStartVelocity.Val = p.turnStartVelocity;
            s.TurnEndAltitude.Val = p.turnEndAltitude;
            s.TurnEndAngle.Val = p.turnEndAngle;
            s.TurnShapeExponent.Val = p.turnShapeExponent;

            // PVG
            s.PitchStartVelocity.Val = p.pitchStartVelocity;
            s.PitchRate.Val = p.pitchRate;
            s.LimitQaEnabled = p.limitQaEnabled;
            s.LimitQa.Val = p.limitQa;
            s.StagingTriggerFlag = p.stagingTriggerFlag;
            s.StagingTrigger.Val = p.stagingTrigger;
            s.LastStage.Val = p.lastStage;
            s.OptimizeStageFlag = p.optimizeStageFlag;
            s.OptimizeStageInternal.Val = p.optimizeStageInternal;

            ScreenMessages.PostScreenMessage(
                $"[MJ 预设] 已套用：{p.name}",
                3.5f,
                ScreenMessageStyle.UPPER_CENTER);
        }

        private AscentPreset CaptureFromMechJeb(MechJebCore core, string name)
        {
            MechJebModuleAscentSettings s = core.AscentSettings;
            return new AscentPreset
            {
                name = name,
                description = "用户自定义保存预设",
                ascentType = (int)s.AscentType,
                forceRoll = s.ForceRoll,
                verticalRoll = s.VerticalRoll.Val,
                turnRoll = s.TurnRoll.Val,
                rollAltitude = s.RollAltitude.Val,
                desiredOrbitAltitude = s.DesiredOrbitAltitude.Val,
                desiredApoapsis = s.DesiredApoapsis.Val,
                attachAltFlag = s.AttachAltFlag,
                desiredAttachAlt = s.DesiredAttachAlt.Val,
                desiredInclination = s.DesiredInclination.Val,
                skipCircularization = s.SkipCircularization,
                autostage = s.Autostage,
                autostageLimit = core.Staging != null ? core.Staging.AutostageLimit.Val : 0,
                limitAoA = s.LimitAoA,
                maxAoA = s.MaxAoA.Val,
                autoPath = s.AutoPath,
                turnStartAltitude = s.TurnStartAltitude.Val,
                turnStartVelocity = s.TurnStartVelocity.Val,
                turnEndAltitude = s.TurnEndAltitude.Val,
                turnEndAngle = s.TurnEndAngle.Val,
                turnShapeExponent = s.TurnShapeExponent.Val,
                pitchStartVelocity = s.PitchStartVelocity.Val,
                pitchRate = s.PitchRate.Val,
                limitQaEnabled = s.LimitQaEnabled,
                limitQa = s.LimitQa.Val,
                stagingTriggerFlag = s.StagingTriggerFlag,
                stagingTrigger = s.StagingTrigger.Val,
                lastStage = s.LastStage.Val,
                optimizeStageFlag = s.OptimizeStageFlag,
                optimizeStageInternal = s.OptimizeStageInternal.Val,
            };
        }

        private void EnsureStyles()
        {
            if (stylesReady) return;
            headerStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, fontSize = 13 };
            subStyle = new GUIStyle(GUI.skin.label) { fontSize = 11 };
            cardStyle = new GUIStyle(GUI.skin.box) { padding = new RectOffset(8, 8, 6, 6), margin = new RectOffset(0, 0, 3, 3) };
            nameStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold, fontSize = 12, wordWrap = true };
            badgeStyle = new GUIStyle(GUI.skin.label) { fontSize = 10, wordWrap = true };
            badgeStyle.normal.textColor = new Color(0.68f, 0.90f, 1.0f);
            btnStyle = new GUIStyle(GUI.skin.button) { fontSize = 11 };
            stylesReady = true;
        }

        private void OnGUI()
        {
            if (!windowVisible)
                return;

            EnsureStyles();
            Matrix4x4 oldMatrix = GUI.matrix;
            GUI.matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, new Vector3(uiScale, uiScale, 1f));

            float maxW = Screen.width / uiScale;
            float maxH = Screen.height / uiScale;
            windowRect.x = Mathf.Clamp(windowRect.x, 0f, Math.Max(0f, maxW - windowRect.width));
            windowRect.y = Mathf.Clamp(windowRect.y, 0f, Math.Max(0f, maxH - windowRect.height));

            windowRect = GUILayout.Window(WindowId, windowRect, DrawWindow, "MJ 上升预设管理器", GUILayout.Width(BaseWinWidth), GUILayout.Height(BaseWinHeight));
            GUI.matrix = oldMatrix;
        }

        private void DrawWindow(int id)
        {
            // 1. Top bar: scale controls + close
            GUILayout.BeginHorizontal();
            GUILayout.Label("MechJeb2 一键预设（滚转/轨道/模式）", headerStyle);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("-", btnStyle, GUILayout.Width(24)))
            {
                uiScale = Mathf.Clamp(uiScale - 0.1f, 1.0f, 2.5f);
                SaveConfig();
            }
            GUILayout.Label($"{uiScale:F2}x", subStyle, GUILayout.Width(38));
            if (GUILayout.Button("+", btnStyle, GUILayout.Width(24)))
            {
                uiScale = Mathf.Clamp(uiScale + 0.1f, 1.0f, 2.5f);
                SaveConfig();
            }
            if (GUILayout.Button("×", btnStyle, GUILayout.Width(24)))
            {
                windowVisible = false;
                if (appButton != null) appButton.SetFalse(false);
                SaveConfig();
            }
            GUILayout.EndHorizontal();

            MechJebCore core = GetActiveMechJeb();

            // 2. Live status summary
            GUILayout.BeginVertical(cardStyle);
            if (core == null || core.AscentSettings == null)
            {
                GUILayout.Label("当前飞船未检测到 MechJeb 模块（请在 VAB/飞行中给飞船装上 MJ 核心）。", nameStyle);
            }
            else
            {
                MechJebModuleAscentSettings s = core.AscentSettings;
                string mode = s.AscentType == AscentType.PVG ? "PVG" : "Classic";
                string roll = s.ForceRoll ? $"开启 ({s.VerticalRoll.Val:F0}°→{s.TurnRoll.Val:F0}° @{s.RollAltitude.Val:F0}m)" : "关闭 (不滚转)";
                string orbit = s.AscentType == AscentType.PVG
                    ? $"{s.DesiredOrbitAltitude.Val / 1000.0:F0}×{s.DesiredApoapsis.Val / 1000.0:F0} km | 倾角 {s.DesiredInclination.Val:F0}°"
                    : $"{s.DesiredOrbitAltitude.Val / 1000.0:F0} km | 倾角 {s.DesiredInclination.Val:F0}°";
                int stgLim = core.Staging != null ? core.Staging.AutostageLimit.Val : 0;
                GUILayout.Label($"当前：{mode} | 滚转：{roll}", subStyle);
                GUILayout.Label($"轨道：{orbit} | 自动分级：{(s.Autostage ? $"开(停#{stgLim})" : "关")}", subStyle);

                // 3. Quick-toggle row
                GUILayout.BeginHorizontal();
                string rollBtn = s.ForceRoll ? "滚转: 开" : "滚转: 关";
                if (GUILayout.Button(rollBtn, btnStyle))
                {
                    s.ForceRoll = !s.ForceRoll;
                    ScreenMessages.PostScreenMessage($"[MJ 预设] 强制滚转：{(s.ForceRoll ? "开启" : "关闭")}", 2.5f, ScreenMessageStyle.UPPER_CENTER);
                }
                if (GUILayout.Button("倾角 0°", btnStyle))
                    s.DesiredInclination.Val = 0;
                if (GUILayout.Button("倾角 50°", btnStyle))
                    s.DesiredInclination.Val = 50;
                if (GUILayout.Button("Classic", btnStyle))
                    s.AscentType = AscentType.CLASSIC;
                if (GUILayout.Button("PVG", btnStyle))
                    s.AscentType = AscentType.PVG;
                GUILayout.EndHorizontal();
            }
            GUILayout.EndVertical();

            // 4. Preset list
            scrollPos = GUILayout.BeginScrollView(scrollPos, GUILayout.ExpandHeight(true));
            int removeIdx = -1;
            for (int i = 0; i < presets.Count; i++)
            {
                AscentPreset p = presets[i];
                GUILayout.BeginVertical(cardStyle);
                GUILayout.BeginHorizontal();
                GUILayout.BeginVertical();
                GUILayout.Label(p.name, nameStyle);
                GUILayout.Label(p.GetBadge(), badgeStyle);
                if (!string.IsNullOrEmpty(p.description))
                    GUILayout.Label(p.description, subStyle);
                GUILayout.EndVertical();

                GUILayout.BeginVertical(GUILayout.Width(68));
                GUI.enabled = core != null;
                if (GUILayout.Button("套用", btnStyle, GUILayout.Height(26)))
                {
                    ApplyPreset(core, p);
                }
                GUI.enabled = true;
                if (GUILayout.Button("删", btnStyle, GUILayout.Height(20)))
                {
                    removeIdx = i;
                }
                GUILayout.EndVertical();
                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }
            GUILayout.EndScrollView();

            if (removeIdx >= 0 && removeIdx < presets.Count)
            {
                presets.RemoveAt(removeIdx);
                SaveConfig();
            }

            // 5. Save current / Reset defaults
            GUILayout.BeginHorizontal();
            newPresetName = GUILayout.TextField(newPresetName, GUILayout.ExpandWidth(true));
            GUI.enabled = core != null;
            if (GUILayout.Button("保存当前MJ设置", btnStyle, GUILayout.Width(118)))
            {
                string nm = string.IsNullOrWhiteSpace(newPresetName)
                    ? $"自定义预设 {presets.Count + 1}"
                    : newPresetName.Trim();
                AscentPreset cap = CaptureFromMechJeb(core, nm);
                int existing = presets.FindIndex(x => string.Equals(x.name, nm, StringComparison.OrdinalIgnoreCase));
                if (existing >= 0) presets[existing] = cap;
                else presets.Add(cap);
                SaveConfig();
                newPresetName = "";
                ScreenMessages.PostScreenMessage($"[MJ 预设] 已保存：{nm}", 3.0f, ScreenMessageStyle.UPPER_CENTER);
            }
            GUI.enabled = true;
            if (GUILayout.Button("重置默认", btnStyle, GUILayout.Width(68)))
            {
                presets.Clear();
                presets.AddRange(BuildDefaultPresets());
                SaveConfig();
                ScreenMessages.PostScreenMessage("[MJ 预设] 已重置为 5 套默认预设", 3.0f, ScreenMessageStyle.UPPER_CENTER);
            }
            GUILayout.EndHorizontal();

            GUI.DragWindow();
        }
    }
}
