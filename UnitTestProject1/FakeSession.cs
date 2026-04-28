using System.Collections.Generic;
using System.Web;

namespace UnitTestProject1
{
    public class FakeSession : HttpSessionStateBase
    {
        private readonly Dictionary<string, object> _sessionDictionary = new Dictionary<string, object>();

        public override object this[string name]
        {
            get => _sessionDictionary.TryGetValue(name, out var value) ? value : null;
            set => _sessionDictionary[name] = value;
        }

        public override void Clear()
        {
            _sessionDictionary.Clear();
        }

        public override void Remove(string name)
        {
            _sessionDictionary.Remove(name);
        }
    }
}
