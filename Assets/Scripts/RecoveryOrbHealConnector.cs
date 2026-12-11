
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// PuzzleBoardの回復ドロップ消去数を受け取り、PlayerのHPを回復する。
///
/// ・回復ドロップの種類は5
/// ・回復ドロップ1個につき指定したHPを回復
/// ・連鎖で消えた回復ドロップも合計して回復
/// ・PlayerHPのHeal()を使用する
/// </summary>
public class RecoveryOrbHealConnector : MonoBehaviour
{
    [Header("連携するオブジェクト")]
    [SerializeField] private PuzzleBoard puzzleBoard;
    [SerializeField] private PlayerHP playerHP;

    [Header("回復ドロップ設定")]
    [SerializeField] private int recoveryOrbType = 5;

    [Min(1)]
    [SerializeField] private int healPerOrb = 10;

    [Header("ログ設定")]
    [SerializeField] private bool showLog = true;

    private void OnEnable()
    {
        Subscribe();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    /// <summary>
    /// PuzzleBoardのイベントを登録する。
    /// </summary>
    private void Subscribe()
    {
        if (puzzleBoard == null)
        {
            Debug.LogError(
                "RecoveryOrbHealConnector：PuzzleBoardが設定されていません。",
                this
            );
            return;
        }

        puzzleBoard.OnMatchesResolved += HandleMatchesResolved;
    }

    /// <summary>
    /// PuzzleBoardのイベント登録を解除する。
    /// </summary>
    private void Unsubscribe()
    {
        if (puzzleBoard != null)
        {
            puzzleBoard.OnMatchesResolved -= HandleMatchesResolved;
        }
    }

    /// <summary>
    /// ドロップの消去結果を受け取る。
    /// </summary>
    private void HandleMatchesResolved(
        Dictionary<int, int> matchCounts,
        int comboCount)
    {
        if (playerHP == null)
        {
            Debug.LogError(
                "RecoveryOrbHealConnector：PlayerHPが設定されていません。",
                this
            );
            return;
        }

        if (matchCounts == null)
        {
            return;
        }

        // 回復ドロップの消去数を取得する。
        if (!matchCounts.TryGetValue(
            recoveryOrbType,
            out int recoveryCount))
        {
            return;
        }

        if (recoveryCount <= 0)
        {
            return;
        }

        // 回復ドロップの数に応じて回復量を計算する。
        int totalHeal = recoveryCount * healPerOrb;

        // PlayerHPのHealを呼び出す。
        playerHP.Heal(totalHeal);

        if (showLog)
        {
            Debug.Log(
                $"回復ドロップを{recoveryCount}個消去！ " +
                $"{totalHeal}HP回復！ コンボ数：{comboCount}",
                this
            );
        }
    }
}
