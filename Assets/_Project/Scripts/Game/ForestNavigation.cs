using System;
using System.Collections.Generic;
using UnityEngine;

namespace EnglishAdventure.Presentation
{
    internal sealed class ForestNavigation
    {
        private readonly Vector2[] nodes;
        private readonly Func<Vector2, bool> walkable;
        private const float SampleStep = .11f;

        internal ForestNavigation(Func<Vector2, Vector2> mapPoint, Func<Vector2, bool> walkable)
        {
            nodes = Array.ConvertAll(AdventurePaths.ForestWaypoints, mapPoint.Invoke);
            this.walkable = walkable;
        }

        internal Queue<Vector2> FindRoute(Vector2 start, Vector2 target)
        {
            int end = nodes.Length + 1;
            var positions = new Vector2[end + 1];
            positions[0] = start;
            positions[end] = target;
            nodes.CopyTo(positions, 1);
            var distance = new float[positions.Length];
            Array.Fill(distance, float.PositiveInfinity);
            var previous = new int[positions.Length];
            var completed = new bool[positions.Length];
            distance[0] = 0;
            while (true)
            {
                int best = -1;
                for (int i = 0; i < positions.Length; i++)
                    if (!completed[i] && distance[i] < (best < 0 ? float.PositiveInfinity : distance[best]))
                        best = i;
                if (best < 0) return null;
                if (best == end) break;
                completed[best] = true;
                for (int i = 1; i < positions.Length; i++)
                {
                    if (completed[i]) continue;
                    float length = Vector2.Distance(positions[best], positions[i]);
                    float candidate = distance[best] + length;
                    if (candidate >= distance[i] || !ClearSegment(positions[best], positions[i], length)) continue;
                    distance[i] = candidate;
                    previous[i] = best;
                }
            }
            var route = new Stack<Vector2>();
            for (int i = end; i != 0; i = previous[i]) route.Push(positions[i]);
            return new Queue<Vector2>(route);
        }

        private bool ClearSegment(Vector2 start, Vector2 end, float length)
        {
            int samples = Mathf.Max(1, Mathf.CeilToInt(length / SampleStep));
            for (int i = 1; i <= samples; i++)
                if (!walkable(Vector2.Lerp(start, end, i / (float)samples))) return false;
            return true;
        }
    }
}
