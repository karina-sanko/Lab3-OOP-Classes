namespace Lab3_Classes
{
    public class NPC: IComparable<NPC>, IEquatable<NPC>
    {
        private int age;
        public string Name { get; set; }

        public int Age
        {
            get => age;
            set { age = value<0 ? 0 : value; }
        }
        public string Type { get; set; }
        public string StoryArc { get; set; }
        public bool InteractionAccess { get; set; }

        public NPC(string name, int age, string type, string storyArc, bool interactionAccess)
        {
            Name = name;
            Age = age;
            Type = type;
            StoryArc = storyArc;
            InteractionAccess = interactionAccess;
        }

        // Порівняння об'єктів
        public int CompareTo(NPC? other)
        {
            if (other == null) return 1;

            // Сортування за ім'ям (зростання)
            int nameCompRes = this.Name.CompareTo(other.Name);

            if (nameCompRes != 0)
                return nameCompRes;

            // Сортування за віком (спадання)
            return other.Age.CompareTo(this.Age);
        }

        public bool Equals(NPC? other)
        {
            if (other == null) return false;

            return this.Name == other.Name &&
                   this.Age == other.Age &&
                   this.Type == other.Type &&
                   this.StoryArc == other.StoryArc &&
                   this.InteractionAccess == other.InteractionAccess;
        }

        public override bool Equals(object? obj) => Equals(obj as NPC);

        public override int GetHashCode() => HashCode.Combine(Name, Age, Type, StoryArc, InteractionAccess);

        // Табличний вигляд
        public string ToTable()
        {
            return "\n" +
           $"| {"Характеристика",-15} | {"Значення",-20} |\n" +
           $"|{new string('-', 17)}|{new string('-', 22)}|\n" +
           $"| {"Ім'я",-15} | {Name,-20} |\n" +
           $"| {"Вік",-15} | {Age,-20} |\n" +
           $"| {"Тип",-15} | {Type,-20} |\n" +
           $"| {"Сюжет",-15} | {StoryArc,-20} |\n" +
           $"| {"Взаємодія",-15} | {InteractionAccess,-20} |";
        }

        // Переведення об'єкту в текст
        public override string ToString()
        {
            return $"{Name}, {Age}";
        }

    }
}
