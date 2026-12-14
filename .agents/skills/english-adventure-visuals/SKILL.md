---
name: english-adventure-visuals
description: Design, implement or review English Adventure World's Unity menus, HUD, learning screens, mockup-based UI and stylized 3D assets for Android.
---

# English Adventure Visuals

Read the project brief, relevant GDD section and current scene, prefab or asset before designing. Use the matching entries in [sources.md](references/sources.md). Apply unslop-anything during UI design and review.

Start with the player's next action, what must stay visible and how the result will be verified. For new screens or assets, agree on a visual direction through the existing project brief or a focused reference. Keep the current cartoon fantasy direction and validate a representative screen or asset before extending it across the village.

## Unity UI

- Use the project's uGUI and verify APIs against the installed Unity and package versions. Reuse the existing input, safe-area and navigation behavior.
- Keep Starter Village's center clear for movement, landmarks and NPCs. Put frequent touch controls within reach. Show actions such as **Gặp Mira** where and when the player can use them.
- For lesson screens, prioritize the prompt, answer controls and feedback. Keep Vietnamese diacritics and English lesson text readable, including long strings. Use text or icons alongside color for correct and incorrect feedback.
- When building from a mockup, separate backgrounds, frames and buttons into editable layers. Keep labels, values and input live in Unity. Use 9-slice for stretchable sprite frames when appropriate. Preserve source artwork separately from sprites imported into `Assets/`.
- Verify the main task and applicable pressed, focus, disabled, loading or error states. Check landscape on a compact Android screen and a wider screen, including safe area, touch, text wrapping and contrast over the moving world. Use Editor captures for layout and an Android run for device claims.

## Blender to Unity

- Before modeling, record silhouette from the gameplay camera, size in meters, pivot, whether collision or animation is needed, and triangle, material and texture budgets for that asset.
- Block out one representative asset. Check topology, normals, UVs, material slots and missing textures, then export through an importer the Unity project supports. Keep the editable source outside Unity's `Assets/`.
- Re-import and check scale, axes, pivot, silhouette and URP materials in the target Unity scene. Check collision, LODs and clips when relevant. Record measurements and distinguish a Blender preview from a Unity runtime result.

If the Editor, importer or target device is unavailable, report the checks that ran and the remaining validation before considering the task done.
