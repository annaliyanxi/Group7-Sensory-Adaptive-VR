# Group 7 | Sensory-Adaptive VR

Unity indoor navigation project. The environment branch starts from a VR practice template.
Open the repository root in Unity 2022.3.61f1. The target headset and shared API are pending team confirmation.

## Local setup

1. In Unity Hub, add the folder containing Assets, Packages and ProjectSettings.
2. Open it with Unity 2022.3.61f1 and allow the first import to finish.
3. Open Assets/Scenes/MainEnvironment.unity for the campus demo. It is build index 0. SampleScene is disabled.
4. Check Console before Play Mode. Verify tracking and movement on the target device before declaring support.

The template uses URP 14.0.12, XR Interaction Toolkit 3.1.2, OpenXR 1.14.2 and Input System 1.14.0.
Neither sample scene is the final indoor environment.

## Module ownership

- Member 1 builds the indoor scene, XR locomotion, lighting and ambient audio.
- Member 2 controls visual clutter and moving distractions.
- Member 3 owns landmarks, signs and destination selection.
- Member 4 monitors navigation, executes adaptations and logs outcomes.

The team designs and tests the shared decision engine. Keep environment complexity
separate from the support level returned by the engine.

## Collaboration

Branch from develop and open pull requests into develop. Reserve main for stable builds.
Use separate test scenes and prefabs. Coordinate edits to the main scene.
Commit Assets with .meta files, Packages and ProjectSettings together.

## Desktop locomotion check

Open Assets/Scenes/EnvironmentTest.unity and enter Play Mode. Focus Game.
Hold Left Shift and W together to drive the simulated left stick toward the teal wall.
Keep Left Shift held when releasing W, then use S to back away. HMD-only movement
does not test the CharacterController. V resets simulated tracking. R changes mouse mode.

For an automated run, with the Editor already open and stopped, create an empty
Temp/RunEnvironmentWalkTest file in the project root. Enter Play Mode with Game
focused and leave mouse and keyboard idle. The test consumes the flag and logs
[WalkTest] in Console. Expect pass=True, a front boundary near 2 m, backward
movement and less than 5 cm drift over one second.
Keep Game focused until two [TurnTest] entries (45 and 90 degrees) and a
[TeleportTest] appear. Expect pass=True and landing error below 0.15 m.
For manual checks hold Space and tap D for a right snap turn. With Space held,
hold W to aim at clear ground and release W to teleport. Stop Play Mode after testing.
The wall and input fixture are Editor-only. Verify the actual headset separately.

## Campus layout (Phase 3)

Open Assets/Scenes/MainEnvironment.unity directly in Unity. Keep EnvironmentTest
for isolated regression checks. The Group 7 creation tool skips existing outputs.
The original build scene list has not been changed.

The 28 x 24 m floor uses +Z as north. Spawn at (0, 0, -10), walk north to
(0, 0, 0), then west or east to the door axis at X = -8 or +8. Turn north or
south through the opening. Provisional destination trigger centres in metres:

| Trigger | X | Y | Z |
| --- | ---: | ---: | ---: |
| Destination_Library | -8 | 1 | 6 |
| Destination_Cafeteria | -8 | 1 | -6 |
| Destination_Classroom_A | 8 | 1 | 6 |
| Destination_Classroom_B | 8 | 1 | -6 |

Each room has a SignAnchor and an 8 x 2 x 7 m trigger. Confirm IDs and arrival
handling with Members 3 and 4 before integration. No tracking or signs are implemented.
The initial capsule sweep checked four centreline routes (0.25 m radius, 1.8 m
total height). After furnishing, repeat the routes with the simulated controller,
verify door edges and arrival events, and check teleport targets and headset comfort.

## Member 1 lighting

Open Assets/Scenes/MainEnvironment.unity. The Directional Light has a CampusLighting
component (Group7.Environment). It owns the key light and the three Trilight ambient
colours in this scene. Keep one active controller per loaded campus. The original
light values are captured when the component is enabled.

In Play Mode focus Game, press F6 for Soft, F7 for Normal or F8 to reset.
Editor shortcuts can be disabled on the component. Normal starts at 0.68 direct
intensity. Soft scales this to 0.374 and the ambient colours to 82 percent.
These are prototype values and need headset review. The full-range transition
takes 1.5 seconds at normal frame rates. Large frame steps are capped.

Member 4 can reference CampusLighting in the Inspector and call
SetLightingIntensity(float), SetSoft(), SetNormal() or ResetLighting().
The normalized scale runs from 0 (Soft) to 1 (Normal). Finite inputs are clamped.
NaN and infinity are ignored. GetLightingIntensity() reports the interpolated
level and TargetIntensity reports the requested level. SupportLevel mapping
and adaptation cooldown remain outside this component.

To run the one-shot check, create an empty Temp/RunCampusLightCheck file while
the Editor is open and stopped. Enter Play Mode in MainEnvironment and leave
the controls idle until Console shows [Lighting] pass=True. The check exercises
clamping, invalid input, gradual dimming, a mid-transition reset and restoration.
Stop Play Mode before making scene edits.

## Surface maintenance

The generated floor texture includes shadows from fixed furniture colliders.
After altering fixed layout or floor scale, use Group 7 > Apply Campus Surfaces
on a saved MainEnvironment scene. This rewrites generated textures and furniture UVs
and restores the baseline lighting. Review the material and scene diff before merging.
Keep moving distractions out of this bake. The window gradient simulates frosted
glass and does not render a view outdoors.

### Campus Ambience (Member 1)

MainEnvironment uses four original synthesized 20-second mono loops in Assets/CampusAudio.
The AudioListener selects a track inside each Destination box. Both classrooms share
one track. The corridor plays outside these boxes. Only ambience volume changes.
CampusAmbience.SetAmbientVolume accepts 0 to 1. GetAmbientVolume returns the target
even while muted. SetMuted preserves it and ResetAudio restores 0.5 and unmutes.

In Editor Play Mode focus Game View and use F9/F10 to lower/raise volume by 0.1,
F11 to toggle mute and F12 to reset. Walk through each destination and return to
the corridor. Listen for a smooth transition and check the loop beyond 20 seconds.
For a one-shot automated check create Temp/RunCampusAudioCheck before Play.
Expect [AudioTest] pass=True playing=4/4. The check samples box centers without
moving the XR rig. It does not measure physical output or headset comfort.

### CampusConfiguration (Member 1)

In MainEnvironment select Campus Ambience > Campus Configuration. The Inspector
holds both controller references and three editable presets. Initial demo values
are normalized targets, pending team review. High keeps the normal light ceiling.

| Editor key | EnvironmentComplexity | Lighting | Ambient volume |
| --- | --- | --- | --- |
| F1 | Low (0) | 0.2 | 0.2 |
| F2 | Medium (1, startup) | 1 | 0.5 |
| F3 | High (2) | 1 | 0.75 |

Use Group7.Environment.CampusConfiguration after scene initialization. Check IsReady
before calling SetEnvironmentComplexity(int). Invalid levels are ignored.
SetLightingIntensity(float) and SetAmbientVolume(float) each override one channel
across preset changes. Finite values clamp to 0..1. Call ClearOverrides() (F4)
to reapply the selected preset while retaining mute. SetMuted(bool) controls
ambience only. ResetEnvironment() (F5) selects Medium, clears overrides and unmutes.
GetLightingIntensity() reads the current fade position. GetAmbientVolume() reads
the target before mute. Read IsMuted and GetEnvironmentComplexity() separately.
SupportLevel belongs to the shared adaptation logic. This component makes no AI decisions.
Use this API for adaptation. Direct controller calls and F6-F12 are diagnostic
controls that bypass override tracking and can change a channel independently.

Create Temp/RunCampusConfigCheck before Play to test the shipped defaults.
Expect [ConfigTest] pass=True. For a manual check press F11 then F1 and F3.
Lighting should change while ambience stays muted. F5 should restore Medium audio.

### Campus Controls

In MainEnvironment Play Mode look right of the entrance. Campus Ambience creates
a world-space canvas with XR and mouse raycasters. Use the existing EventSystem.
In the Editor focus Game View and press P before moving the mouse to pause
simulator mouse look and translation. Press P again to restore them.
Select Low to check both targets reach 20%. The +/- buttons change targets by
10 percentage points and set independent overrides. Use preset clears both
overrides, including adaptive ones. Reset returns to Medium and unmutes.
For a one-shot button event test create Temp/RunCampusPanelCheck before Play.
Expect [PanelTest] pass=True and pointer mode enabled with the simulator.
On hardware, verify ray hover, select, readability and comfort at the entrance.

### Environment data for the shared controller (proposed mapping)

Read CampusConfiguration on the Unity main thread after Start. Sample at the
controller's decision interval. No polling loop, AI rules or shared types are
installed by Member 1. The controller owns timing and any conversion to its schema.

```csharp
// environment is a serialized Group7.Environment.CampusConfiguration reference.
if (environment && environment.TryGetEnvironmentState(out var sample))
{
    Debug.Log(JsonUtility.ToJson(sample)); // Demo only
}
```

- Skip missing samples (false). Zero is a valid Low complexity or silent level.
- environmentComplexity uses Low 0, Medium 1, High 2, independent of SupportLevel.
- ambientSoundLevel is the normalized target after mute. It is not measured SPL
  or the instantaneous output of an AudioSource during a crossfade.
- ambientVolumeTarget retains the pre-mute target. isMuted identifies explicit mute.
- lightingIntensity is the normalized current fade position. lightingTarget is
  the requested position. Zero still provides soft illumination.
- lightingOverridden and volumeOverridden report per-channel preset locks.
  Both panel and external API writes can set them. They do not identify the author.
- ResetEnvironment restores Medium, clears locks and unmutes. Samples are values
  and remain unchanged after later writes. No sample history is retained.

Create Temp/RunCampusStateCheck before Play in MainEnvironment to exercise a mock
consumer, JSON round-trip, mute, overrides, reset and missing references.
Look for [StateTest] pass=True. Live controller integration is still pending.
