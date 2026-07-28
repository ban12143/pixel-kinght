using System.Collections;
using UnityEngine;

public class PlayerBurningEffect : MonoBehaviour
{
    private Player _player;
    private bool _isBurning = false;
    public bool IsBurning => _isBurning;

    private void Awake()
    {
        _player = GetComponent<Player>();
    }

    public void StartBurning(float duration, int damagePerSecond)
    {
        StopAllCoroutines();
        StartCoroutine(BurningRoutine(duration, damagePerSecond));
    }

    private IEnumerator BurningRoutine(float duration, int damagePerSecond)
    {
        _isBurning = true;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            yield return new WaitForSeconds(1f);
            elapsed += 1f;

            if (_player != null && _player.IsAlive())
            {
                _player.TakeDamage(transform, damagePerSecond);
                Debug.Log($"[ГОРЕНИЕ] Игрок получил {damagePerSecond} урона от огня. Осталось гореть: {duration - elapsed} сек.");
            }
        }

        _isBurning = false;
        Destroy(this);
    }
}