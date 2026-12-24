#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using GravityScrapper;

public static class GravityScrapperSceneBuilder
{
    [MenuItem("Tools/Gravity Scrapper/Create Demo Scene")]
    public static void CreateScene()
    {
        var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        RenderSettings.ambientLight = new Color(0.22f, 0.28f, 0.38f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(0.025f, 0.035f, 0.07f);
        RenderSettings.fogDensity = 0.012f;

        var session = new GameObject("Game Session");
        session.AddComponent<GameSession>();

        var ground = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        ground.name = "Shattered Asteroid";
        ground.transform.position = new Vector3(0, -9, 0);
        ground.transform.localScale = new Vector3(55, 9, 55);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.12f, 0.16f, 0.23f), 0.1f);
        ground.AddComponent<Rigidbody>().isKinematic = true;

        for (int i = 0; i < 26; i++)
        {
            Vector3 p = new Vector3(Random.Range(-22f,22f), Random.Range(-2f,5f), Random.Range(-22f,22f));
            if (p.magnitude < 7f) p.x += 10f;
            var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rock.name = "Floating Boulder";
            rock.transform.position = p;
            rock.transform.localScale = Vector3.one * Random.Range(1f, 3.5f);
            rock.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.16f,0.2f,0.29f), 0f);
            var rb = rock.AddComponent<Rigidbody>(); rb.mass = 8f; rb.useGravity = false;
            rb.AddTorque(Random.insideUnitSphere * 0.5f);
        }

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Scrapper Mech";
        player.transform.position = new Vector3(0, 2, -3);
        player.transform.localScale = new Vector3(1.1f, 1.35f, 0.9f);
        player.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.12f,0.55f,0.62f), 0.65f);
        var body = player.AddComponent<Rigidbody>(); body.mass = 3f;
        var mech = player.AddComponent<MechController>();
        player.AddComponent<OreMagnet>();
        var intake = new GameObject("Ore Intake"); intake.transform.SetParent(player.transform); intake.transform.localPosition = new Vector3(0,0,-0.65f);
        player.GetComponent<OreMagnet>().intake = intake.transform;

        var camObj = Camera.main ? Camera.main.gameObject : new GameObject("Main Camera");
        camObj.tag = "MainCamera";
        var cam = camObj.GetComponent<Camera>(); if (!cam) cam = camObj.AddComponent<Camera>();
        camObj.transform.position = player.transform.position + new Vector3(0,3,-6);
        var orbit = camObj.GetComponent<ThirdPersonCamera>(); if (!orbit) orbit = camObj.AddComponent<ThirdPersonCamera>();
        orbit.target = player.transform;

        var drill = player.AddComponent<PlasmaDrill>(); drill.aimCamera = cam;

        for (int i = 0; i < 12; i++)
        {
            Vector3 p = new Vector3(Random.Range(-16f,16f), Random.Range(-1f,4f), Random.Range(-16f,16f));
            if (Vector3.Distance(p, player.transform.position) < 6f) p.x += 9f;
            var vein = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            vein.name = "Glowing Crystal Vein";
            vein.transform.position = p;
            vein.transform.localScale = Vector3.one * Random.Range(1f,1.8f);
            vein.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.12f,0.8f,1f), 1.2f);
            vein.AddComponent<OreVein>();
        }

        var ui = new GameObject("Mobile HUD");
        var hud = ui.AddComponent<MobileGameUI>();
        hud.mech = mech; hud.orbitCamera = orbit; hud.drill = drill; hud.magnet = player.GetComponent<OreMagnet>();

        var light = Object.FindObjectOfType<Light>();
        if (light) { light.intensity = 1.35f; light.color = new Color(0.65f,0.82f,1f); light.transform.rotation = Quaternion.Euler(45,35,0); }

        string dir = "Assets/GravityScrapper/Scenes";
        if (!AssetDatabase.IsValidFolder(dir)) AssetDatabase.CreateFolder("Assets/GravityScrapper", "Scenes");
        EditorSceneManager.SaveScene(scene, dir + "/GravityScrapper_Demo.unity");
        Selection.activeGameObject = player;
        Debug.Log("Gravity Scrapper demo scene created. Press Play to mine!");
    }

    static Material MakeMaterial(Color color, float emission)
    {
        var m = new Material(Shader.Find("Standard"));
        m.color = color;
        if (emission > 0f) { m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor", color * emission); }
        return m;
    }
}
#endif
