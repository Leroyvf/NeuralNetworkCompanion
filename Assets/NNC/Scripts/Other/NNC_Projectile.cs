using UnityEngine;

public class NNC_Projectile : MonoBehaviour
{
    [SerializeField] float projectileSpeed = 1f;
    [SerializeField] float projectileDamage = 25f;
    [SerializeField] float fizzleOutTime = 1f;
    private float fizzlecounter = 0;

    public void Initialise(Vector3 targetPosition)
    {
        Vector3 convertedTP = targetPosition;
        convertedTP.y = transform.position.y;
        transform.LookAt(convertedTP);
    }
    private void Update()
    {
        if (fizzlecounter < fizzleOutTime)
        {
            transform.position += transform.forward * projectileSpeed * Time.deltaTime;
            fizzlecounter += Time.deltaTime;
        }
        else
            Destroy(gameObject);

    }
    protected void OnTriggerEnter(Collider other)
    {
        NNC_IHostileEntity collisionTargetEnemy;
        NNC_INeutralEntity collisionTargetNeutral;
        if (other.gameObject.TryGetComponent<NNC_IHostileEntity>(out collisionTargetEnemy))
        {
            collisionTargetEnemy.TakeDamage(projectileDamage);
            Destroy(gameObject);
        }
        else if (other.gameObject.TryGetComponent<NNC_INeutralEntity>(out collisionTargetNeutral))
        {
            collisionTargetNeutral.TakeDamage(projectileDamage);
            Destroy(gameObject);
        }
    }
    
}
