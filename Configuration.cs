using System;
using Dalamud.Configuration;

namespace TargetZoom;

public enum SyncSource
{
    None = 0,
    PlayerSync = 1,
    Lightless = 2,
    Other = 3, // a Mare-based sync we can't tell apart
}

public enum CameraOnStop
{
    LeaveIt = 0,
    BehindMe = 1,
    RestorePrevious = 2,
}

[Serializable]
public sealed class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 0;

    // ---- Zoom ----
    // How close the camera gets when you pick Zoom In (game range is about 1.5 to 20).
    public float ZoomDistance { get; set; } = 2.5f;
    // Put your old zoom distance back when you stop zooming.
    public bool RestoreZoomOnStop { get; set; } = true;
    // Swing the camera around to face them when you zoom in.
    public bool StartInFront { get; set; } = true;
    // Open the Target Zoom window whenever you zoom in (right-click menu, chat, /tzoom mirror...).
    public bool OpenWindowOnZoom { get; set; } = true;
    // Close-ups: while zoomed, scroll in closer than normal without flipping to first person.
    public bool AllowCloseUps { get; set; } = true;
    public float CloseUpLimit { get; set; } = 0.4f; // closest the camera can get (game default is 1.5)
    // Hide the game HUD (like Scroll Lock) while zoomed; it comes back when you stop.
    public bool HideUiWhileZoomed { get; set; } = false;
    // Where the camera angle goes when you stop zooming.
    public CameraOnStop CameraOnStop { get; set; } = CameraOnStop.BehindMe;

    // ---- Pan (framing pad) ----
    public bool ShowPanPad { get; set; } = true;
    public float PanRange { get; set; } = 3f;        // max yalms the view can slide off them
    public float PanSensitivity { get; set; } = 1f;

    // ---- Right-click menu ----
    public bool ShowContextMenuEntry { get; set; } = true;
    public bool ContextMenuIncludeNpcs { get; set; } = true;

    // ---- Auto-stop ----
    public bool StopOnCombat { get; set; } = true;
    public bool StopOnCutscene { get; set; } = true;
    public bool StopOnEsc { get; set; } = true;
    // Stop if they get farther than this from you (yalms). 0 = never.
    public float StopBeyondDistance { get; set; } = 0f;

    // ---- Nearby list window ----
    public float ListRange { get; set; } = 50f;
    public bool ListIncludeNpcs { get; set; } = false;
    public bool ListSortByName { get; set; } = false;
    public bool ListShowDistance { get; set; } = true;
    // 0 = everyone, 1 = any sync, 2 = Player Sync only, 3 = Lightless only
    public int ListSyncFilter { get; set; } = 0;
    public bool ListShowSyncBadge { get; set; } = true;
    // Mark people in the list who currently have you targeted.
    public bool ListShowTargetingMe { get; set; } = true;

    // ---- Server info bar (top bar) ----
    public bool ShowDtrEntry { get; set; } = true;
    public bool DtrShowName { get; set; } = true;

    public void Save() => Plugin.PluginInterface.SavePluginConfig(this);
}
