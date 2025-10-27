using Godot;
using System;
using System.Collections.Generic;

public partial class AudioManager : Node
{
    public static AudioManager Instance { get; private set; }

    public enum Sound
    {
        AXE,
        FISH,
        HOE,
        RAIN,
        SLIME,
        STEP,
        WATER,
        

    }

    public enum Music
    {
        LEVEL1,

    }

    //AudioManager.Instance.PlaySFX(AudioManager.Sound.JUMP);
    //AudioManager.Instance.PlayMusic(AudioManager.Music.LEVEL1_1, 0);

    public static readonly Dictionary<Sound, AudioStream> SoundDict = new()
    {
        {Sound.AXE,GD.Load<AudioStream>("res://Assets/audio/axe.wav")},
        {Sound.FISH,GD.Load<AudioStream>("res://Assets/audio/fish.wav")},
        {Sound.HOE,GD.Load<AudioStream>("res://Assets/audio/hoe.wav")},
        {Sound.WATER,GD.Load<AudioStream>("res://Assets/audio/water.ogg")},
        {Sound.RAIN,GD.Load<AudioStream>("res://Assets/audio/rain.mp3")},
        {Sound.STEP,GD.Load<AudioStream>("res://Assets/audio/step.mp3")},
        {Sound.SLIME,GD.Load<AudioStream>("res://Assets/audio/slime.ogg")},
    };

    public static readonly Dictionary<Music, AudioStream> MusicDict = new()
    {
        {Music.LEVEL1,GD.Load<AudioStream>("res://Assets/audio/music.mp3")},
    };


    private AudioStreamPlayer _musicPlayer;
    private AudioStreamPlayer[]_specialPlayer;
    private AudioStreamPlayer[] _sfxPlayer;

    public override void _Ready()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            QueueFree();
        }
        _musicPlayer = GetNode<AudioStreamPlayer>("MusicPlayer");
        _sfxPlayer = new AudioStreamPlayer[]
        {
            GetNode<AudioStreamPlayer>("SFXPlayer1"),
            GetNode<AudioStreamPlayer>("SFXPlayer2"),
            GetNode<AudioStreamPlayer>("SFXPlayer3"),
        };
        _specialPlayer = new AudioStreamPlayer[]
        {
            GetNode<AudioStreamPlayer>("SpecialSFXPlayer1"),
            GetNode<AudioStreamPlayer>("SpecialSFXPlayer2"),
            GetNode<AudioStreamPlayer>("SpecialSFXPlayer3"),
        };
    }

    public void StopMusic()
    {
        _musicPlayer.Stop();
    }

    public void PlayMusic(Music music,float fadeTime = 1f)
    {
        if (_musicPlayer.Playing)
        {
            // 淡出旧音乐
            var tween = CreateTween();
            tween.TweenProperty(_musicPlayer, "volume_db", -80f, fadeTime).SetTrans(Tween.TransitionType.Sine);
            tween.Parallel().Connect("finished", Callable.From(() =>
            {
                _musicPlayer.Stop();
                _musicPlayer.Stream = MusicDict[music];
                _musicPlayer.VolumeDb = -80f;
                _musicPlayer.Play();

                // 淡入新音乐
                var tweenIn = CreateTween();
                tweenIn.TweenProperty(_musicPlayer, "volume_db", -4f, fadeTime).SetTrans(Tween.TransitionType.Sine);
            }));
        }
        else
        {
            _musicPlayer.Stream = MusicDict[music];
            _musicPlayer.VolumeDb = -80f;
            _musicPlayer.Play();

            var tween = CreateTween();
            tween.TweenProperty(_musicPlayer, "volume_db", -4f, fadeTime).SetTrans(Tween.TransitionType.Sine);
        }
    }

    public void PlaySFX(Sound sound)
    {
        if (_sfxPlayer == null || _sfxPlayer.Length == 0) { return; }

        var stream = SoundDict[sound];
        if (stream == null)
            return;

        // 找到空闲的 AudioStreamPlayer
        AudioStreamPlayer availablePlayer = null;
        foreach (var player in _sfxPlayer)
        {
            if (!player.Playing)
            {
                availablePlayer = player;
                break;
            }
        }

        // 如果都在播放，可以选择复用第一个
        if (availablePlayer == null)
            availablePlayer = _sfxPlayer[0];

        // 播放音效
        availablePlayer.Stream = stream;
        availablePlayer.Play();
    }

    public void PlaySpecialSFX(Sound sound)
    {
        if (_specialPlayer == null || _specialPlayer.Length == 0) { return; }

        var stream = SoundDict[sound];
        if (stream == null)
            return;

        // 找到空闲的 AudioStreamPlayer
        AudioStreamPlayer availablePlayer = null;
        foreach (var player in _specialPlayer)
        {
            if (!player.Playing)
            {
                availablePlayer = player;
                break;
            }
        }

        // 如果都在播放，可以选择复用第一个
        if (availablePlayer == null)
            availablePlayer = _specialPlayer[0];

        // 播放音效
        availablePlayer.Stream = stream;
        availablePlayer.Play();
    }

    public void StopSpecialSFX()
    {
        foreach (AudioStreamPlayer item in _specialPlayer)
        {
            item.Stop();
        }
    }

    public void SetMusicVolume(float volume)
    {
        _musicPlayer.VolumeDb = volume;
    }
}
