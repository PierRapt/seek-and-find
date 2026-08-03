# Level creation

In this game, you would need to create new level to populate it. A lot have been automatize.

## Scene creation

Each level has it's own scene in Unity. You could technically copy-paste an already existing scene and modify it a bit, but let's review the full process of creation.

In the Project files, go into `Assets/Scenes`, right click and `Create > Scene`. Name it with a descriptif name, like **Level 1**.

Remove every objects present in the scene.

## Import prefab

In the Project files, go into `Assets/Prefabs`, and drag into the Object Hierachy the prefab **Level_Basis**. This will import in the level every global assets, like the player, the light, the UI, etc.

In the Project files, go into `Assets/Prefabs`, and drag into the Object Hierachy the prefab **Collectible**. This will import in the base collectible.

## Create the level

You can construct the level as you want with planes, cubes, ect.

## Add collectibles

In the object Hierarchy, right click on the prefab **Collectible** `Create Empty Parent` that you will rename as **Collectible**. This parent will hold every collectibles you place.

Now, each collectible you want to add, just copy-paste the base one in the parent, and place it in the scene.

## Add the scene to the game

Go into `File/Build Settings...`. You will see a list of scenes. Press **Add Open Scenes**, it will add your scene to the list. Place it in the right order (first the main menu, then the levels in order). For all the scene ID changed, update it also in the menu (see below)

## Update the menu

Open the scene `MainMenu`. Add the prefeb `Level Selection template` in `LevelSelection/Levels`. Rename it with a comprehensive name (like **Level 1**).

Open the prefab root you just renamed. In the `Level Selection` add the level scene ID associated in **Level ID**.

In the prefab root you just renamed, go into `Button/Text (TMP)`. In the **Text Input**, put the level name you want to be displayed on screen.

Select the prefab root you just renamed. Move it on the screen so it have a nice place.

## Make a tuto

If your created level is a tutorial, go into your new scene. In the hierarchy, go into `Level_Basis/TutoManager`. Here, add elements in **Tuto Texts**. They are the texts displayed during the level, when a certain amount of collectible has been collected.
