using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BibliothequeNumerique
{
    // ==================== PARTIE 1: MODÉLISATION OBJET ====================
    
    // Classe abstraite Document
    public abstract class Document
    {
        public Guid Id { get; set; }
        public string Titre { get; set; }
        public string Auteur { get; set; }
        public int Annee { get; set; }

        protected Document(string titre, string auteur, int annee)
        {
            Id = Guid.NewGuid();
            Titre = titre;
            Auteur = auteur;
            Annee = annee;
        }

        // Pour la reconstruction depuis fichier
        protected Document(Guid id, string titre, string auteur, int annee)
        {
            Id = id;
            Titre = titre;
            Auteur = auteur;
            Annee = annee;
        }

        public abstract void AfficherDetails();
        public abstract string ToCSV();
    }

    // Classe Livre
    public class Livre : Document
    {
        public int NombrePages { get; set; }

        public Livre(string titre, string auteur, int annee, int nombrePages)
            : base(titre, auteur, annee)
        {
            NombrePages = nombrePages;
        }

        public Livre(Guid id, string titre, string auteur, int annee, int nombrePages)
            : base(id, titre, auteur, annee)
        {
            NombrePages = nombrePages;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[LIVRE] {Titre}");
            Console.WriteLine($"  ID: {Id}");
            Console.WriteLine($"  Auteur: {Auteur}");
            Console.WriteLine($"  Année: {Annee}");
            Console.WriteLine($"  Nombre de pages: {NombrePages}");
        }

        public override string ToCSV()
        {
            return $"Livre;{Id};{Titre};{Auteur};{Annee};{NombrePages}";
        }
    }

    // Classe Magazine
    public class Magazine : Document
    {
        public int Numero { get; set; }

        public Magazine(string titre, string auteur, int annee, int numero)
            : base(titre, auteur, annee)
        {
            Numero = numero;
        }

        public Magazine(Guid id, string titre, string auteur, int annee, int numero)
            : base(id, titre, auteur, annee)
        {
            Numero = numero;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[MAGAZINE] {Titre}");
            Console.WriteLine($"  ID: {Id}");
            Console.WriteLine($"  Auteur: {Auteur}");
            Console.WriteLine($"  Année: {Annee}");
            Console.WriteLine($"  Numéro: {Numero}");
        }

        public override string ToCSV()
        {
            return $"Magazine;{Id};{Titre};{Auteur};{Annee};{Numero}";
        }
    }

    // Classe DocumentPDF
    public class DocumentPDF : Document
    {
        public double TailleEnMo { get; set; }

        public DocumentPDF(string titre, string auteur, int annee, double tailleEnMo)
            : base(titre, auteur, annee)
        {
            TailleEnMo = tailleEnMo;
        }

        public DocumentPDF(Guid id, string titre, string auteur, int annee, double tailleEnMo)
            : base(id, titre, auteur, annee)
        {
            TailleEnMo = tailleEnMo;
        }

        public override void AfficherDetails()
        {
            Console.WriteLine($"[PDF] {Titre}");
            Console.WriteLine($"  ID: {Id}");
            Console.WriteLine($"  Auteur: {Auteur}");
            Console.WriteLine($"  Année: {Annee}");
            Console.WriteLine($"  Taille: {TailleEnMo} Mo");
        }

        public override string ToCSV()
        {
            return $"DocumentPDF;{Id};{Titre};{Auteur};{Annee};{TailleEnMo}";
        }
    }

    // ==================== PARTIE 2: GESTION DES ERREURS ====================
    
    // Exception personnalisée
    public class DocumentNonTrouveException : Exception
    {
        public DocumentNonTrouveException(string message) : base(message) { }
    }

    // ==================== CLASSE BIBLIOTHÈQUE ====================
    
    public class Bibliotheque
    {
        private List<Document> documents;

        public Bibliotheque()
        {
            documents = new List<Document>();
        }

        public void AjouterDocument(Document document)
        {
            if (document == null)
                throw new ArgumentNullException(nameof(document));

            documents.Add(document);
            Console.WriteLine($"✓ Document ajouté avec succès (ID: {document.Id})");
        }

        public void SupprimerDocument(Guid id)
        {
            var document = documents.FirstOrDefault(d => d.Id == id);
            
            if (document == null)
                throw new DocumentNonTrouveException($"Aucun document trouvé avec l'ID: {id}");

            documents.Remove(document);
            Console.WriteLine($"✓ Document supprimé avec succès");
        }

        public List<Document> Rechercher(string motCle)
        {
            if (string.IsNullOrWhiteSpace(motCle))
                return new List<Document>();

            var resultats = documents.Where(d =>
                d.Titre.Contains(motCle, StringComparison.OrdinalIgnoreCase) ||
                d.Auteur.Contains(motCle, StringComparison.OrdinalIgnoreCase)
            ).ToList();

            return resultats;
        }

        public void AfficherTous()
        {
            if (documents.Count == 0)
            {
                Console.WriteLine("📚 La bibliothèque est vide.");
                return;
            }

            Console.WriteLine($"\n📚 Bibliothèque ({documents.Count} document(s)):");
            Console.WriteLine("=".PadRight(60, '='));
            
            foreach (var doc in documents)
            {
                doc.AfficherDetails();
                Console.WriteLine("-".PadRight(60, '-'));
            }
        }

        // ==================== PARTIE 3: FLUX DE DONNÉES ====================
        
        public void Sauvegarder(string cheminFichier)
        {
            try
            {
                using (FileStream fs = new FileStream(cheminFichier, FileMode.Create))
                using (StreamWriter writer = new StreamWriter(fs))
                {
                    foreach (var doc in documents)
                    {
                        writer.WriteLine(doc.ToCSV());
                    }
                }
                Console.WriteLine($"✓ Bibliothèque sauvegardée dans: {cheminFichier}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"✗ Erreur d'accès au fichier: {ex.Message}");
                throw;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"✗ Erreur lors de la sauvegarde: {ex.Message}");
                throw;
            }
        }

        public void Charger(string cheminFichier)
        {
            try
            {
                if (!File.Exists(cheminFichier))
                    throw new FileNotFoundException($"Le fichier '{cheminFichier}' est introuvable.");

                documents.Clear();
                int ligneNum = 0;

                using (FileStream fs = new FileStream(cheminFichier, FileMode.Open))
                using (StreamReader reader = new StreamReader(fs))
                {
                    string ligne;
                    while ((ligne = reader.ReadLine()) != null)
                    {
                        ligneNum++;
                        try
                        {
                            var doc = ParseLigneCSV(ligne);
                            documents.Add(doc);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"⚠ Erreur ligne {ligneNum}: {ex.Message}");
                        }
                    }
                }

                Console.WriteLine($"✓ Bibliothèque chargée: {documents.Count} document(s) récupéré(s)");
            }
            catch (FileNotFoundException ex)
            {
                Console.WriteLine($"✗ {ex.Message}");
                throw;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"✗ Erreur d'accès au fichier: {ex.Message}");
                throw;
            }
        }

        private Document ParseLigneCSV(string ligne)
        {
            var parts = ligne.Split(';');

            if (parts.Length < 6)
                throw new FormatException("Format de ligne incorrect (nombre de champs insuffisant)");

            string type = parts[0];
            Guid id = Guid.Parse(parts[1]);
            string titre = parts[2];
            string auteur = parts[3];
            int annee = int.Parse(parts[4]);

            switch (type)
            {
                case "Livre":
                    int nombrePages = int.Parse(parts[5]);
                    return new Livre(id, titre, auteur, annee, nombrePages);

                case "Magazine":
                    int numero = int.Parse(parts[5]);
                    return new Magazine(id, titre, auteur, annee, numero);

                case "DocumentPDF":
                    double taille = double.Parse(parts[5]);
                    return new DocumentPDF(id, titre, auteur, annee, taille);

                default:
                    throw new FormatException($"Type de document inconnu: {type}");
            }
        }
    }

    // ==================== PARTIE 4: PROGRAMME PRINCIPAL ====================
    
    class Program
    {
        static Bibliotheque biblio = new Bibliotheque();
        static string fichierDefaut = "bibliotheque_sauvegarde.txt";

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("╔════════════════════════════════════════════════════════╗");
            Console.WriteLine("║    BIBLIOTHÈQUE NUMÉRIQUE - SYSTÈME DE GESTION        ║");
            Console.WriteLine("╚════════════════════════════════════════════════════════╝");

            bool continuer = true;

            while (continuer)
            {
                try
                {
                    AfficherMenu();
                    int choix = LireChoix();

                    switch (choix)
                    {
                        case 1:
                            AjouterDocument();
                            break;
                        case 2:
                            biblio.AfficherTous();
                            break;
                        case 3:
                            RechercherDocument();
                            break;
                        case 4:
                            SupprimerDocument();
                            break;
                        case 5:
                            SauvegarderBibliotheque();
                            break;
                        case 6:
                            ChargerBibliotheque();
                            break;
                        case 7:
                            continuer = false;
                            Console.WriteLine("\n👋 Au revoir!");
                            break;
                        default:
                            Console.WriteLine("✗ Choix invalide. Veuillez choisir entre 1 et 7.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n✗ Erreur: {ex.Message}");
                }

                if (continuer)
                {
                    Console.WriteLine("\nAppuyez sur une touche pour continuer...");
                    Console.ReadKey();
                }
            }
        }

        static void AfficherMenu()
        {
            Console.WriteLine("\n" + "=".PadRight(60, '='));
            Console.WriteLine("MENU PRINCIPAL");
            Console.WriteLine("=".PadRight(60, '='));
            Console.WriteLine("1. Ajouter un document");
            Console.WriteLine("2. Afficher tous les documents");
            Console.WriteLine("3. Rechercher par mot-clé");
            Console.WriteLine("4. Supprimer un document");
            Console.WriteLine("5. Sauvegarder dans un fichier");
            Console.WriteLine("6. Charger depuis un fichier");
            Console.WriteLine("7. Quitter");
            Console.WriteLine("=".PadRight(60, '='));
            Console.Write("Votre choix: ");
        }

        static int LireChoix()
        {
            if (int.TryParse(Console.ReadLine(), out int choix))
                return choix;
            return -1;
        }

        static void AjouterDocument()
        {
            Console.WriteLine("\n--- AJOUTER UN DOCUMENT ---");
            Console.WriteLine("Type de document:");
            Console.WriteLine("1. Livre");
            Console.WriteLine("2. Magazine");
            Console.WriteLine("3. Document PDF");
            Console.Write("Choix: ");

            int type = LireChoix();

            Console.Write("Titre: ");
            string titre = Console.ReadLine();

            Console.Write("Auteur: ");
            string auteur = Console.ReadLine();

            Console.Write("Année: ");
            int annee = int.Parse(Console.ReadLine());

            Document doc = null;

            switch (type)
            {
                case 1:
                    Console.Write("Nombre de pages: ");
                    int pages = int.Parse(Console.ReadLine());
                    doc = new Livre(titre, auteur, annee, pages);
                    break;

                case 2:
                    Console.Write("Numéro du magazine: ");
                    int numero = int.Parse(Console.ReadLine());
                    doc = new Magazine(titre, auteur, annee, numero);
                    break;

                case 3:
                    Console.Write("Taille en Mo: ");
                    double taille = double.Parse(Console.ReadLine());
                    doc = new DocumentPDF(titre, auteur, annee, taille);
                    break;

                default:
                    Console.WriteLine("Type invalide.");
                    return;
            }

            biblio.AjouterDocument(doc);
        }

        static void RechercherDocument()
        {
            Console.WriteLine("\n--- RECHERCHER UN DOCUMENT ---");
            Console.Write("Mot-clé (titre ou auteur): ");
            string motCle = Console.ReadLine();

            var resultats = biblio.Rechercher(motCle);

            if (resultats.Count == 0)
            {
                Console.WriteLine("✗ Aucun document trouvé.");
                return;
            }

            Console.WriteLine($"\n✓ {resultats.Count} résultat(s) trouvé(s):");
            Console.WriteLine("=".PadRight(60, '='));
            foreach (var doc in resultats)
            {
                doc.AfficherDetails();
                Console.WriteLine("-".PadRight(60, '-'));
            }
        }

        static void SupprimerDocument()
        {
            Console.WriteLine("\n--- SUPPRIMER UN DOCUMENT ---");
            Console.Write("ID du document: ");
            string idStr = Console.ReadLine();

            if (Guid.TryParse(idStr, out Guid id))
            {
                biblio.SupprimerDocument(id);
            }
            else
            {
                Console.WriteLine("✗ Format d'ID invalide.");
            }
        }

        static void SauvegarderBibliotheque()
        {
            Console.WriteLine("\n--- SAUVEGARDER LA BIBLIOTHÈQUE ---");
            Console.Write($"Nom du fichier [{fichierDefaut}]: ");
            string fichier = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fichier))
                fichier = fichierDefaut;

            biblio.Sauvegarder(fichier);
        }

        static void ChargerBibliotheque()
        {
            Console.WriteLine("\n--- CHARGER LA BIBLIOTHÈQUE ---");
            Console.Write($"Nom du fichier [{fichierDefaut}]: ");
            string fichier = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(fichier))
                fichier = fichierDefaut;

            biblio.Charger(fichier);
        }
    }
}