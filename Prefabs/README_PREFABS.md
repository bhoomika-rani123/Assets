# Prefabs to Save in Unity

Unity `.prefab` files must be generated inside Unity Editor so their internal GUIDs match your project version. Create and drag these 2 prefabs here:

1. **`Player.prefab`**
   - Root empty GameObject: `Player`
   - Components on root: `CharacterController`, `PlayerController`, `PlayerHealth`, `TeamMember`, `EnergyTagger`
   - Child 1: `Capsule` (visual body, remove its `CapsuleCollider`)
   - Child 2: `Main Camera` at `(0, 1.6, 0)` with `FirstPersonCamera`

2. **`TrainingArena.prefab`** *(optional)*
   - Empty GameObject with `TrainingArenaBuilder` attached.
   - Right-click the component header → **Build Training Arena** to preview in Editor, then drag into this folder.
