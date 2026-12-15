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
            instances.Add(new Particle { position = new Vector3(-6, 2, -3), windInfluence = new Vector2(0, 0) });
            SystemManager.smokes.Add(Smoke);
        }
    }

    void ParticleBehaviour()
    {
        matrices.Clear();

        for(int i = 0; i < instances.Count; i++)
        {
            Particle particle = instances[i];

            particle.position += new Vector3(UnityEngine.Random.Range(0, 0.005f), UnityEngine.Random.Range(-0.005f, 0.005f), 0);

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

    public void ManageMovement()
    {
        float randomnessX = UnityEngine.Random.Range(0, randRange);
        float randomnessY = UnityEngine.Random.Range(0, randRange);

        xVel = xVel + WindSystem.windInfluence.x;
        yVel = yVel + WindSystem.windInfluence.y;

        transform.position = CalculateNewPos(new Vector3(randomnessX, randomnessY, -3));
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

    public Vector3 CalculateNewPos(Vector2 random)
    {

        if (WindSystem.windInfluence.x < 0)
            transform.position = new Vector3(transform.position.x + xVel - random.x, transform.position.y, -3);
        else
            transform.position = new Vector3(transform.position.x + xVel + random.x, transform.position.y, -3);

        if (WindSystem.windInfluence.y < 0)
            transform.position = new Vector3(transform.position.x, transform.position.y + yVel - random.y, -3);
        else
            transform.position = new Vector3(transform.position.x, transform.position.y + yVel + random.y, -3);

        return transform.position;


    }
}
