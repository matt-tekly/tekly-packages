using System.Collections.Generic;
using Tekly.Common.Utils;

namespace Tekly.DataModels.Models
{
    public class ModelManager : Singleton<ModelManager>, ITickable
    {
        // Tickable models in the order they were added. Removing a model clears its slot instead of shifting the
        // list, so removal is constant time and safe while ticking. Cleared slots are compacted out when no tick
        // is running.
        private readonly List<ITickable> m_tickables = new List<ITickable>(256);
        private readonly Dictionary<ITickable, int> m_indices = new Dictionary<ITickable, int>(256);

        private int m_clearedCount;
        private bool m_isTicking;

        public void AddModel(IModel model)
        {
            if (model is not ITickable tickable || m_indices.ContainsKey(tickable)) {
                return;
            }

            // Compact here too, so a stretch of adds and removes without a tick can't grow the list forever
            if (!m_isTicking && m_clearedCount > m_tickables.Count / 2) {
                Compact();
            }

            m_indices.Add(tickable, m_tickables.Count);
            m_tickables.Add(tickable);
        }

        public void RemoveModel(IModel model)
        {
            if (model is ITickable tickable && m_indices.Remove(tickable, out var index)) {
                m_tickables[index] = null;
                m_clearedCount++;
            }
        }

        public void Tick()
        {
            m_isTicking = true;

            try {
                // Models added during the tick are ticked starting next frame
                var count = m_tickables.Count;
                for (var i = 0; i < count; i++) {
                    m_tickables[i]?.Tick();
                }
            } finally {
                m_isTicking = false;
            }

            if (m_clearedCount > 0) {
                Compact();
            }
        }

        private void Compact()
        {
            var write = 0;

            for (var read = 0; read < m_tickables.Count; read++) {
                var tickable = m_tickables[read];
                if (tickable == null) {
                    continue;
                }

                if (write != read) {
                    m_tickables[write] = tickable;
                    m_indices[tickable] = write;
                }

                write++;
            }

            m_tickables.RemoveRange(write, m_tickables.Count - write);
            m_clearedCount = 0;
        }
    }
}
