using System;
using System.Collections;
using LastBullet.Combat;
using LastBullet.Core;
using LastBullet.Stage;
using LastBullet.UI;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace LastBullet.Player
{
    // 플레이어 체력 (기획서 2.3). 최대 80~130 (물감 강화, Upgrades.MaxHp). 전투 중에는 적을 처치할 때만 조금씩 찬다 (KillHeal).
    // 회피 무적 중에는 피해를 받지 않는다.
    // 사망하면 조작을 막고 쓰러진 뒤, 잠시 뒤 결과 창(RunResultPopup)을 보여 주고 [미술관으로]로 미술관(1_Museum)에 돌아간다 (기획서 2.6).
    // 사망하면 이번 판 재료(전투 가방)를 모두 잃는다 (RunBag.Clear).
    // 붙일 곳: Player
    public class PlayerHealth : MonoBehaviour
    {
        [SerializeField] int maxHp = 100;
        [SerializeField] float restartDelay = 2f;

        public int Hp { get; private set; }
        public int MaxHp => maxHp;
        public bool IsDead { get; private set; }

        public event Action Changed; // 체력바가 듣는다
        public event Action<int> Damaged; // 피해를 받을 때 (피해량). 피격 효과(HitFeedback)가 듣는다
        public event Action<Vector3> DamagedFrom; // 어디서 맞았는지 알 때 (공격한 쪽의 위치). 맞은 방향 표시(HitDirectionIndicator)가 듣는다
        public event Action Died;

        PlayerMovement movement;

        void Awake()
        {
            maxHp = LastBullet.Inventory.Upgrades.MaxHp; // 물감 강화 단계에 따라 80~130 (인스펙터 값은 쓰지 않는다)
            Hp = maxHp;
            movement = GetComponent<PlayerMovement>();
        }

        // 피해를 받았으면 true. 회피 무적이거나 이미 죽었으면 false. source는 공격한 쪽의 위치 (알면 넣는다 — 맞은 방향 표시용)
        public bool TakeDamage(int damage, Vector3? source = null)
        {
            if (IsDead)
                return false;
            if (movement != null && movement.IsInvincible)
            {
                Debug.Log("[PlayerHealth] 회피 무적으로 피함");
                return false;
            }

            Hp = Mathf.Max(0, Hp - damage);
            Debug.Log($"[PlayerHealth] 피해 {damage} → 체력 {Hp}/{maxHp}");
            Changed?.Invoke();
            Damaged?.Invoke(damage);
            if (source.HasValue)
                DamagedFrom?.Invoke(source.Value);
            if (Hp == 0)
                Die();
            else
                LastBullet.Audio.GameSfx.Play(LastBullet.Audio.GameSfx.Kind.Hurt);
            return true;
        }

        // 체력을 채운다 (처치 회복, KillHeal). 실제로 채워진 양을 돌려준다. 죽었거나 이미 가득이면 0.
        public int Heal(int amount)
        {
            if (IsDead || amount <= 0)
                return 0;
            int before = Hp;
            Hp = Mathf.Min(maxHp, Hp + amount);
            int healed = Hp - before;
            if (healed > 0)
            {
                Debug.Log($"[PlayerHealth] 회복 +{healed} → 체력 {Hp}/{maxHp}");
                Changed?.Invoke();
            }
            return healed;
        }

        void Die()
        {
            IsDead = true;
            Debug.Log("[PlayerHealth] 사망");
            LastBullet.Audio.GameSfx.Play(LastBullet.Audio.GameSfx.Kind.Down);
            // 잃는 양을 결과 창에 보여 주려고 비우기 전에 요약을 받아 둔다
            RunSummary lost = RunBag.Current != null ? RunBag.Current.Summary() : default;
            if (RunBag.Current != null)
                RunBag.Current.Clear();

            // 조작을 막는다 (카메라는 계속 돌릴 수 있다)
            if (movement != null)
                movement.enabled = false;
            var gun = GetComponent<AutoGun>();
            if (gun != null)
                gun.enabled = false;

            // 쓰러진다: 뒤로 천천히 기울다가 점점 빨라지며 눕는다 (예전에는 한 프레임에 눕는 모습으로 바뀌어 어색했다)
            StartCoroutine(FallOver());

            Died?.Invoke();
            StartCoroutine(ShowResultAfterDelay(lost));
        }

        IEnumerator FallOver()
        {
            Quaternion start = transform.rotation;
            Quaternion end = start * Quaternion.Euler(-80f, 0f, 0f);
            const float duration = 0.55f;
            for (float t = 0f; t < duration; t += Time.deltaTime)
            {
                float k = t / duration;
                transform.rotation = Quaternion.Slerp(start, end, k * k); // 처음엔 천천히, 끝으로 갈수록 빠르게 (넘어지는 느낌)
                yield return null;
            }
            transform.rotation = end;
        }

        // 쓰러진 뒤 잠시 있다가 "쓰러졌어요" 결과 창(잃은 재료)을 보여 준다. [미술관으로]를 누르면 미술관으로 돌아간다.
        // 결과 창이 없는 씬에서는 예전처럼 바로 미술관으로 간다.
        IEnumerator ShowResultAfterDelay(RunSummary lost)
        {
            yield return new WaitForSeconds(restartDelay);
            if (RunResultPopup.Current != null)
                RunResultPopup.Current.Show(lost, true);
            else
                SceneManager.LoadScene(SceneNames.Museum);
        }
    }
}
