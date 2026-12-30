#if UNITY_EDITOR
using UnityEditor;using UnityEditor.SceneManagement;using UnityEngine;
public static class ProtectoraProjectSetup{
 [MenuItem("LA PROTECTORA/Crear escena jugable")]
 public static void CreateScene(){var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);new GameObject("LA PROTECTORA - Bootstrap").AddComponent<GameBootstrap>();EditorSceneManager.SaveScene(scene,"Assets/Scenes/LaProtectora_Prototype.unity");EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene("Assets/Scenes/LaProtectora_Prototype.unity",true)};Debug.Log("Escena creada. Presioná Play.");}
}
#endif