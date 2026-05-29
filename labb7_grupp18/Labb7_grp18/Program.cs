namespace Labb7_grp18
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // kör alla tre uppgifter
            Uppgift1();
            Uppgift2();
            Uppgift3();
        }

        static void Uppgift1()
        {
            Console.WriteLine("UPPGIFT 1 - Sjukhushierarki");
            Console.WriteLine();

            // Skapar sjukhuset
            TreeNode sjukhus = new TreeNode("1", "Sjukhus", "Falu lasarett");

            // Skapar avdelningar
            TreeNode akuten = new TreeNode("2", "Avdelning", "Akuten");
            TreeNode medicin = new TreeNode("3", "Avdelning", "Medicinavdelningen");

            // Skapar rum
            TreeNode rum101 = new TreeNode("4", "Rum", "Rum 101");
            TreeNode rum102 = new TreeNode("5", "Rum", "Rum 102");
            TreeNode rum201 = new TreeNode("6", "Rum", "Rum 201");

            // Skapar patienter
            TreeNode patient1 = new TreeNode("7", "Patient", "Anna Svensson");
            TreeNode patient2 = new TreeNode("8", "Patient", "Erik Karlsson");
            TreeNode patient3 = new TreeNode("9", "Patient", "Stina Larsson");
            TreeNode patient4 = new TreeNode("10", "Patient", "Lisa Nilsson");

            // Kopplar vi alla samman
            sjukhus.FirstChild = akuten;
            akuten.NextSibling = medicin;
            akuten.FirstChild = rum101;
            rum101.NextSibling = rum102;
            rum101.FirstChild = patient1;
            patient1.NextSibling = patient2;
            rum102.FirstChild = patient3;
            medicin.FirstChild = rum201;
            rum201.FirstChild = patient4;
            TraversePreOrder(sjukhus, 0);

            Console.WriteLine();
            Console.WriteLine("--------------------------------");
            Console.WriteLine();
        }

        static void TraversePreOrder(TreeNode node, int level)
        {
            // Om noden är tom avslutas metoden
            if (node == null)
            {
                return;
            }

            // Skapar indrag beroende på nivå
            string indent = new string('-', level * 2);

            // Skriver ut noden först
            Console.WriteLine(indent + node.Type + ": " + node.Name);

            // Går ner till första barnet
            TraversePreOrder(node.FirstChild, level + 1);

            // Går sedan till nästa syskon
            TraversePreOrder(node.NextSibling, level);
        }

        static void Uppgift2()
        {
            Console.WriteLine("UPPGIFT 2 - Tidbokningar");
            Console.WriteLine();

            BookingNode root = null;

            // Lägger in tider i osorterad ordning
            root = Insert(root, DateTime.Today.AddHours(9).AddMinutes(45), "Lisa Nilsson");
            root = Insert(root, DateTime.Today.AddHours(8).AddMinutes(0), "Maria Lind");
            root = Insert(root, DateTime.Today.AddHours(10).AddMinutes(30), "Johan Andersson");
            root = Insert(root, DateTime.Today.AddHours(8).AddMinutes(30), "Anna Svensson");
            root = Insert(root, DateTime.Today.AddHours(9).AddMinutes(0), "Erik Karlsson");

            Console.WriteLine("Tidbokningar i kronologisk ordning:");
            Console.WriteLine();

            // Skriver ut bokningar i rätt ordning
            TraverseInOrder(root);

            Console.WriteLine();
            Console.WriteLine("--------------------------------");
            Console.WriteLine();
        }

        static BookingNode Insert(BookingNode node, DateTime time, string patientName)
        {
            // Om platsen är tom skapas en ny nod
            if (node == null)
            {
                return new BookingNode(time, patientName);
            }

            // Tidigare tid hamnar till vänster
            if (time < node.Time)
            {
                node.Left = Insert(node.Left, time, patientName);
            }
            // Senare eller samma tid hamnar till höger
            else
            {
                node.Right = Insert(node.Right, time, patientName);
            }

            return node;
        }

        static void TraverseInOrder(BookingNode node)
        {
            // Om noden är tom avslutas metoden
            if (node == null)
            {
                return;
            }

            // Gå först till vänster
            TraverseInOrder(node.Left);

            // Skriv ut själva bokningen
            Console.WriteLine(node.Time.ToString("HH:mm") + "  " + node.PatientName);

            // Gå sedan till höger
            TraverseInOrder(node.Right);
        }

        static void Uppgift3()
        {
            Console.WriteLine("UPPGIFT 3 - Diagnos-bot");
            Console.WriteLine();

            // Skapar frågor
            DecisionNode start = new DecisionNode("Har du feber över 39 grader?", true);
            DecisionNode svårtAttAndas = new DecisionNode("Har du svårt att andas?", true);
            DecisionNode ontIHalsen = new DecisionNode("Har du ont i halsen?", true);

            // Skapar slutliga råd
            DecisionNode ring112 = new DecisionNode("Ring 112 - AKUT!", false);
            DecisionNode sökVård = new DecisionNode("Sök vård imorgon.", false);
            DecisionNode vila = new DecisionNode("Vila och drick vatten.", false);
            DecisionNode gåJobb = new DecisionNode("Gå och jobba.", false);

            // Om feber ja går man till frågan om andning
            start.Yes = svårtAttAndas;

            // Om feber nej går man till frågan om halsen
            start.No = ontIHalsen;

            // Om svårt att andas ja blir rådet 112
            svårtAttAndas.Yes = ring112;

            // Om svårt att andas nej blir rådet sök vård
            svårtAttAndas.No = sökVård;

            // Om ont i halsen ja blir rådet vila
            ontIHalsen.Yes = vila;

            // Om ont i halsen nej blir rådet gå och jobba
            ontIHalsen.No = gåJobb;

            // Startar beslutsträdet
            RunDecisionTree(start);

            Console.WriteLine();
            Console.WriteLine("--------------------------------");
            Console.WriteLine();
        }

        static void RunDecisionTree(DecisionNode current)
        {
            Console.WriteLine("Välkommen till Diagnos Boten");
            Console.WriteLine("============================");
            Console.WriteLine();

            // Kör så länge noden är en fråga
            while (current.IsQuestion)
            {
                Console.Write(current.Text + " (j/n): ");
                string answer = Console.ReadLine().ToLower();

                // Ja går till Yes
                if (answer == "j")
                {
                    current = current.Yes;
                }
                // Nej går till No
                else if (answer == "n")
                {
                    current = current.No;
                }
                else
                {
                    Console.WriteLine("Svara bara j eller n.");
                }
            }

            // När vi kommer till ett råd skrivs det ut
            Console.WriteLine();
            Console.WriteLine("REKOMMENDATION: " + current.Text);
        }
    }
}