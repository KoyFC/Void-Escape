using UnityEngine;
using System.Collections;

public class ProjectileController : MonoBehaviour
{
    #region Variables
    [SerializeField] private float m_Speed = 10f;
    [SerializeField] private float m_LifeTime = 2.5f;
    #endregion

    #region Unity Methods
    private void OnEnable()
    {
        StartCoroutine(DeactivateProjectile());
    }

    private void Update()
    {
        transform.position += transform.up * m_Speed * Time.deltaTime;
    }
    #endregion

    #region Pool Methods
    private IEnumerator DeactivateProjectile()
    {
        yield return new WaitForSeconds(m_LifeTime);
        ProjectilePoolManager.Instance.ReturnToPool(gameObject);
    }
    #endregion

    #region Collision Methods
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Asteroid") || collision.gameObject.CompareTag("Item"))
        {
            StopAllCoroutines();

            ProjectilePoolManager.Instance.ReturnToPool(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // We also check for the portal tag. Though even if it collides, we don't destroy the portal.
        // We just prevent the projectile from going through it.
        if (other.CompareTag("Portal"))
        {
            StopAllCoroutines();
            SoundManager.Instance.PlayPortalHitSound();
            ProjectilePoolManager.Instance.ReturnToPool(gameObject);
        }
    }
    #endregion
}
