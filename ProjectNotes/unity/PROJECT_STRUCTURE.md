# Suggested Unity Project Structure

Assets/
  _Project/
    Art/
      Characters/
      Environments/
      UI/
      VFX/
    Audio/
      Music/
      SFX/
      Voice/
    Materials/
    Prefabs/
      Characters/
      Environment/
      NPC/
      UI/
    Scenes/
      Bootstrap.unity
      MainMenu.unity
      StarterVillage.unity
      Learning.unity
    Scripts/
      Domain/
        Learning/
        Progression/
        Quests/
      Application/
        UseCases/
        Interfaces/
      Infrastructure/
        Api/
        Audio/
        Persistence/
      Presentation/
        UI/
        Gameplay/
        NPC/
      Bootstrap/
    ScriptableObjects/
      GameConfig/
      LocalContent/
    Tests/
      EditMode/
      PlayMode/

Packages/
ProjectSettings/

## Notes
- Keep Unity-generated `Library/`, `Temp/`, `Obj/`, `Build/` out of version control.
- Use Addressables when asset/content delivery complexity justifies it.
- Prefer URP for stylized mobile 3D; profile on target devices early.
- Keep UI legible and lightweight.
