namespace Labb7_grp18
{
    public class TreeNode
    {
        // id för noden
        public string Id { get; set; }

        // Typ av nod t.ex. Sjukhus, Avdelning, Rum eller Patient
        public string Type { get; set; }

        // namnet som ska visas i konsolen
        public string Name { get; set; }

         // Första barnet under denna nod
        public TreeNode FirstChild { get; set; }

         // nästa nod på samma nivå
        public TreeNode NextSibling { get; set; }

        // konstruktor som skapar en ny nod
        public TreeNode(string id, string type, string name)
        {
            Id = id;
            Type = type;
            Name = name;
        }
    }
}