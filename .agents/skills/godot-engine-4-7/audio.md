# Audio buses

## Introduction

Godot's audio processing code has been written with games in mind, with the aim
of achieving an optimal balance between performance and sound quality.

Godot's audio engine allows any number of audio buses to be created and any
number of effect processors can be added to each bus. Only the hardware of the
device running your game will limit the number of buses and effects that can be
used before performance starts to suffer.

## Decibel scale

Godot's sound interface is designed to meet the expectations of sound design
professionals. To this end, it primarily uses the decibel scale.

For those unfamiliar with it, it can be explained with a few facts:

- The decibel (dB) scale is a relative scale. It represents the ratio of
sound power by using 20 times the base 10 logarithm of the ratio
(20 × log10(P/P0)).
- For every 6 dB, sound amplitude doubles or halves. 12 dB represents a factor
of 4, 18 dB a factor of 8, 20 dB a factor of 10, 40 dB a factor of 100, etc.
- Since the scale is logarithmic, true zero (no audio) can't be represented.
- 0 dB is the maximum amplitude possible in a digital audio system.
This limit is not the human limit, but a limit from the sound hardware.
Audio with amplitudes that are too high to be represented properly below 0 dB
create a kind of distortion called clipping.
- To avoid clipping, your sound mix should be arranged so that the output of the
master bus (more on that later) never exceeds 0 dB.
- Every 6 dB below the 0 dB limit, sound energy is halved.
It means the sound volume at -6 dB is half as loud as 0dB.
-12 dB is half as loud as -6 dB and so on.
- When working with decibels, sound is considered no longer audible
between -60 dB and -80 dB. This makes your working range generally
between -60 dB and 0 dB.

This can take a bit getting used to, but it's friendlier in the end
and will allow you to communicate better with audio professionals.

## Audio buses

Audio buses can be found in the bottom panel of the Godot editor:

![../../_images/audio_buses1.png](../../_images/audio_buses1.png)

An audio bus (also called an audio channel) can be considered a place that
audio is channeled through on the way to playback through a device's speakers.
Audio data can be modified and re-routed by an audio bus. An audio bus
has a VU meter (the bars that light up when sound is played) which indicates the
amplitude of the signal passing through.

The leftmost bus is the master bus. This bus outputs the mix to your speakers
so, as mentioned in the Decibel scale section above, make sure that your mix
level doesn't reach 0 dB in this bus. The rest of the audio buses can be
flexibly routed. After modifying the sound, they send it to another bus to
the left. The destination bus can be specified for each of the non-master audio
buses. Routing always passes audio from buses on the right to buses further
to the left. This avoids infinite routing loops.

![../../_images/audio_buses2.png](../../_images/audio_buses2.png)

In the above image, the output of Bus 2 has been routed to the Master bus.

## Playback of audio through a bus

To test passing audio to a bus, create an AudioStreamPlayer node, load an
AudioStream and select a target bus for playback:

![../../_images/audio_buses3.png](../../_images/audio_buses3.png)

Finally, toggle the Playing property to On and sound will flow.

See also

You may also be interested in reading about Audio streams now.

## Adding effects

Warning

This feature is not supported on the web platform if the AudioStreamPlayer's
playback mode is set to Sample, which is the default. It will only work if the
playback mode is set to Stream, at the cost of increased latency if threads
are not enabled.

See Audio playback in the Exporting for the Web documentation
for details.

Audio buses can contain all sorts of effects. These effects modify the sound in
one way or another and are applied in order.

![../../_images/audio_buses4.png](../../_images/audio_buses4.png)

For information on what each effect does, see Audio effects.

## Automatic bus disabling

There is no need to disable buses manually when not in use. Godot detects
that the bus has been silent for a few seconds and disables it (including
all effects).

![../../_images/audio_buses5.png](../../_images/audio_buses5.png)

Disabled buses have a dark blue VU meter instead of a red-green one.

## Bus rearrangement

Stream Players use bus names to identify a bus, which allows adding, removing
and moving buses around while the reference to them is kept. However, if a bus
is renamed, the reference will be lost and the Stream Player will output
to Master. This system was chosen because rearranging buses is a more common
process than renaming them.

## Default bus layout

The default bus layout is automatically saved to the
res://default_bus_layout.tres file. Custom bus arrangements can be saved
and loaded from disk.
# Audio effects

Godot includes several audio effects that can be added to an audio bus to alter
every sound that goes through that bus.

![../../_images/audio_buses4.png](../../_images/audio_buses4.png)

Understanding how each effect works can be difficult, so don't feel discouraged
if you have to look things up! If you are new to audio, an understanding of the
essential effects can help you in most cases! Those are:

- Equalizer & Filter
- Limiter
- Delay & Reverb

Try every effect out to get a sense of how they alter sound.

Note

AudioSample does not support these effects.

Here follows short descriptions of the available effects:

## Amplify

Changes the volume of the sound. Some care needs to be taken, though: setting
the volume level too high can digitally clip the sound, which can produce
unpleasant crackles and pops. Consider using a
hard limiter or a compressor
to prevent clipping, or distortion on clip mode if
clipping at or below 0 dB is desired.

## BandLimitFilter

A "band-limit" filter attenuates the frequencies at the cutoff point, and
allows frequencies outside of that point to pass unchanged. It is similar to
the notch filter, but weaker. It is the opposite of
the band-pass filter. This filter can be used to
give more room for other sounds to play at the cutoff point.

## BandPassFilter

A "band-pass" filter allow frequencies at the cutoff point to pass unchanged,
and attenuates frequencies outside of that point. It is the opposite of the
band-limit filter and
notch filter. This filter can be used to simulate
sounds passing through an old telephone line or megaphone. Modulating the
cutoff point can simulate the sound of a wah-wah guitar pedal, think of the
guitar in Jimi Hendrix's Voodoo Child (Slight Return).

## Capture

Copies the audio samples of the audio bus that this effect is attached to
into an internal ring buffer. This can be used to capture data from the
microphone or to transmit audio over the network in real-time. In general, it
can be used to store real-time audio data for playback, and even to create
real-time audio visualization, like an oscilloscope. This effect does not alter
the audio.

## Chorus

A "chorus" effect duplicates a signal and very slightly alters the timing and
pitch of each duplicate, and modulates them over time via an LFO
(low-frequency oscillator). The duplicates (also called "voices") are then
mixed back together with the original signal, giving the impression that the
sound comes from multiple sources. In the real world, this kind of effect is
found in pianos, choirs, and instrument ensembles. This effect can also be used
to widen mono audio and make digital sounds have a more natural or analog
quality.

## Compressor

A "compressor" automatically attenuates (or "ducks") the volume of the input
signal when its amplitude exceeds a certain volume threshold. The amount of
attenuation applied is proportional to how far the input audio exceeds the
threshold. The compressor's Ratio parameter controls the degree of attenuation.
One of the main uses of a compressor is to reduce the dynamic range of signals
with very loud and quiet parts. Reducing the dynamic range of a signal can make
it fit more comfortably in a mix.

The compressor has many uses. For example:

- It can be used in the Master bus to compress the whole output before it hits
a limiter's ceiling, which makes the effect of the limiter much more subtle.
- It can be used in voice clips to ensure they sound as even as possible.
- It can be sidechained by another sound source. This means it can reduce the
volume of one signal by using the volume of another audio bus for threshold
detection. This technique is very common in video game mixing to "duck" the
volume of music or sound effects when in-game or multiplayer voices need to
be fully audible.
- It can accentuate transients by using a slower attack, which lets louder
parts go through before they are compressed. This can emphasize the
"punchiness" of sound effects.

Note

If your goal is solely to prevent a signal from exceeding a given amplitude
altogether, a hard limiter is likely a better
choice than a compressor for this purpose. However, applying compression
before a limiter is still good practice.

## Delay

A "delay" effect duplicates a signal and repeats it multiple times, with a
short period of time between each repetition (also called "tap"). Taps decay
in volume over time. All of this creates an echo effect. Delay is great to
simulate the acoustic space of a canyon or large room, where sound bounces off
of surfaces and arrives at the listener after some delay. This is similar to
reverb, which has a more natural and blurred sound to it.
Using delay in conjunction with reverb can create very natural sounding
environments.

## Distortion

A "distortion" effect modifies the volume of the sound in a way that changes
its waveform, which can result in a "harsh" and "bright" sound.

Here are some of the distortion types that Godot offers:

- Clip: clamps the volume of the sound, which makes it sound harsh.
- Overdrive: sounds like a guitar distortion pedal or megaphone.
- Lo-fi: reduces the bit depth of the signal, emulating old speakers.

All types of distortion can add higher frequencies to the original sound, which
helps it stand out better in a mix.

Warning

Be careful with the amount of distortion added, as it can create very harsh
and loud sounds.

## EQ

An "equalizer" gives you control over the gain of frequencies in the entire
spectrum, through the use of "bands" which represent different regions of the
spectrum. Equalizers can be essential to achieve a cleaner mix, allowing
multiple sounds to play together without frequencies competing with each other.
An equalizer on the Master bus can be useful to attenuate low and high
frequencies that the device's speakers can't reproduce well. For example,
phone and tablet speakers usually don't reproduce low frequency sounds well,
and could make a limiter or compressor attenuate the Master volume more than
necessary. This effect can be disabled when headphones are plugged in, which
gives the user the best of both worlds.

Note

This audio effect is what all other equalizers inherit from. It can be
extended with custom scripts to create an equalizer with a custom number of
bands.

## EQ6, EQ10, EQ21

Godot provides three equalizers with different numbers of bands, which are
represented in the title (6, 10, and 21 bands, respectively).

## Filter

A "filter" controls the gain of frequencies, through the use of a cutoff as a
frequency threshold. It differs from an equalizer in that it uses different
"shapes" to control frequencies; meaning frequencies will have their gain
adjusted whether they are lower, higher, at, or outside the cutoff point,
depending on the filter type. Filters can help give room to each sound and
create interesting effects.

Note

This audio effect is what all other filters inherit from. It should not be
used directly.

## HardLimiter

A "limiter" disallows audio signals from exceeding a given volume threshold
level. Hard limiters predict volume peaks, and will smoothly apply gain
reduction when the volume crosses the ceiling threshold level. It works
similarly to a compressor, but is designed to not let the volume cross a
certain volume level at all. Adding a limiter as the last effect of the Master
bus is good practice, as it offers an easy safeguard against clipping.
If clipping is desired, consider using the distortion
effect on clip mode.

## HighPassFilter

A "high-pass" filter attenuates frequencies lower than the cutoff point and
allows higher frequencies to pass unchanged. This filter can be used to remove
the bass content of a signal, making it sound "thinner".

## HighShelfFilter

A "high-shelf" filter controls the gain of all frequencies above the cutoff
point. This filter can be used to increase or decrease clarity of a sound.

## Limiter

Note

This is the old limiter effect, and it is recommended to use the new
hard limiter effect instead. This effect is kept to
preserve compatibility, however it should be considered deprecated.

Here is an example of how this effect works: if the ceiling is set to -12 dB,
and the threshold is 0 dB, all samples going through get reduced by 12 dB.
This changes the waveform of the sound and introduces distortion.

## LowPassFilter

A "low-pass" filter attenuates frequencies higher than the cutoff point and
allows lower frequencies to pass unchanged. Low pass filters can be used to
simulate "muffled" sounds. For instance, underwater sounds, sounds blocked by
walls, or distant sounds.

## LowShelfFilter

A "low-shelf" filter controls the gain of all frequencies below the cutoff
point. This filter can be used to adjust the "strength" of a sound, by
increasing or decreasing the gain of the bass range.

## NotchFilter

A "notch" filter attenuates the frequencies at the cutoff point, and allows
frequencies outside of that point to pass unchanged. It is the opposite of the
band-pass filter. This filter can be used to give
more room for other sounds to play at the cutoff point. Because of how much it
attenuates frequencies, it can also be used to completely remove very specific
and undesired frequencies.

## Panner

Moves the sound to the left or right. Headphones are recommended when
configuring this effect.

Note

This effect may not be necessary with
AudioStreamPlayer2D and
AudioStreamPlayer3D, since they handle
panning automatically.

## Phaser

A "phaser" effect creates a copy that is out-of-phase and mixes back together
with the original. The copy is then modulated by an LFO
(low-frequency oscillator), which makes some frequencies cancel each other out
in interesting ways. The result of that is a series of peaks and troughs that
sweep across the spectrum. This effect can be used to create sci-fi effects or
Darth Vader-like voices.

## PitchShift

Allows the adjustment of the signal's pitch independently of its speed. All
frequencies can be raised or lowered with minimal effect on transients. This
effect can be useful to create unusually high or deep voices. Do note that
altering pitch can sound unnatural when pushed outside of a narrow window.

## Record

Stores audio data into an AudioStreamWAV.
One usage example of this effect is to record microphone input and save as a
WAV file.

## Reverb

A "reverb" effect plays a copy of the input audio back continuously, which
decays over a period of time, and creates a blurry echo effect
(or "reverberation"). Reverb is great to simulate sounds in different
kinds of spaces, which can range from small rooms to big caverns. This is
similar to delay, which has a less blurry sound to it. Using
reverb in conjunction with delay can create very natural sounding environments.

Reverb is commonly outputted from Area3Ds
(see Reverb buses).

## SpectrumAnalyzer

Plots the amplitude of the audio signal within specified frequency ranges. This
would typically be used for real-time audio visualization, like a spectrogram.
Visualizing voices can be a great way to draw attention to them without
increasing their volume. This effect does not alter audio.

Note

Accessing
AudioEffectSpectrumAnalyzerInstance
is necessary to make use of this effect. A demo project using this can be found
here [https://github.com/godotengine/godot-demo-projects/tree/master/audio/spectrum].

## StereoEnhance

Adjusts the gain of the left and right channels, and makes mono sounds stereo
through phase shift. This can be used to widen or narrow a sound. Headphones
are recommended when configuring this effect.
# Audio streams

## Introduction

As you might have already read in Audio buses, sound is sent to
each bus via an AudioStreamPlayer node. There are different kinds
of AudioStreamPlayers. Each one loads an AudioStream and plays it back.

## AudioStream

An audio stream is an abstract object that emits sound. The sound can come from
many places, but is most commonly loaded from the filesystem. Audio files can be
loaded as AudioStreams and placed inside an AudioStreamPlayer. You can find
information on supported formats and differences in Importing audio samples.

There are other types of AudioStreams, such as AudioStreamRandomizer.
This one picks a different audio stream from a list of streams each time it's played
back, and applies random pitch and volume shifting. This can be helpful for adding
variation to sounds that are played back often.

## AudioStreamPlayer

![../../_images/audio_stream_player.png](../../_images/audio_stream_player.png)

This is the standard, non-positional stream player. It can play to any bus.
In 5.1 sound setups, it can send audio to stereo mix or front speakers.

Playback Type is an experimental setting, and could change in future versions
of Godot. It exists so Web exports use Web Audio-API based samples instead of
streaming all sounds to the browser, unlike most platforms. This prevents the
audio from being garbled in single-threaded Web exports. By default, only the
Web platform will use samples. Changing this setting is not recommended, unless
you have an explicit reason to. You can change the default playback type
for the web and other platforms in the project settings under Audio > General
(advanced settings must be turned on to see the setting).

## AudioStreamPlayer2D

![../../_images/audio_stream_2d.png](../../_images/audio_stream_2d.png)

This is a variant of AudioStreamPlayer, but emits sound in a 2D positional
environment. When close to the left of the screen, the panning will go left.
When close to the right side, it will go right.

Note

Area2Ds can be used to divert sound from any AudioStreamPlayer2Ds they
contain to specific buses. This makes it possible to create buses with
different reverb or sound qualities to handle action happening in a
particular parts of your game world.

![../../_images/audio_stream_2d_area.png](../../_images/audio_stream_2d_area.png)

## AudioStreamPlayer3D

![../../_images/audio_stream_3d.png](../../_images/audio_stream_3d.png)

This is a variant of AudioStreamPlayer, but emits sound in a 3D positional
environment. Depending on the location of the player relative to the screen,
it can position sound in stereo, 5.1 or 7.1 depending on the chosen audio setup.

Similar to AudioStreamPlayer2D, an Area3D can divert the sound to an audio bus.

![../../_images/audio_stream_3d_area.png](../../_images/audio_stream_3d_area.png)

Unlike for 2D, the 3D version of AudioStreamPlayer has a few more advanced options:

### Reverb buses

Warning

This feature is not supported on the web platform if the AudioStreamPlayer's
playback mode is set to Sample, which is the default. It will only work if the
playback mode is set to Stream, at the cost of increased latency if threads
are not enabled.

See Audio playback in the Exporting for the Web documentation
for details.

Godot allows for 3D audio streams that enter a specific Area3D node to send dry
and wet audio to separate buses. This is useful when you have several reverb
configurations for different types of rooms. This is done by enabling this type
of reverb in the Reverb Bus section of the Area3D's properties:

![../../_images/audio_stream_reverb_bus.png](../../_images/audio_stream_reverb_bus.png)

At the same time, a special bus layout is created where each Area3D receives the
reverb info from each Area3D. A Reverb effect needs to be created and configured
in each reverb bus to complete the setup for the desired effect:

![../../_images/audio_stream_reverb_bus2.png](../../_images/audio_stream_reverb_bus2.png)

The Area3D's Reverb Bus section also has a parameter named Uniformity.
Some types of rooms bounce sounds more than others (like a warehouse), so
reverberation can be heard almost uniformly across the room even though the
source may be far away. Playing around with this parameter can simulate
that effect.

### Doppler

Warning

This feature is not supported on the web platform if the AudioStreamPlayer's
playback mode is set to Sample, which is the default. It will only work if the
playback mode is set to Stream, at the cost of increased latency if threads
are not enabled.

See Audio playback in the Exporting for the Web documentation
for details.

When the relative velocity between an emitter and listener changes, this is
perceived as an increase or decrease in the pitch of the emitted sound.
Godot can track velocity changes in the AudioStreamPlayer3D and Camera nodes.
Both nodes have this property, which must be enabled manually:

![../../_images/audio_stream_doppler.png](../../_images/audio_stream_doppler.png)

Enable it by setting it depending on how objects will be moved:
use Idle for objects moved using _process, or Physics
for objects moved using _physics_process. The tracking will
happen automatically.
# Sync the gameplay with audio and music

## Introduction

In any application or game, sound and music playback will have a slight delay. For games, this delay is often so small that it is negligible. Sound effects will come out a few milliseconds after any play() function is called. For music this does not matter as in most games it does not interact with the gameplay.

Still, for some games (mainly, rhythm games), it may be required to synchronize player actions with something happening in a song (usually in sync with the BPM). For this, having more precise timing information for an exact playback position is useful.

Achieving very low playback timing precision is difficult. This is because many factors are at play during audio playback:

- Audio is mixed in chunks (not continuously), depending on the size of audio buffers used (check latency in project settings).
- Mixed chunks of audio are not played immediately.
- Graphics APIs display two or three frames late.
- When playing on TVs, some delay may be added due to image processing.

The most common way to reduce latency is to shrink the audio buffers (again, by editing the latency setting in the project settings). The problem is that when latency is too small, sound mixing will require considerably more CPU. This increases the risk of skipping (a crack in sound because a mix callback was lost).

This is a common tradeoff, so Godot ships with sensible defaults that should not need to be altered.

The problem, in the end, is not this slight delay but synchronizing graphics and
audio for games that require it. Some helpers are available to obtain more
precise playback timing.

## Using the system clock to sync

As mentioned before, If you call AudioStreamPlayer.play(), sound will not begin immediately, but when the audio thread processes the next chunk.

This delay can't be avoided but it can be estimated by calling AudioServer.get_time_to_next_mix().

The output latency (what happens after the mix) can also be estimated by calling AudioServer.get_output_latency().

Add these two and it's possible to guess almost exactly when sound or music will begin playing in the speakers during _process():

```
var time_begin
var time_delay
func _ready():
    time_begin = Time.get_ticks_usec()
    time_delay = AudioServer.get_time_to_next_mix() + AudioServer.get_output_latency()
    $Player.play()
func _process(delta):
    # Obtain from ticks.
    var time = (Time.get_ticks_usec() - time_begin) / 1000000.0
    # Compensate for latency.
    time -= time_delay
    # May be below 0 (did not begin yet).
    time = max(0, time)
    print("Time is: ", time)
```

```
private double _timeBegin;
private double _timeDelay;
public override void _Ready()
{
    _timeBegin = Time.GetTicksUsec();
    _timeDelay = AudioServer.GetTimeToNextMix() + AudioServer.GetOutputLatency();
    GetNode("Player").Play();
}
public override void _Process(double delta)
{
    double time = (Time.GetTicksUsec() - _timeBegin) / 1000000.0d;
    time = Math.Max(0.0d, time - _timeDelay);
    GD.Print(string.Format("Time is: {0}", time));
}
```

In the long run, though, as the sound hardware clock is never exactly in sync with the system clock, the timing information will slowly drift away.

For a rhythm game where a song begins and ends after a few minutes, this approach is fine (and it's the recommended approach). For a game where playback can last a much longer time, the game will eventually go out of sync and a different approach is needed.

## Using the sound hardware clock to sync

Using AudioStreamPlayer.get_playback_position() to obtain the current position for the song sounds ideal, but it's not that useful as-is. This value will increment in chunks (every time the audio callback mixed a block of sound), so many calls can return the same value. Added to this, the value will be out of sync with the speakers too because of the previously mentioned reasons.

To compensate for the "chunked" output, there is a function that can help: AudioServer.get_time_since_last_mix().

Adding the return value from this function to get_playback_position() increases precision:

```
var time = $Player.get_playback_position() + AudioServer.get_time_since_last_mix()
```

```
double time = GetNode("Player").GetPlaybackPosition() + AudioServer.GetTimeSinceLastMix();
```

To increase precision, subtract the latency information (how much it takes for the audio to be heard after it was mixed):

```
var time = $Player.get_playback_position() + AudioServer.get_time_since_last_mix() - AudioServer.get_output_latency()
```

```
double time = GetNode("Player").GetPlaybackPosition() + AudioServer.GetTimeSinceLastMix() - AudioServer.GetOutputLatency();
```

The result may be a bit jittery due how multiple threads work. Just check that the value is not less than in the previous frame (discard it if so). This is also a less precise approach than the one before, but it will work for songs of any length, or synchronizing anything (sound effects, as an example) to music.

Here is the same code as before using this approach:

```
func _ready():
    $Player.play()
func _process(delta):
    var time = $Player.get_playback_position() + AudioServer.get_time_since_last_mix()
    # Compensate for output latency.
    time -= AudioServer.get_output_latency()
    print("Time is: ", time)
```

```
public override void _Ready()
{
    GetNode("Player").Play();
}
public override void _Process(double delta)
{
    double time = GetNode("Player").GetPlaybackPosition() + AudioServer.GetTimeSinceLastMix();
    // Compensate for output latency.
    time -= AudioServer.GetOutputLatency();
    GD.Print(string.Format("Time is: {0}", time));
}
```
# Recording with microphone

Godot supports in-game audio recording for Windows, macOS, Linux, Android and
iOS.

A simple demo is included in the official demo projects and will be used as
support for this tutorial:
https://github.com/godotengine/godot-demo-projects/tree/master/audio/mic_record.

You will need to enable audio input in the Audio > Driver > Enable Input project setting, or you'll just get empty audio files.

On iOS and iPadOS, it is also important to set the advanced Audio > General > iOS > Session Category setting to include Record or Play and Record.

## The structure of the demo

The demo consists of a single scene. This scene includes two major parts: the
GUI and the audio.

We will focus on the audio part. In this demo, a bus named Record with the
effect Record is created to handle the audio recording.
An AudioStreamPlayer named AudioStreamRecord is used for recording.

![../../_images/record_bus.png](../../_images/record_bus.png)

![../../_images/record_stream_player.png](../../_images/record_stream_player.png)

```
var effect
var recording
func _ready():
    # We get the index of the "Record" bus.
    var idx = AudioServer.get_bus_index("Record")
    # And use it to retrieve its first effect, which has been defined
    # as an "AudioEffectRecord" resource.
    effect = AudioServer.get_bus_effect(idx, 0)
```

```
private AudioEffectRecord _effect;
private AudioStreamSample _recording;
public override void _Ready()
{
    // We get the index of the "Record" bus.
    int idx = AudioServer.GetBusIndex("Record");
    // And use it to retrieve its first effect, which has been defined
    // as an "AudioEffectRecord" resource.
    _effect = (AudioEffectRecord)AudioServer.GetBusEffect(idx, 0);
}
```

The audio recording is handled by the AudioEffectRecord resource
which has three methods:
get_recording(),
is_recording_active(),
and set_recording_active().

```
func _on_record_button_pressed():
    if effect.is_recording_active():
        recording = effect.get_recording()
        $PlayButton.disabled = false
        $SaveButton.disabled = false
        effect.set_recording_active(false)
        $RecordButton.text = "Record"
        $Status.text = ""
    else:
        $PlayButton.disabled = true
        $SaveButton.disabled = true
        effect.set_recording_active(true)
        $RecordButton.text = "Stop"
        $Status.text = "Recording..."
```

```
private void OnRecordButtonPressed()
{
    if (_effect.IsRecordingActive())
    {
        _recording = _effect.GetRecording();
        GetNode("PlayButton").Disabled = false;
        GetNode("SaveButton").Disabled = false;
        _effect.SetRecordingActive(false);
        GetNode("RecordButton").Text = "Record";
        GetNode("Status").Text = "";
    }
    else
    {
        GetNode("PlayButton").Disabled = true;
        GetNode("SaveButton").Disabled = true;
        _effect.SetRecordingActive(true);
        GetNode("RecordButton").Text = "Stop";
        GetNode("Status").Text = "Recording...";
    }
}
```

At the start of the demo, the recording effect is not active. When the user
presses the RecordButton, the effect is enabled with
set_recording_active(true).

On the next button press, as effect.is_recording_active() is true,
the recorded stream can be stored into the recording variable by calling
effect.get_recording().

```
func _on_play_button_pressed():
    print(recording)
    print(recording.format)
    print(recording.mix_rate)
    print(recording.stereo)
    var data = recording.get_data()
    print(data.size())
    $AudioStreamPlayer.stream = recording
    $AudioStreamPlayer.play()
```

```
private void OnPlayButtonPressed()
{
    GD.Print(_recording);
    GD.Print(_recording.Format);
    GD.Print(_recording.MixRate);
    GD.Print(_recording.Stereo);
    byte[] data = _recording.Data;
    GD.Print(data.Length);
    var audioStreamPlayer = GetNode("AudioStreamPlayer");
    audioStreamPlayer.Stream = _recording;
    audioStreamPlayer.Play();
}
```

To playback the recording, you assign the recording as the stream of the
AudioStreamPlayer and call play().

```
func _on_save_button_pressed():
    var save_path = $SaveButton/Filename.text
    recording.save_to_wav(save_path)
    $Status.text = "Saved WAV file to: %s\n(%s)" % [save_path, ProjectSettings.globalize_path(save_path)]
```

```
private void OnSaveButtonPressed()
{
    string savePath = GetNode("SaveButton/Filename").Text;
    _recording.SaveToWav(savePath);
    GetNode("Status").Text = string.Format("Saved WAV file to: {0}\n({1})", savePath, ProjectSettings.GlobalizePath(savePath));
}
```

To save the recording, you call save_to_wav() with the path to a file.
In this demo, the path is defined by the user via a LineEdit input box.
# Text to speech

## Basic Usage

Basic usage of text-to-speech involves the following one-time steps:

- Enable TTS in the Godot editor for your project
- Query the system for a list of usable voices
- Store the ID of the voice you want to use

By default, the Godot project-level setting for text-to-speech is disabled, to avoid unnecessary overhead. To enable it:

- Go to Project > Project Settings
- Make sure the Advanced Settings toggle is enabled
- Click on Audio > General
- Ensure the Text to Speech option is checked
- Restart Godot if prompted to do so.

Text-to-speech uses a specific voice. Depending on the user's system, they might have multiple voices installed. Once you have the voice ID, you can use it to speak some text:

```
# One-time steps.
# Pick a voice. Here, we arbitrarily pick the first English voice.
var voices = DisplayServer.tts_get_voices_for_language("en")
var voice_id = voices[0]
# Say "Hello, world!".
DisplayServer.tts_speak("Hello, world!", voice_id)
# Say a longer sentence, and then interrupt it.
# Note that this method is asynchronous: execution proceeds to the next line immediately,
# before the voice finishes speaking.
var long_message = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur"
DisplayServer.tts_speak(long_message, voice_id)
# Immediately stop the current text mid-sentence and say goodbye instead.
DisplayServer.tts_stop()
DisplayServer.tts_speak("Goodbye!", voice_id)
```

```
// One-time steps.
// Pick a voice. Here, we arbitrarily pick the first English voice.
string[] voices = DisplayServer.TtsGetVoicesForLanguage("en");
string voiceId = voices[0];
// Say "Hello, world!".
DisplayServer.TtsSpeak("Hello, world!", voiceId);
// Say a longer sentence, and then interrupt it.
// Note that this method is asynchronous: execution proceeds to the next line immediately,
// before the voice finishes speaking.
string longMessage = "Lorem ipsum dolor sit amet, consectetur adipiscing elit, sed do eiusmod tempor incididunt ut labore et dolore magna aliqua. Ut enim ad minim veniam, quis nostrud exercitation ullamco laboris nisi ut aliquip ex ea commodo consequat. Duis aute irure dolor in reprehenderit in voluptate velit esse cillum dolore eu fugiat nulla pariatur";
DisplayServer.TtsSpeak(longMessage, voiceId);
// Immediately stop the current text mid-sentence and say goodbye instead.
DisplayServer.TtsStop();
DisplayServer.TtsSpeak("Goodbye!", voiceId);
```

## Requirements for functionality

Godot includes text-to-speech functionality. You can find these under the DisplayServer class.

Godot depends on system libraries for text-to-speech functionality. These libraries are installed by default on Windows, macOS, Web, Android and iOS, but not on all Linux distributions. If they are not present, text-to-speech functionality will not work. Specifically, the tts_get_voices() method will return an empty list, indicating that there are no usable voices.

Both Godot users on Linux and end-users on Linux running Godot games need to ensure that their system includes the system libraries for text-to-speech to work. Please consult the table below or your own distribution's documentation to determine what libraries you need to install.

### Distro-specific one-liners

Arch Linux | pacman -S speech-dispatcher festival espeakup

## Troubleshooting

If you get the error Invalid get index '0' (on base: 'PackedStringArray'). for the line var voice_id = voices[0], check if there are any items in voices. If not:

- All users: make sure you enabled Text to Speech in project settings
- Linux users: ensure you installed the system-specific libraries for text to speech

## Best practices

The best practices for text-to-speech, in terms of the ideal player experience for blind players, is to send output to the player's screen reader. This preserves the choice of language, speed, pitch, etc. that the user set, as well as allows advanced features like allowing players to scroll backward and forward through text. As of now, Godot doesn't provide this level of integration.

With the current state of the Godot text-to-speech APIs, best practices include:

- Develop the game with text-to-speech enabled, and ensure that everything sounds correct
- Allow players to control which voice to use, and save/persist that selection across game sessions
- Allow players to control the speech rate, and save/persist that selection across game sessions

This provides your blind players with the most flexibility and comfort available when not using a screen reader, and minimizes the chance of frustrating and alienating them.

## Caveats and Other Information

- Expect delays when you call tts_speak and tts_stop. The actual delay time varies depending on both the OS and on your machine's specifications. This is especially critical on Android and Web, where some of the voices depend on web services, and the actual time to playback depends on server load, network latency, and other factors.
- Non-English text works if the correct voices are installed and used. On Windows, you can consult the instructions in this article [https://www.ghacks.net/2018/08/11/unlock-all-windows-10-tts-voices-system-wide-to-get-more-of-them/] to enable additional language voices on Windows.
- Non-ASCII characters, such as umlaut, are pronounced correctly if you select the correct voice.
- Blind players use a number of screen readers, including JAWS, NVDA, VoiceOver, Narrator, and more.
- Windows text-to-speech APIs generally perform better than their equivalents on other systems (e.g. tts_stop followed by tts_speak immediately speaks the new message).
# Export

See also

This section is about exporting a build of your project. If you're trying
to export properties from a script, see GDScript exported properties or
C# exported properties.

- Exporting projects
- Exporting packs, patches, and mods
- Feature tags
- Exporting for Windows
- Exporting for Linux
- Exporting for macOS
- Exporting for Android
- Exporting for iOS
- Exporting for visionOS
- Exporting for the Web
- Manually changing application icon for Windows
- Running Godot apps on macOS
- Gradle builds for Android
- One-click deploy
- Exporting for dedicated servers
