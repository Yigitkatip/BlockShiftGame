using System;
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public enum BlockPose { Standing, LyingX, LyingZ }

public class BlockController : MonoBehaviour
{
    [Header("Break")]
    public float breakFallDelay = 0.26f;

    [Header("Motion")]
    public float rollDuration = 0.18f;
    public float fallDuration = 0.50f;

    [Header("Surface")]
    public float yExtraLift = 0.01f;
    public float fallbackSurfaceY = 0.0f;
    public float surfaceEpsilon = 0.002f;

    public event Action<int> OnMovesChanged;
    public event Action OnWin;

    GridRules grid;
    LevelLoader level;

    Vector2Int a, b;
    BlockPose pose;

    bool busy;
    int moves;

    public void SetGrid(GridRules g, LevelLoader l)
    {
        grid = g;
        level = l;
    }

    public void ResetBlock(Vector2Int startCell)
    {
        a = b = startCell;
        pose = BlockPose.Standing;

        moves = 0;
        OnMovesChanged?.Invoke(moves);

        SnapToState();
    }

    public void Init(GridRules g, LevelLoader l, Vector2Int start)
    {
        SetGrid(g, l);
        ResetBlock(start);
    }

    void Update()
    {
        if (busy) return;

        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.wKey.wasPressedThisFrame) TryMove(Vector2Int.up);
        if (kb.sKey.wasPressedThisFrame) TryMove(Vector2Int.down);
        if (kb.aKey.wasPressedThisFrame) TryMove(Vector2Int.left);
        if (kb.dKey.wasPressedThisFrame) TryMove(Vector2Int.right);

        if (kb.rKey.wasPressedThisFrame) level.ResetLevel();

        if (kb.nKey.wasPressedThisFrame)
            level.TryNextLevel(showLastLevelMessage: true);
    }

    void TryMove(Vector2Int dir)
    {
        if (busy) return;

        ComputeNextState(dir, out var na, out var nb, out var npose);

        bool supported = grid.Supports(na, nb, npose);

        moves++;
        OnMovesChanged?.Invoke(moves);

        StartCoroutine(RollTo(dir, na, nb, npose, supported));
    }

    void ComputeNextState(Vector2Int dir, out Vector2Int na, out Vector2Int nb, out BlockPose npose)
    {
        if (pose == BlockPose.Standing)
        {
            if (dir == Vector2Int.right) { na = a + Vector2Int.right; nb = a + Vector2Int.right * 2; npose = BlockPose.LyingX; return; }
            if (dir == Vector2Int.left)  { na = a + Vector2Int.left * 2; nb = a + Vector2Int.left; npose = BlockPose.LyingX; return; }
            if (dir == Vector2Int.up)    { na = a + Vector2Int.up; nb = a + Vector2Int.up * 2; npose = BlockPose.LyingZ; return; }
            { na = a + Vector2Int.down * 2; nb = a + Vector2Int.down; npose = BlockPose.LyingZ; return; }
        }

        if (pose == BlockPose.LyingX)
        {
            var left  = (a.x <= b.x) ? a : b;
            var right = (a.x <= b.x) ? b : a;

            if (dir == Vector2Int.right) { na = right + Vector2Int.right; nb = na; npose = BlockPose.Standing; return; }
            if (dir == Vector2Int.left)  { na = left + Vector2Int.left; nb = na; npose = BlockPose.Standing; return; }

            na = left + dir;
            nb = right + dir;
            npose = BlockPose.LyingX;
            return;
        }

        var down = (a.y <= b.y) ? a : b;
        var up   = (a.y <= b.y) ? b : a;

        if (dir == Vector2Int.up)   { na = up + Vector2Int.up; nb = na; npose = BlockPose.Standing; return; }
        if (dir == Vector2Int.down) { na = down + Vector2Int.down; nb = na; npose = BlockPose.Standing; return; }

        na = down + dir;
        nb = up + dir;
        npose = BlockPose.LyingZ;
    }

    IEnumerator RollTo(Vector2Int dir, Vector2Int na, Vector2Int nb, BlockPose npose, bool supported)
    {
        busy = true;

        try
        {
            Vector3 startPos = transform.position;
            Quaternion startRot = transform.rotation;

            Vector3 pa = level.CellToWorld(na);
            Vector3 pb = level.CellToWorld(nb);
            Vector3 targetCenter = (pa + pb) * 0.5f;

            // ✅ move direction in world (x,z)
            Vector3 dir3 = new Vector3(dir.x, 0f, dir.y).normalized;

            // ✅ DOĞRU AXIS: Cross(up, moveDir) -> her zaman doğru devrilme yönü
            Vector3 axis = Vector3.Cross(Vector3.up, dir3);

            // ✅ Pivot: block collider alt kenarı + hareket yönünde yarım genişlik
            var col = GetComponent<Collider>();
            if (col == null)
            {
                Debug.LogError("BlockController: Block üzerinde Collider yok! BoxCollider ekle.");
                yield break;
            }

            Bounds bnd = col.bounds;
            float halfMove = (dir.x != 0) ? bnd.extents.x : bnd.extents.z;
            float bottomY = bnd.min.y;

            Vector3 pivot = new Vector3(
                startPos.x + dir3.x * halfMove,
                bottomY + surfaceEpsilon,
                startPos.z + dir3.z * halfMove
            );

            float dur = Mathf.Max(0.0001f, rollDuration);
            float t = 0f;

            while (t < 1f)
            {
                t += Time.deltaTime / dur;
                float tt = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(t));

                transform.position = startPos;
                transform.rotation = startRot;

                // ✅ her zaman "üstten devrilme" hissi
                transform.RotateAround(pivot, axis, 90f * tt);

                // x/z hedefini yakala
                Vector3 cur = transform.position;
                Vector3 desired = new Vector3(targetCenter.x, cur.y, targetCenter.z);
                transform.position = Vector3.Lerp(cur, desired, tt);

                yield return null;
            }

            a = na;
            b = nb;
            pose = npose;
            SnapToState();

            if (pose == BlockPose.Standing && grid.IsBreakable(a))
            {
                grid.Break(a);

                if (breakFallDelay > 0f)
                    yield return new WaitForSeconds(breakFallDelay);

                yield return StartCoroutine(FallAndReset());
                yield break;
            }

            if (!supported)
            {
                yield return StartCoroutine(FallAndReset());
                yield break;
            }

            if (pose == BlockPose.Standing && grid.IsGoal(a))
                OnWin?.Invoke();
        }
        finally
        {
            busy = false;
        }
    }

    void SnapToState()
    {
        Vector3 pa = level.CellToWorld(a);
        Vector3 pb = level.CellToWorld(b);
        Vector3 c = (pa + pb) * 0.5f;

        float sx = transform.localScale.x;
        float sy = transform.localScale.y;
        float sz = transform.localScale.z;

        float halfHeight = pose switch
        {
            BlockPose.Standing => sy * 0.5f,
            BlockPose.LyingX => sx * 0.5f,
            BlockPose.LyingZ => sz * 0.5f,
            _ => sy * 0.5f
        };

        float surfaceY = GetSurfaceYUnder(new Vector3(c.x, transform.position.y + 0.5f, c.z));
        transform.position = new Vector3(c.x, surfaceY + surfaceEpsilon + halfHeight + yExtraLift, c.z);

        transform.rotation = pose switch
        {
            BlockPose.Standing => Quaternion.identity,
            BlockPose.LyingX => Quaternion.Euler(0f, 0f, 90f),
            BlockPose.LyingZ => Quaternion.Euler(90f, 0f, 0f),
            _ => Quaternion.identity
        };
    }

    float GetSurfaceYUnder(Vector3 aroundPos)
    {
        float y = fallbackSurfaceY;

        Vector3 origin = new Vector3(aroundPos.x, aroundPos.y + 2.0f, aroundPos.z);
        Ray ray = new Ray(origin, Vector3.down);

        RaycastHit[] hits = Physics.RaycastAll(ray, 10f, ~0, QueryTriggerInteraction.Ignore);
        if (hits == null || hits.Length == 0) return y;

        Array.Sort(hits, (h1, h2) => h1.distance.CompareTo(h2.distance));

        for (int i = 0; i < hits.Length; i++)
        {
            Collider col = hits[i].collider;
            if (col == null) continue;

            if (col.transform == transform || col.transform.IsChildOf(transform))
                continue;

            y = hits[i].point.y;
            break;
        }

        return y;
    }

    IEnumerator FallAndReset()
    {
        transform.position += Vector3.up * 0.15f;

        Vector3 s = transform.position;
        Vector3 e = s + Vector3.down * 3f;

        float dur = Mathf.Max(0.0001f, fallDuration);
        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime / dur;
            transform.position = Vector3.Lerp(s, e, Mathf.Clamp01(t));
            yield return null;
        }

        transform.rotation = Quaternion.identity;
        level.ResetLevel();
    }
}






