using System.Collections.Generic;
using Unity.Mathematics;
using Unity.VisualScripting.Antlr3.Runtime;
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
    public Vector2 Acceleration;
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
    public static int batchSize = 1023;
    public static List<Particle> instances = new List<Particle>();
    Matrix4x4[] matrices = new Matrix4x4[batchSize];
    RenderParams rp;
    Mesh mesh;
    Vector2 SmokeSize;

    public int limit = 100;
    public int particleCount;

    public struct Particle
    {
        public SmokeClass script;

        public Vector3 position;
        public Vector2 acceleration;

        public float RandomnessOfSpread;
        public float lifetime;
    }

    #endregion

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void SetUpMeshesAndParams()
    {

        SmokeSize = Vector2.one * 0.02f;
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
    }

    public static void SpawnSmokes(GameObject smoke, int limit, GameObject selectedSmoke)
    {
        for (int i = 0; i < limit; i++)
        {
            instances.Add(new Particle { script = selectedSmoke.GetComponent<SmokeClass>(), acceleration = new Vector2(0,0), position = smoke.transform.position, lifetime = 1 });
        }
    }


    void ParticleBehaviour()
    {
        for (int i = 0; i < instances.Count; i++)
        {
            Particle particle = instances[i];

            if (particle.lifetime < 0)
            {
                int last = instances.Count - 1;
                instances[i] = instances[last];
                instances.RemoveAt(last);
                continue;
            }

            particle.lifetime -= 0.005f;

            particle.position = CalculateNewPos(particle.position, GetWindInfluencedValues(particle.script.randRange, particle.acceleration));

            instances[i] = particle;

        }
        for (int offset = 0; offset < instances.Count; offset += 511)
        {
            int count = Mathf.Min(511, instances.Count - offset);

            for (int i = 0; i < count; i++)
            {
                matrices[i] = Matrix4x4.TRS(instances[offset + i].position, quaternion.identity, SmokeSize);
            }


            Graphics.RenderMeshInstanced(rp, mesh, 0, matrices, count);
        }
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

        ResetAcceleration();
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

    public Vector4 GetWindInfluencedValues(float randRange, Vector2 acceleration)
    {
        float randomnessX = UnityEngine.Random.Range(0, randRange);
        float randomnessY = UnityEngine.Random.Range(0, randRange);

        acceleration.x += randomnessX * Time.deltaTime *  UIBehaviour.windInfluence.x; 
        acceleration.y += randomnessY * Time.deltaTime * UIBehaviour.windInfluence.y;

        return new Vector4(acceleration.x, acceleration.y, randomnessX, randomnessY);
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

    public Vector3 CalculateNewPos(Vector3 originalPos, Vector4 influence)
    {
        transform.position = new Vector3(originalPos.x + influence.x + influence.z, originalPos.y + influence.y + influence.w, -3);

        return transform.position;
    }

    public void ResetAcceleration()
    {
        if(instances.Count == 0)
            Acceleration = new Vector2 (0, 0);
    }
}
