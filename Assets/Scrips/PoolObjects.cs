using UnityEngine;

public class PoolObjects : MonoBehaviour
{
    private Pool pool;
    public Pool Pool
    {
        set {pool = value; }
    }
    public void OnDisable()
    {
        if (pool != null)
        {
            pool.ReturnToPool(gameObject);
        }
    }
}
