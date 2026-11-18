# Pointing-up gust

Point upward with a curled middle/ring/pinky/thumb to summon an upward wind spirit beneath the player. Hold the pose steadily for 0.15 seconds. A pose fires once; lower your hand for at least 0.12 seconds before trying again. A 1.5-second cooldown also prevents repeated activation.

The gust lasts 0.7 seconds. It starts a falling player moving upward, accelerates upward, and caps its own lift at 10 units/second. It preserves sideways movement and does not reduce a stronger upward launch from another mechanic. It stops when the player dies, respawns, or the ability component is disabled. Pausing prevents activation and freezes an existing gust.

## Open the current checkout

This work lives in the separate `TeamGame` Git checkout, on local branch `pointing-up-gust`. The original downloaded shop workspace is unchanged.

The branch starts from current main (`ea46cc6`) and integrates the published hand-tracking branch (`bc2bf58`, November 15) and platforming branch (`b76d889`). The reference video shows additional rotation/placement code that is not in those published branches. This feature uses the published 3D Rigidbody player and exposes a reusable event hook for the forthcoming controller.

## Show the gesture ability

1. Open the TeamGame project and `Assets/Scenes/PointingGustDemo.unity`, then press Play. The demo includes the existing Vuforia camera, MediaPipe HandLocator, HandGestures, and a visible camera preview.
2. Keep your hand inside the camera view. Curl the middle/ring/pinky/thumb and point your index finger upward steadily for about 0.15 seconds.
3. Show the wind spirit appearing under the player and lifting them. Lower your hand and repeat after the cooldown. Holding one pose does not continually retrigger it.
4. For the presentation, show the Console's POINTING message, the UpwardGust component's lift/duration/cooldown fields, and the passing gesture/physics tests.

Keyboard activation is disabled by default in the saved scenes. The optional Keyboard Preview checkbox on UpwardGust is a development aid; it is not the intended gesture control. Movement/jump controls still belong to the existing player controller.

If the camera preview is blank or there are Vuforia/camera errors, the physical gesture demonstration is not ready yet. Check camera permission, the Vuforia camera configuration, and the Console before presenting. Native physics and event wiring were tested; actual hand recognition needs a person in front of the camera.

A short presentation explanation: “I connected the pointing-up gesture event to an upward gust. It displays a wind spirit, lifts the player without taking over sideways movement, uses a cooldown to prevent repeated firing, and stops during death or respawn.”

If a scene needs rebuilding, choose **Tools → Gestures → Create Pointing Gust Playground**. For another player scene, choose **Tools → Gestures → Add Pointing Gust to Current Player**, assign the HandGestures source, then save.

## Connect the newer controller

Add `UpwardGust` to the GameObject containing the player's **3D Rigidbody**. Assign `Assets/Sprites/miscellanous/wind.png` to its Wind Sprite field. Add `PointingGustBinding` and assign the scene's `HandGestures`. The binding subscribes to `OnPointingUp` only while enabled and removes its listener on disable, avoiding duplicate events after reloads.

Alternatively, wire the HandGestures **On Pointing** UnityEvent directly to `UpwardGust.ActivateGust()`. Use either the binding or an Inspector listener, not both. `TryActivate()` returns whether an attempt succeeded. `CancelGust()` stops the effect and lift immediately; custom death/respawn controllers should call it. The existing PlayerRespawn integration already does.

The new ability is separate from peace-sign and open-hand actions. Their existing events remain available for the teammate implementing those mechanics. No real-money or shop purchase logic is introduced by this feature.

Tuning is on the `UpwardGust` component: duration, acceleration, launch speed, rise cap, cooldown, wind sprite, and keyboard-preview toggle. The visual uses the team's wind drawing with a small procedural face; no third-party character asset is required.

## Validation

All 10 tests passed in Unity 6000.3.10f1: five EditMode recognition-gate tests and five PlayMode physics tests. They cover a stable pose, a held gesture firing once, tracking jitter, release/retrigger, Rigidbody lift, rise-speed cap, duration, cooldown, lateral movement, pause/death rejection, and cancellation. The live playground was also checked: the pointing-up UnityEvent activated the gust through its binding, the game advanced, and a mid-gust camera capture showed the player lifted with the wind spirit. Unity reported no compilation failures or current Console errors. Actual webcam recognition and the team's 6000.3.22f1 editor remain hands-on checks.

The platforming branch contained unresolved conflict markers in Mobile_RPAsset.asset. These were resolved using the existing HEAD-side prefilter values, and Unity reimported the asset without errors.

Local editor-control tooling, hydrated Git LFS objects, and editor-version adjustments are local setup, not ability changes. Keep the team's editor/package versions when merging or cherry-picking the feature.
