using Dalamud.Interface.Components;
using ECommons.Funding;
using ECommons.GameHelpers;
using ECommons.Logging;
using System.IO;

namespace JustBackup;

internal class ConfigWindow : Window
{
    private JustBackup p;
    private string newIgnoredFile = string.Empty;

    public ConfigWindow(JustBackup p) : base(Loc.T("JustBackup configuration"))
    {
        this.p = p;
    }

    void Settings()
    {
        ImGuiEx.LineCentered("restore", () =>
        {
            ImGuiEx.WithTextColor(ImGuiColors.DalamudOrange, delegate
            {
                if (ImGui.Button(Loc.T("Read how to restore a backup")))
                {
                    ShellStart("https://github.com/NightmareXIV/JustBackup/blob/master/README.md#restoring-a-backup");
                }
            });
        });
        ImGuiEx.Text(Loc.T(@"Custom backup path (by default: %localappdata%\JustBackup):"));
        ImGui.SetNextItemWidth(400f);
        ImGui.InputText("##PathToBkp", ref p.config.BackupPath, 100);
        ImGuiEx.Text(Loc.T(@"Custom temporary files path (by default: %temp%):"));
        ImGui.SetNextItemWidth(400f);
        ImGui.InputText("##PathToTmp", ref p.config.TempPath, 100);
        ImGui.Checkbox(Loc.T("Automatically remove old backups"), ref p.config.DeleteBackups);
        if (p.config.DeleteBackups)
        {
            ImGui.SetNextItemWidth(50f);
            ImGui.DragInt(Loc.T("Delete backups older than, days"), ref p.config.DaysToKeep, 0.1f, 3, 730);
            if (p.config.DaysToKeep < 3) p.config.DaysToKeep = 3;
            if (p.config.DaysToKeep > 730) p.config.DaysToKeep = 730;
            ImGui.Checkbox(Loc.T("Delete to recycle bin, if available."), ref p.config.DeleteToRecycleBin);
            ImGui.SetNextItemWidth(50f);
            ImGui.DragInt(Loc.T("Always keep at least this number of backup regardless of their date"), ref p.config.BackupsToKeep, 0.1f, 10, 100000);
            if (p.config.BackupsToKeep < 0) p.config.BackupsToKeep = 0;
            ImGui.Separator();
        }
        ImGui.Checkbox(Loc.T("Include plugin configurations"), ref p.config.BackupPluginConfigs);
        ImGui.Checkbox(Loc.T("Include ALL files inside FFXIV's data folder into backup"), ref p.config.BackupAll);
        ImGuiEx.Text(Loc.T("  (otherwise only config files will be saved, screenshots, logs, etc will be skipped)"));
        ImGui.Checkbox(Loc.T("Exclude replays from backup"), ref p.config.ExcludeReplays);
        ImGui.Checkbox(Loc.T("Use built-in zip method instead of 7-zip"), ref p.config.UseDefaultZip);
        if (p.config.UseDefaultZip) ImGuiEx.Text(ImGuiColors.DalamudRed, Loc.T("7-zip archives are taking up to 15 times less space!"));
        ImGui.Checkbox(Loc.T("Do not restrict amount of resources 7-zip can use"), ref p.config.NoThreadLimit);
        ImGui.SetNextItemWidth(100f);
        ImGui.SliderInt(Loc.T("Minimal interval between backups, minutes"), ref p.config.MinIntervalBetweenBackups, 0, 60);
        ImGuiComponents.HelpMarker(Loc.T("Backup will not be created if previous backup was created less than this amount of minutes. Note that only successfully completed backups will update interval."));
    }

    void Tools()
    {
        if (ImGui.Button(Loc.T("Open backup folder")))
        {
            ShellStart(p.GetBackupPath());
        }
        ImGuiEx.WithTextColor(ImGuiColors.DalamudOrange, delegate
        {
            if (ImGui.Button(Loc.T("Read how to restore a backup")))
            {
                ShellStart("https://github.com/NightmareXIV/JustBackup/blob/master/README.md#restoring-a-backup");
            }
        });
        if (ImGui.Button(Loc.T("Open FFXIV configuration folder")))
        {
            ShellStart(p.GetFFXIVConfigFolder());
        }
        if (ImGui.Button(Loc.T("Open plugins configuration folder")))
        {
            ShellStart(JustBackup.GetPluginsConfigDir().FullName);
        }
        if (Svc.ClientState.LocalPlayer != null)
        {
            if (ImGui.Button(Loc.T("Open current character's config directory")))
            {
                ShellStart(Path.Combine(p.GetFFXIVConfigFolder(), $"FFXIV_CHR{Svc.ClientState.LocalContentId:X16}"));
            }
            if (ImGui.Button(Loc.T("Add identification info")))
            {
                Safe(() =>
                {
                    var fname = Path.Combine(p.GetFFXIVConfigFolder(), $"FFXIV_CHR{Svc.ClientState.LocalContentId:X16}",
                        $"_{Player.NameWithWorld}.dat");
                    File.Create(fname).Dispose();
                    Notify.Success(Loc.T("Added identification info for current character"));
                }, (e) =>
                {
                    Notify.Error(Loc.T("Error while adding identification info for current character:\n") + e);
                });
            }
            ImGuiEx.Tooltip(Loc.T("Adds an empty file into character's config directory\n") +
                Loc.T("containing character's name and home world"));
        }
    }


    void Ignored()
    {
        var id = 0;
        foreach (var file in p.config.Ignore.ToArray())
        {
            if (ImGui.SmallButton($"x##{id++}"))
            {
                p.config.Ignore.Remove(file);
            }
            ImGui.SameLine();
            ImGui.Text(file);
        }

        if (ImGui.SmallButton("+"))
        {
            if (!p.config.Ignore.Contains(newIgnoredFile, StringComparer.InvariantCultureIgnoreCase))
            {
                p.config.Ignore.Add(newIgnoredFile);
                newIgnoredFile = string.Empty;
            }
        }
        ImGui.SameLine();

        ImGui.InputText(Loc.T("Ignored (partial) Path"), ref newIgnoredFile, 512);
    }

    void Expert()
    {
        ImGuiEx.Text(Loc.T("Override game configuration folder path:"));
        ImGuiEx.SetNextItemFullWidth();
        ImGui.InputText($"##pathGame", ref p.config.OverrideGamePath, 2000);
        ImGui.SetNextItemWidth(150f);
        ImGui.InputInt(Loc.T("Maximum threads"), ref p.config.MaxThreads.ValidateRange(1, 99), 1, 99);
        ImGui.SetNextItemWidth(100f);
        ImGui.SliderInt(Loc.T("Throttle copying, ms"), ref p.config.CopyThrottle.ValidateRange(0, 50), 0, 5);
        ImGuiComponents.HelpMarker(Loc.T("The higher this value, the longer backup creation will take but the less loaded your SSD/HDD will be. Increase this value if you're experiencing lag during backup process."));
    }

    public override void Draw()
    {
        PatreonBanner.DrawRight();
        ImGuiEx.EzTabBar("default", PatreonBanner.Text,
            (Loc.T("Settings"), Settings, null, true),
            (Loc.T("Tools"), Tools, null, true),
            (Loc.T("Ignored pathes (beta)"), Ignored, null, true),
            (Loc.T("Expert options"), Expert, null, true),
            InternalLog.ImGuiTab()
            );
                   
    }

    public override void OnClose()
    {
        Svc.PluginInterface.SavePluginConfig(p.config);
        Notify.Success(Loc.T("Configuration saved"));
        base.OnClose();
    }
}
