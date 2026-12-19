using System.Collections;
using DG.Tweening;
using Jam.Core.Data;
using Jam.Core.Events;
using UnityEngine;

namespace Jam.Cassettes2D.C3
{
    /// <summary>
    /// Antik çağda ok atan fosil muhafızı. Göz parlamasıyla uyarır, havuzdan mermi atar.
    /// Yıkık çağda kapalıdır (yerinde zararsız Bones platformu bulunur).
    /// </summary>
    public sealed class FossilGuardian : MonoBehaviour
    {
        [SerializeField] private int facing = -1;
        [SerializeField] private float sightRange = 12f;
        [SerializeField] private float sightVerticalTolerance = 2.5f;
        [SerializeField] private LayerMask sightMask;
        [SerializeField] private Transform muzzle;
        [SerializeField] private GuardianBolt[] pool;
        [SerializeField] private float fireInterval = 2.2f;
        [SerializeField] private float telegraphSeconds = 0.5f;
        [SerializeField] private float checkInterval = 0.15f;
        [SerializeField] private SpriteRenderer eyes;
        [SerializeField] private Color idleEyeColor = new Color(0.25f, 0.22f, 0.18f, 1f);
        [SerializeField] private Color telegraphEyeColor = new Color(1f, 0.25f, 0.12f, 1f);
        [SerializeField] private AudioCueSO telegraphSfx;
        [SerializeField] private AudioCueSO fireSfx;
        [SerializeField] private AudioCueEventSO playSfx;
        [SerializeField] private Transform player;
        [SerializeField] private bool armed = true;

        private readonly RaycastHit2D[] rayHits = new RaycastHit2D[4];
        private Coroutine guardRoutine;
        private WaitForSeconds waitCheck;
        private WaitForSeconds waitTelegraph;
        private WaitForSeconds waitInterval;

        private void Awake()
        {
            if (muzzle == null) Debug.LogError($"{name}: muzzle atanmamış", this);
            if (eyes == null) Debug.LogError($"{name}: eyes atanmamış", this);
            if (playSfx == null) Debug.LogError($"{name}: playSfx atanmamış", this);
            if (player == null) Debug.LogError($"{name}: player atanmamış", this);
            if (armed && (pool == null || pool.Length == 0)) Debug.LogError($"{name}: pool atanmamış", this);

            waitCheck = new WaitForSeconds(Mathf.Max(0.05f, checkInterval));
            waitTelegraph = new WaitForSeconds(Mathf.Max(0.05f, telegraphSeconds));
            waitInterval = new WaitForSeconds(Mathf.Max(0.1f, fireInterval));
            SetEyeColor(idleEyeColor);
        }

        private void OnEnable()
        {
            SetEyeColor(idleEyeColor);
            if (armed) guardRoutine = StartCoroutine(GuardLoop());
        }

        private void OnDisable()
        {
            if (guardRoutine != null)
            {
                StopCoroutine(guardRoutine);
                guardRoutine = null;
            }
            if (eyes != null) eyes.DOKill();
            SetEyeColor(idleEyeColor);
        }

        private IEnumerator GuardLoop()
        {
            // İlk bekleme EraVariant.Preview sırasında yan etki oluşmasını engeller.
            yield return waitCheck;

            while (true)
            {
                if (!CanSeePlayer())
                {
                    yield return waitCheck;
                    continue;
                }

                PlayTelegraph();
                yield return waitTelegraph;

                SetEyeColor(idleEyeColor);
                FireFromPool();
                yield return waitInterval;
            }
        }

        private bool CanSeePlayer()
        {
            if (player == null || muzzle == null) return false;

            Vector2 origin = muzzle.position;
            Vector2 delta = (Vector2)player.position - origin;
            float dirX = facing >= 0 ? 1f : -1f;
            if (delta.x * dirX <= 0f) return false;
            if (Mathf.Abs(delta.x) > sightRange || Mathf.Abs(delta.y) > sightVerticalTolerance) return false;

            float dist = delta.magnitude;
            if (dist < 0.01f) return true;

            var filter = new ContactFilter2D { useLayerMask = true, layerMask = sightMask, useTriggers = false };
            int count = Physics2D.Raycast(origin, delta / dist, filter, rayHits, dist);
            if (count <= 0) return false;

            Transform hitTf = rayHits[0].transform;
            return hitTf == player || (hitTf != null && hitTf.IsChildOf(player));
        }

        private void PlayTelegraph()
        {
            if (eyes != null)
            {
                eyes.DOKill();
                eyes.DOColor(telegraphEyeColor, telegraphSeconds * 0.6f).SetLink(eyes.gameObject);
            }
            if (telegraphSfx != null && playSfx != null) playSfx.Raise(telegraphSfx);
        }

        private void FireFromPool()
        {
            if (pool == null || muzzle == null) return;
            Vector2 dir = new Vector2(facing >= 0 ? 1f : -1f, 0f);
            for (int i = 0; i < pool.Length; i++)
            {
                if (pool[i] != null && !pool[i].IsActive)
                {
                    pool[i].Fire(muzzle.position, dir);
                    if (fireSfx != null && playSfx != null) playSfx.Raise(fireSfx);
                    return;
                }
            }
        }

        private void SetEyeColor(Color color)
        {
            if (eyes != null) eyes.color = color;
        }
    }
}
