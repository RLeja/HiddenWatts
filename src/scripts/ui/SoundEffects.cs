using System;
using Godot;

namespace HiddenWatts.Scripts.Ui;

public static class SoundEffects
{
    private static bool loaded;
    private static float volume = 0.6f;
    private static float musicVolume = 0.35f;

    public static void Play(Node source, string cue, float gain = 1)
    {
        LoadSettings();

        if (volume <= 0 || !source.IsInsideTree())
        {
            return;
        }

        var player = new AudioStreamPlayer
        {
            Stream = GD.Load<AudioStream>("res://assets/audio/" + (cue.Contains('.') ? cue : cue + ".ogg")),
            VolumeDb = Mathf.LinearToDb(volume * 0.35f * gain),
            ProcessMode = Node.ProcessModeEnum.Always
        };
        source.GetTree().Root.AddChild(player);
        player.AddToGroup("GameSound");
        player.Finished += player.QueueFree;
        player.Play();
    }

    public static void StartMenuMusic(Node menu)
    {
        LoadSettings();
        var stream = (AudioStreamOggVorbis)GD.Load<AudioStreamOggVorbis>("res://assets/audio/music/MenuTheme.ogg").Duplicate();
        stream.Loop = true;
        var player = new AudioStreamPlayer
        {
            Name = "MenuMusic",
            Stream = stream,
            VolumeDb = MusicDecibels(),
            ProcessMode = Node.ProcessModeEnum.Always
        };
        menu.AddChild(player);
        player.AddToGroup("MenuMusic");
        player.Play();
    }

    public static Control CreateVolumeControl()
    {
        LoadSettings();
        return CreateSlider("Sound effects", "EffectsVolume", volume, value =>
        {
            volume = (float)value;
            SaveSettings();
        });
    }

    public static Control CreateMusicVolumeControl()
    {
        LoadSettings();
        return CreateSlider("Menu music", "MusicVolume", musicVolume, value =>
        {
            musicVolume = (float)value;
            SaveSettings();
        });
    }

    private static Control CreateSlider(string label, string name, float value, Action<double> changed)
    {
        var row = new HBoxContainer();
        var caption = UiKit.Text(label, 16, false);
        caption.CustomMinimumSize = new Vector2(130, 0);
        row.AddChild(caption);
        var slider = new HSlider
        {
            Name = name,
            MinValue = 0,
            MaxValue = 1,
            Step = 0.05,
            Value = value,
            CustomMinimumSize = new Vector2(150, 34),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            TooltipText = label + " volume. Move fully left to mute."
        };
        row.AddChild(slider);
        slider.ValueChanged += amount =>
        {
            changed(amount);

            foreach (Node node in slider.GetTree().GetNodesInGroup("GameSound"))
            {
                if (node is AudioStreamPlayer player)
                {
                    player.VolumeDb = volume <= 0 ? -80 : Mathf.LinearToDb(volume * 0.35f);
                }
            }

            foreach (Node node in slider.GetTree().GetNodesInGroup("MenuMusic"))
            {
                if (node is AudioStreamPlayer player)
                {
                    player.VolumeDb = MusicDecibels();
                }
            }
        };
        return row;
    }

    private static float MusicDecibels()
    {
        return musicVolume <= 0 ? -80 : Mathf.LinearToDb(musicVolume * 0.45f);
    }

    private static void SaveSettings()
    {
        var settings = new ConfigFile();
        settings.Load("user://settings.cfg");
        settings.SetValue("Audio", "EffectsVolume", volume);
        settings.SetValue("Audio", "MusicVolume", musicVolume);
        settings.Save("user://settings.cfg");
    }

    private static void LoadSettings()
    {
        if (loaded)
        {
            return;
        }

        loaded = true;
        var settings = new ConfigFile();

        if (settings.Load("user://settings.cfg") == Error.Ok)
        {
            volume = Mathf.Clamp((float)settings.GetValue("Audio", "EffectsVolume", 0.6f).AsDouble(), 0, 1);
            musicVolume = Mathf.Clamp((float)settings.GetValue("Audio", "MusicVolume", 0.35f).AsDouble(), 0, 1);
        }
    }
}
