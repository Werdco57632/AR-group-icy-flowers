# Pointing-up gust

Point upward with a curled middle/ring/pinky/thumb to summon an upward wind spirit beneath the player. Hold the pose steadily for 0.15 seconds. A pose fires once; lower your hand for at least 0.12 seconds before trying again. A 1.5-second cooldown also prevents repeated activation.

The gust lasts 0.7 seconds. It starts a falling player moving upward, accelerates upward, and caps its own lift at 10 units/second. It preserves sideways movement and does not reduce a stronger upward launch from another mechanic. It stops when the player dies, respawns, or the ability component is disabled. Pausing prevents activation and freezes an existing gust.

## Open the current checkout

This work lives in the separate `TeamGame` Git checkout, on local branch `pointing-up-gust`. The original downloaded shop workspace is unchanged.

The branch starts from current main (`ea46cc6`) and integrates the published hand-tracking branch (`bc2bf58`, November 15) and platforming branch (`b76d889`). The reference video shows additional rotation/placement code that is not in those published branches. This feature uses the published 3D Rigidbody player and exposes a reusable event hook for the forthcoming controller.

## Try it

- Open `Assets/Scenes/PointingGustDemo.unity` when generated, then press Play.
- Move with A/D or arrow keys, jump with Space, and press **G** to preview the gust without a camera. The higher platforms require the extra lift.
- The playground is a keyboard preview. For real recognition, use the configured `HandTrackingTest` scene with a working Vuforia camera. `Level1_Village` supports G and can receive a `HandGestures` source once its camera/recognizer is integrated.
- If the scene has not been generated, choose **Tools → Gestures → Create Pointing Gust Playground**. For another player scene, choose **Tools → Gestures → Add Pointing Gust to Current Player**, then save the scene.

## Connect the newer controller

Add `UpwardGust` to the GameObject containing the player's **3D Rigidbody**. Assign `Assets/Sprites/miscellanous/wind.png` to its Wind Sprite field. Add `PointingGustBinding` and assign the scene's `HandGestures`. The binding subscribes to `OnPointingUp` only while enabled and removes its listener on disable, avoiding duplicate events after reloads.

Alternatively, wire the HandGestures **On Pointing** UnityEvent directly to `UpwardGust.ActivateGust()`. Use either the binding or an Inspector listener, not both. `TryActivate()` returns whether an attempt succeeded. `CancelGust()` stops the effect and lift immediately; custom death/respawn controllers should call it. The existing PlayerRespawn integration already does.

The new ability is separate from peace-sign and open-hand actions. Their existing events remain available for the teammate implementing those mechanics. No real-money or shop purchase logic is introduced by this feature.

Tuning is on the `UpwardGust` component: duration, acceleration, launch speed, rise cap, cooldown, wind sprite, and keyboard-preview toggle. The visual uses the team's wind drawing with a small procedural face; no third-party character asset is required.

## Validation

All 10 tests passed in Unity 6000.3.10f1: five EditMode recognition-gate tests and five PlayMode physics tests. They cover a stable pose, a held gesture firing once, tracking jitter, release/retrigger, Rigidbody lift, rise-speed cap, duration, cooldown, lateral movement, pause/death rejection, and cancellation. The live playground was also checked: the pointing-up UnityEvent activated the gust through its binding, the game advanced, and a mid-gust camera capture showed the player lifted with the wind spirit. Unity reported no compilation failures or current Console errors. Actual webcam recognition and the team's 6000.3.22f1 editor remain hands-on checks.

The platforming branch contained unresolved conflict markers in Mobile_RPAsset.asset. These were resolved using the existing HEAD-side prefilter values, and Unity reimported the asset without errors.

Local editor-control tooling, hydrated Git LFS objects, and editor-version adjustments are local setup, not ability changes. Keep the team's editor/package versions when merging or cherry-picking the feature.
