using NUnit.Framework;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    public class SanityTests
    {
        [Test]
        public void LogicAssemblyIsReferenced()
        {
            Assert.AreEqual("Tower Pop", TowerPopInfo.Name);
        }
    }
}
