using UnityEngine;

public class CollectableBall : MonoBehaviour
{
    void OnTriggerEnter(Collider c)
    {
        if (c.attachedRigidbody != null)
        {
            BallCollector bc = c.attachedRigidbody.gameObject.GetComponent<BallCollector>();
            if (bc != null) 
            {
                EventManager.TriggerEvent<BombBounceEvent, Vector3>(c.transform.position);
                Destroy(gameObject);
                bc.ReceiveBall();
            }
        }
    }
}
