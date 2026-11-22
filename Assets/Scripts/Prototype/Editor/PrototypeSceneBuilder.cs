using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace Roguelite.Prototype.Editor
{
    public static class PrototypeSceneBuilder
    {
        [MenuItem("Tools/Roguelite/Setup Prototype Scene")]
        public static void SetupCurrentScene()
        {
            const string targetScenePath = "Assets/Scenes/SampleScene.unity";
            Scene scene = SceneManager.GetActiveScene();
            if (!scene.IsValid() || scene.path != targetScenePath)
            {
                scene = EditorSceneManager.OpenScene(targetScenePath, OpenSceneMode.Single);
            }

            // Ensure Main Camera has URP PixelPerfectCamera + PixelCameraController
            Camera mainCam = Camera.main;
            if (mainCam == null)
            {
                var camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                mainCam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }

            mainCam.transform.position = new Vector3(0f, 0f, -10f);
            mainCam.orthographic = true;
            mainCam.orthographicSize = (PixelCameraController.DefaultRefHeight * 0.5f) / PixelSpriteFactory.PixelsPerUnit;
            mainCam.allowHDR = false;
            mainCam.allowMSAA = false;
            mainCam.allowDynamicResolution = false;
            mainCam.backgroundColor = new Color(0.07f, 0.08f, 0.12f, 1f);

            PixelPerfectCamera pp = mainCam.GetComponent<PixelPerfectCamera>();
            if (pp == null)
            {
                pp = mainCam.gameObject.AddComponent<PixelPerfectCamera>();
            }

            pp.assetsPPU = PixelSpriteFactory.PixelsPerUnit;
            pp.refResolutionX = PixelCameraController.DefaultRefWidth;
            pp.refResolutionY = PixelCameraController.DefaultRefHeight;
            pp.gridSnapping = PixelPerfectCamera.GridSnapping.PixelSnapping;
            pp.cropFrame = PixelPerfectCamera.CropFrame.Windowbox;

            if (mainCam.GetComponent<PixelCameraController>() == null)
            {
                mainCam.gameObject.AddComponent<PixelCameraController>();
            }

            // Ensure PrototypeBootstrap exists in scene
            PrototypeBootstrap bootstrap = Object.FindFirstObjectByType<PrototypeBootstrap>();
            if (bootstrap == null)
            {
                var bootGo = new GameObject("PrototypeBootstrap");
                bootGo.AddComponent<PrototypeBootstrap>();
            }

            QualitySettings.antiAliasing = 0;
            QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene);
        }
    }
}
