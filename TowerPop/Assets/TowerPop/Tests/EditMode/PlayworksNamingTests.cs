using System.Collections.Generic;
using System.Reflection;
using NUnit.Framework;
using TowerPop.Logic;

namespace TowerPop.Tests
{
    public class PlayworksNamingTests
    {
        // Playworks Develop build'inin izleme kodu, adı 'I' ile başlayan property
        // getter'ları için bozuk JS üretiyor: TRACE( "X#IsEmpty"#get", this ) → sözdizimi
        // hatası, oyun hiç başlamaz (siyah ekran). Aynı adlı metotlar sorunsuz.
        [Test]
        public void NoPropertyNameStartsWithI()
        {
            const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic |
                BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            var offenders = new List<string>();
            foreach (var asm in new[] { typeof(Cell).Assembly, typeof(WorldBuilder).Assembly })
                foreach (var type in asm.GetTypes())
                    foreach (var prop in type.GetProperties(All))
                        if (prop.Name.StartsWith("I")) offenders.Add(type.FullName + "." + prop.Name);
            Assert.IsEmpty(offenders, "Playworks TRACE bozulur; metoda çevir veya yeniden adlandır");
        }
    }
}
