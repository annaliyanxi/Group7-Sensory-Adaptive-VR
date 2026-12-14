# Group 7 | Sensory-Adaptive VR

Unity indoor navigation project. This initial commit contains repository setup only.
The Unity project, headset target and shared API are pending team confirmation.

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
