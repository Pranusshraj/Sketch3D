# Sketch 3D — VR Brush (Unity)

**Short description**
Sketch 3D is a Unity VR drawing app that lets users paint in 3D space using a grabbable pen. It supports an in-world color palette and an adjustable brush size.

**Features**
- Real-time 3D brush strokes (LineRenderer-based)
- Grabbable pen using XR Interaction Toolkit
- In-world color buttons to change brush color
- Scrollbar to adjust brush width
- Walkthrough video: (link in project report)

**Requirements**
- Unity (recommended: 2020.3 LTS or later — project uses Unity XR namespaces)
- XR Interaction Toolkit
- Oculus integration or appropriate VR SDK (project reads `Oculus_CrossPlatform_SecondaryIndexTrigger`)
- A VR headset & controllers

**How to run**
1. Open the Unity project and load the main scene.
2. Ensure XR setup: enable XR plugin (Oculus/other) and configure XR rig.
3. Make sure Input axis `Oculus_CrossPlatform_SecondaryIndexTrigger` is present (or adapt code to new Input System).
4. In the scene, connect references:
   - Assign `linePrefab` and `material` on the Pen script.
   - Assign `materialToChange` for the color buttons.
   - Link `Scrollbar` to `AdjustLineWidth.penController`.
5. Enter Play mode in editor with headset connected (or build & deploy to headset).
6. Controls: Grab the pen (use controller grab), press index trigger to draw, use color buttons to change color, use scrollbar to change thickness.

**Future / TODO**
- Add advanced color picker, gesture controls, real-world object integration, and collaborative sessions (as outlined in the report).


APK link : https://drive.google.com/file/d/1_WiH4t_BtShmv_SOc16IFyZGzYLJWwfb/view?usp=drive_link
