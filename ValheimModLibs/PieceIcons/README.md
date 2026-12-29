# PieceIcons

Build menu icons for pieces made at runtime, rendered from the pieces' own meshes and materials.

- `IconRenderer.RenderAll((prefab, behind) pairs, warn)`: each seen from its front (-z) or from behind. Once, after the prefabs are made (it may run inside `ZNetScene.Awake`). Sets
  `Piece.m_icon` of each; what fails keeps its icon and is told to `warn`. Does nothing on a dedicated server.

The rig draws a copy of the piece's switched-on mesh renderers far below the world, on a layer the game gives no name,
orthographic, on black and on white, and makes the icon's alpha from the two: see-through pieces (crystal) come out
see-through. The game's sun, fog, ambient and wetness are set aside for the one render and put back.

Merged into the consuming mod with ILRepack like every library here. Consumer: EliteBuildingPieces. It started as a copy
of Broadside's `Pieces/KwIcon*` (Broadside keeps its own, which also caches the icons of saved ships) and is to replace
them there.
