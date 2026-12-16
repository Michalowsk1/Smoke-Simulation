using UnityEngine;

public class SmokeClassUser : SmokeClass
{
    public int AmmountOfSmokeNearby;
    void Start()
    {
        //SetMinVelocities();
    }

    // Update is called once per frame
    void FixedUpdate()
    {

    }

    int NearbySmokes()
    {
        int maskLayer = LayerMask.GetMask("TransparentFX");
        Collider2D[] hitColliders = Physics2D.OverlapCircleAll(transform.position, transform.localScale.x / 2, maskLayer);
        return hitColliders.Length;
    }

    private void OnDestroy()
    {
        //SystemManager.smokes.Remove(gameObject);
    }
}
