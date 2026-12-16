using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;

public class SmokeClass : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] GameObject Smoke;
    public SpriteRenderer spriteRenderer;

    [Header("Movement Variables")]
    public Vector2 randDir;
    public float randRange; //
    public float xVel;
    public float yVel;
    public float minVel;
    public float velAdjuster; //

    [Header("Transparency Variables")]
    float alphaDecreaser;
    public float currAlpha;
    public float alphaDecreaserIncrement; //

    [Header("Sreading Variables")]
    public float spreadDecrease; //
    public float randSpawnRange; //
    public int ChildrenSpawned;
    public int MaxAmmountOfChildren;

    public float randDirAmmountRotated;
    public float VelAdjusterAmmountRotated;
    public float alphaDecreaserIncrementAmmountRotated;
    public float spreadDecreaseAmmountRotated;
    public float randSpawnRangeAmmountRotated;

    #region
    [Header("GPUInstancing")]
    public Material material;

    List<Particle> instances = new List<Particle>();
    List<Matrix4x4> matrices = new List<Matrix4x4>();
    RenderParams rp;
    Mesh mesh;

    public int limit = 100;
    public int particleCount;
    public struct Particle
    {
        public Vector3 position;
        public Vector2 windInfluence;

        public float RandomnessOfSpread;
    }

    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void SetUpMeshesAndParams()
    {
        if (mesh == null)
        {
            GameObject primitive = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            mesh = primitive.GetComponent<MeshFilter>().sharedMesh;
            Destroy(primitive);
        }

        material.enableInstancing = true;

        rp = new RenderParams(material);
        rp.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        rp.receiveShadows = false;

        for (int i = 0; i < limit; i++)
        {
            instances.Add(new Particle { position = new Vector3(-4, 2, -3), windInfluence = new Vector2(0, 0) });
            SystemManager.smokes.Add(Smoke);
        }
    }

    void ParticleBehaviour()
    {
        matrices.Clear();

        for(int i = 0; i < instances.Count; i++)
        {
            Particle particle = instances[i];

            particle.position = CalculateNewPos(particle.position, GetRandomValues());

            instances[i] = particle;

            matrices.Add(Matrix4x4.TRS(particle.position, Quaternion.identity, Vector3.one * 0.02f));
        }
        Graphics.RenderMeshInstanced(rp, mesh, 0, matrices);

    }
    void Start()
    {
        particleCount = 0;
        SetUpMeshesAndParams();
    }

    // Update is called once per frame
    void Update()
    {
        if(SystemManager.simulationRunning)
        ParticleBehaviour();

        Debug.Log(WindSystem.windInfluence);
    }


    public void SetUpBodiesAndValues()
    {
        minVel = 0f;
        velAdjuster = 0.05f;


        randRange = 0.005f; //which direction it moves

        randSpawnRange = 0.001f; //how far it spawns from the smoke particle it spawns from

        alphaDecreaser = 0.0025f; //based off movement speed
        alphaDecreaserIncrement = 0.0075f;

        spreadDecrease = 0.1f; //how much alpha is decreased from new smoke particle
        ChildrenSpawned = 0;
        MaxAmmountOfChildren = 6;
    }

    public void ManageTransparency(SpriteRenderer sp)
    {
        currAlpha = sp.color.a - alphaDecreaser;
        sp.color = new Color(1, 1, 1, currAlpha);

        alphaDecreaser = (alphaDecreaserIncrement * GetMagnitude(xVel, yVel) + UnityEngine.Random.Range(0, 0.001f));
    }

    public Vector2 GetRandomValues()
    {
        float randomnessX = UnityEngine.Random.Range(-randRange, randRange);
        float randomnessY = UnityEngine.Random.Range(-randRange, randRange);

        return new Vector2(randomnessX, randomnessY);
    }

    public void ManageSpread(SpriteRenderer sp, int ammountOfSmokeNearby)
    {
        if (sp.color.a > 0.15)
        {
            GameObject newSmoke = Instantiate(Smoke, new Vector3(transform.position.x + UnityEngine.Random.Range(-randSpawnRange, randSpawnRange), transform.position.y + UnityEngine.Random.Range(-randSpawnRange, randSpawnRange), -3), Quaternion.identity);
            if (ammountOfSmokeNearby <= 5)
                currAlpha = currAlpha - spreadDecrease;
            else
                currAlpha = currAlpha - (alphaDecreaser / ammountOfSmokeNearby);

            SpriteRenderer newSp = newSmoke.GetComponent<SpriteRenderer>();
            newSp.color = new Color(1, 1, 1, currAlpha);

        }
    }

    public void ManageDeletion(SpriteRenderer sp)
    {
        if (sp.color.a <= 0)
        {
            Destroy(gameObject);
        }
    }

    float GetMagnitude(float x, float y)
    {
        return Mathf.Sqrt((x * x) + (y * y));
    }

    public void SetMinVelocities()
    {
        if (xVel < minVel)
            xVel = minVel;

        if (yVel < minVel)
            yVel = minVel;
    }

    public Vector3 CalculateNewPos(Vector3 originalPos, Vector2 random)
    {
            transform.position = new Vector3(originalPos.x + WindSystem.windInfluence.x + random.x, originalPos.y + WindSystem.windInfluence.y + random.y, -3);

        return transform.position;


    }
}
