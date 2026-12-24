using System;
using System.Collections.Generic;

namespace LotoSim.Devices
{
    /// <summary>
    /// Comprobaciones hechas y todavía vigentes, en C# puro. Cada una tiene una regla: sólo se registra
    /// si la regla se cumple, y se cae cuando deja de cumplirse. Para recuperarla hay que repetirla.
    /// </summary>
    public sealed class CheckBook
    {
        private readonly Dictionary<string, Func<bool>> _rules = new();
        private readonly HashSet<string> _valid = new();
        private readonly List<string> _dropped = new();

        public void Define(string key, Func<bool> rule) => _rules[key] = rule;

        public bool IsValid(string key) => _valid.Contains(key);

        /// <summary>Registra la comprobación. Devuelve false si en este momento no vale.</summary>
        public bool Record(string key)
        {
            if (!_rules.TryGetValue(key, out var rule) || !rule())
                return false;
            _valid.Add(key);
            return true;
        }

        /// <summary>Descarta las comprobaciones cuya regla ya no se cumple. Devuelve true si cayó alguna.</summary>
        public bool Revalidate()
        {
            bool changed = false;
            do
            {
                // Una regla puede apoyarse en otra comprobación: se repite hasta que no caiga ninguna.
                _dropped.Clear();
                foreach (var key in _valid)
                {
                    if (!_rules[key]())
                        _dropped.Add(key);
                }
                foreach (var key in _dropped)
                    _valid.Remove(key);
                changed |= _dropped.Count > 0;
            } while (_dropped.Count > 0);
            return changed;
        }
    }
}
