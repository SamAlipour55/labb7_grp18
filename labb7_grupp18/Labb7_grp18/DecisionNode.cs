namespace Labb7_grp18
{
    public class DecisionNode
    {
         // texten är antingen en fråga eller ett råd
        public string Text { get; set; }

         // true betyder fråga, false betyder slutligt råd
        public bool IsQuestion { get; set; }

          // nästa nod om användaren svarar ja
        public DecisionNode Yes { get; set; }

          // Nästa nod om användaren svarar nej
        public DecisionNode No { get; set; }

         // Konstruktor som skapar en ny beslutspunkt
        public DecisionNode(string text, bool isQuestion)
        {
            Text = text;
            IsQuestion = isQuestion;
        }
    }
}