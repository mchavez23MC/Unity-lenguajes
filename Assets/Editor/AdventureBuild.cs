using System;
using System.Linq;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;

public static class AdventureBuild
{
    static Sprite SpriteAt(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().FirstOrDefault();
    [MenuItem("Juego/Crear nivel sencillo y compilar Linux")]
    public static void Build()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var go=new GameObject("Aventura de plataformas"); var game=go.AddComponent<PlatformAdventure>();
        game.idle=SpriteAt("Assets/Slides/adventurer_idle.png");
        game.walk1=SpriteAt("Assets/Slides/adventurer_walk1.png");
        game.walk2=SpriteAt("Assets/Slides/adventurer_walk2.png");
        game.jump=SpriteAt("Assets/Slides/adventurer_jump.png");
        game.grass=SpriteAt("Assets/TileMap/Suelo/Cesped.png");
        game.dirt=SpriteAt("Assets/TileMap/Suelo/Tierra.png");
        game.cloud=SpriteAt("Assets/TileMap/Paisaje/Nube.png");
        game.jumpSound=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/Salto.wav");
        game.coinSound=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/RecogerVida.wav");
        game.hurtSound=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Sounds/Muerte.wav");
        if(game.idle==null || game.grass==null) throw new Exception("Faltan sprites del proyecto");
        EditorSceneManager.SaveScene(go.scene,"Assets/Scenes/Aventura.unity");
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/Aventura.unity",true)};
        PlayerSettings.productName="Aventura de plataformas";
        PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        var output=Environment.GetEnvironmentVariable("ADVENTURE_BUILD_OUTPUT");
        if(string.IsNullOrEmpty(output)) output="Builds/Linux/Aventura.x86_64";
        var report=BuildPipeline.BuildPlayer(new BuildPlayerOptions {scenes=new[]{"Assets/Scenes/Aventura.unity"},locationPathName=output,target=BuildTarget.StandaloneLinux64,options=BuildOptions.None});
        Debug.Log("ADVENTURE_BUILD_RESULT: "+report.summary.result+" / "+report.summary.totalErrors+" errores");
        if(report.summary.result!=BuildResult.Succeeded) throw new Exception("No se pudo compilar el juego");
    }
}
