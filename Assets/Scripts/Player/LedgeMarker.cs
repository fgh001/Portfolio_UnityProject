using System.Collections.Generic;
using UnityEngine;

namespace Game.Player.Control
{
    public class LedgeMarker : MonoBehaviour
    {
        [System.Serializable]
        public struct LedgeLine
        {
            public Transform start;
            public Transform end;
        }

        public struct Ledge
        {
            public Vector3 front;   // 前缘点（已内缩，避免贴角悬空）
            public Vector3 back;    // 对边上的后缘点
            public bool hasBack;    // 平台太窄或没配对边时为 false
        }

        [Header("平台四条边沿（上棱），一条边沿填一组起点终点")]
        [SerializeField] private List<LedgeLine> ledgeLines = new List<LedgeLine>();

        // 取离 from 最近的边沿点为前缘，再在平行对边上取后缘
        public bool TryGetLedge(Vector3 from, float maxPlanarDist, float inset, out Ledge ledge)
        {
            ledge = default;
            int index = -1;
            float bestSqr = maxPlanarDist * maxPlanarDist;

            // 1、最近边沿点，两端各留 inset，防止半个胶囊悬在角外
            for (int i = 0; i < ledgeLines.Count; i++)
            {
                var line = ledgeLines[i];
                if (line.start == null || line.end == null) continue;
                Vector3 s = line.start.position;
                Vector3 ab = line.end.position - s;
                float len = ab.magnitude;
                if (len <= inset * 2f) continue;
                Vector3 dir = ab / len;

                Vector3 p = s + dir * Mathf.Clamp(Vector3.Dot(from - s, dir), inset, len - inset);
                Vector3 delta = p - from;
                delta.y = 0f;
                float sqr = delta.sqrMagnitude;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    index = i;
                    ledge.front = p;
                }
            }
            if (index < 0) return false;

            // 2、对边：方向平行且离前缘最近的那条
            Vector3 frontDir = (ledgeLines[index].end.position - ledgeLines[index].start.position).normalized;
            float bestGap = float.MaxValue;

            for (int i = 0; i < ledgeLines.Count; i++)
            {
                if (i == index) continue;
                var line = ledgeLines[i];
                if (line.start == null || line.end == null) continue;
                Vector3 s = line.start.position;
                Vector3 ab = line.end.position - s;
                float len = ab.magnitude;
                if (len <= inset * 2f) continue;
                Vector3 dir = ab / len;
                if (Mathf.Abs(Vector3.Dot(dir, frontDir)) < 0.7f) continue;

                Vector3 p = s + dir * Mathf.Clamp(Vector3.Dot(ledge.front - s, dir), inset, len - inset);
                Vector3 delta = p - ledge.front;
                delta.y = 0f;
                float gap = delta.sqrMagnitude;
                if (gap > 0.0001f && gap < bestGap)
                {
                    bestGap = gap;
                    ledge.back = p;
                    ledge.hasBack = true;
                }
            }
            return true;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            foreach (var line in ledgeLines)
            {
                if (line.start == null || line.end == null) continue;
                Gizmos.DrawLine(line.start.position, line.end.position);
                Gizmos.DrawSphere(line.start.position, 0.05f);
                Gizmos.DrawSphere(line.end.position, 0.05f);
            }
        }
    }
}
