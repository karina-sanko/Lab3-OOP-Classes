namespace Lab3_Classes.Tests
{
    public class NPCTest
    {
        [Fact]
        public void NPC_Constructor_NegativeAge_SetsAgeToZero()
        {
            int negativeAge = -15;
            NPC npc = new NPC("Василь", negativeAge, "людина", "фінальна битва", false);
            Assert.Equal(0, npc.Age);
        }

        [Fact]
        public void CompareTo_DifferentNames_SortsByNameAscending()
        {
            NPC npc1 = new NPC("Андрікус", 100, "чарівник", "головний сюжет", true);
            NPC npc2 = new NPC("Богдан", 100, "людина", "вступ", false);
            int result = npc1.CompareTo(npc2);
            Assert.True(result < 0);
        }

        [Fact]
        public void CompareTo_SameNamesDifferentAges_SortsByAgeDescending()
        {
            NPC olderNpc = new NPC("Андрікус", 150, "чарівник", "головний сюжет", true);
            NPC youngerNpc = new NPC("Андрікус", 100, "чарівник", "головний сюжет", true);
            int result = olderNpc.CompareTo(youngerNpc);

            Assert.True(result < 0);
        }

        [Fact]
        public void CompareTo_NullObject_ReturnsPositive()
        {
            NPC npc = new NPC("Андрікус", 100, "чарівник", "головний сюжет", true);
            int result = npc.CompareTo(null);
            Assert.True(result > 0);
        }

        [Fact]
        public void Equals_IdenticalObjects_ReturnsTrue()
        {
            NPC npc1 = new NPC("Андрікус", 100, "чарівник", "головний сюжет", true);
            NPC npc2 = new NPC("Андрікус", 100, "чарівник", "головний сюжет", true);
            Assert.True(npc1.Equals(npc2));
        }

        [Fact]
        public void Equals_DifferentObjects_ReturnsFalse()
        {
            NPC npc1 = new NPC("Андрікус", 100, "чарівник", "головний сюжет", true);
            NPC npc2 = new NPC("Андрікус", 105, "чарівник", "головний сюжет", true);
            Assert.False(npc1.Equals(npc2));
        }

        [Fact]
        public void Equals_NullObject_ReturnsFalse()
        {
            NPC npc = new NPC("Андрікус", 100, "чарівник", "головний сюжет", true);
            Assert.False(npc.Equals(null));
        }
    }
}
