using Microsoft.SqlServer.Server;
using System;
using System.Collections.Generic;
using System.IO;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using System;
using System.Collections.Generic;
using System.IO;
using System.Net;

namespace Outfit_Planner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string auswahl = "";

            List<string> oberteile = ListeLaden("oberteile.txt");
            List<string> hosen = ListeLaden("hosen.txt");
            List<string> schuhe = ListeLaden("schuhe.txt");

            List<string> outfitVerlauf = ListeLaden("outfits.txt");
            List<string> favoriten = ListeLaden("favoriten.txt");

            Dictionary<string, string> farben = DictionaryLaden("farben.txt");
            Dictionary<string, string> styles = DictionaryLaden("styles.txt");

            string letztesOutfit = "";

            if (outfitVerlauf.Count > 0)
            {
                letztesOutfit = outfitVerlauf[outfitVerlauf.Count - 1];
            }

            Random zufall = new Random();

            while (auswahl != "16")
            {
                Console.Clear();

                Console.WriteLine("=================================================");
                Console.WriteLine("           ULTIMATE OUTFIT PLANNER");
                Console.WriteLine("      Plan your outfit, find your style!");
                Console.WriteLine("=================================================");
                Console.WriteLine();

                Console.WriteLine("MEIN KLEIDERSCHRANK");
                Console.WriteLine("1. Kleidungsstück hinzufügen");
                Console.WriteLine("2. Alle Kleidungsstücke anzeigen");
                Console.WriteLine("3. Kleidungsstück suchen");
                Console.WriteLine();

                Console.WriteLine("OUTFIT STUDIO");
                Console.WriteLine("4. Eigenes Outfit zusammenstellen");
                Console.WriteLine("5. Zufälliges Outfit erstellen");
                Console.WriteLine("6. Outfit nach Wetter auswählen");
                Console.WriteLine("7. Outfit nach Anlass auswählen");
                Console.WriteLine("8. Outfit nach Farbe und Style auswählen");
                Console.WriteLine();

                Console.WriteLine("MEINE OUTFITS");
                Console.WriteLine("9. Outfit als Favorit speichern");
                Console.WriteLine("10. Favoriten anzeigen");
                Console.WriteLine("11. Outfit-Verlauf anzeigen");
                Console.WriteLine("12. Letztes Outfit nochmals anzeigen");
                Console.WriteLine();

                Console.WriteLine("WEITERE FUNKTIONEN");
                Console.WriteLine("13. Outfit-Statistik anzeigen");
                Console.WriteLine("14. Hilfe und Informationen");
                Console.WriteLine("15. Alle Daten speichern");
                Console.WriteLine("16. Programm beenden");
                Console.WriteLine("17. Kleidungsstück bearbeiten oder löschen");
                Console.WriteLine("18. Farbe und Style hinzufügen");
                Console.WriteLine("19. Nach Farbe oder Style suchen");
                Console.WriteLine();

                Console.Write("Deine Auswahl: ");
                auswahl = Console.ReadLine();

                if (auswahl == "1")
                {
                    Console.Clear();
                    Console.WriteLine("KLEIDUNGSSTÜCK HINZUFÜGEN");
                    Console.WriteLine();

                    List<string> liste;
                    string kategorie;

                    if (KategorieWaehlen(
                        oberteile, hosen, schuhe,
                        out liste, out kategorie))
                    {
                        Console.Write("Wie viele Kleidungsstücke möchtest du hinzufügen? ");

                        int anzahl;

                        if (int.TryParse(Console.ReadLine(), out anzahl)
                            && anzahl > 0)
                        {
                            for (int i = 0; i < anzahl; i++)
                            {
                                Console.Write("Name des Kleidungsstücks " + (i + 1) + ": ");
                                string name = Console.ReadLine();

                                if (!string.IsNullOrWhiteSpace(name))
                                {
                                    liste.Add(name.Trim());
                                    Console.WriteLine("Kleidungsstück wurde hinzugefügt!");
                                }
                                else
                                {
                                    Console.WriteLine("Der Name darf nicht leer sein.");
                                    i--;
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Ungültige Anzahl!");
                        }
                    }
                }

                else if (auswahl == "2")
                {
                    Console.Clear();
                    Console.WriteLine("ALLE KLEIDUNGSSTÜCKE ANZEIGEN");

                    KleidungAnzeigen("OBERTEILE", oberteile);
                    KleidungAnzeigen("HOSEN", hosen);
                    KleidungAnzeigen("SCHUHE", schuhe);

                    Console.WriteLine();
                    Console.WriteLine("FARBEN UND STYLES");

                    InfosAnzeigen("Oberteil", oberteile, farben, styles);
                    InfosAnzeigen("Hose", hosen, farben, styles);
                    InfosAnzeigen("Schuhe", schuhe, farben, styles);
                }

                else if (auswahl == "3")
                {
                    Console.Clear();
                    Console.WriteLine("KLEIDUNGSSTÜCK SUCHEN");
                    Console.WriteLine();

                    Console.Write("Was suchst du? ");
                    string suche = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(suche))
                    {
                        suche = suche.ToLower();
                        bool gefunden = false;

                        foreach (string name in oberteile)
                        {
                            if (name.ToLower().Contains(suche))
                            {
                                Console.WriteLine("Oberteil: " + name);
                                gefunden = true;
                            }
                        }

                        foreach (string name in hosen)
                        {
                            if (name.ToLower().Contains(suche))
                            {
                                Console.WriteLine("Hose: " + name);
                                gefunden = true;
                            }
                        }

                        foreach (string name in schuhe)
                        {
                            if (name.ToLower().Contains(suche))
                            {
                                Console.WriteLine("Schuhe: " + name);
                                gefunden = true;
                            }
                        }

                        if (!gefunden)
                        {
                            Console.WriteLine("Keine Kleidungsstücke gefunden.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Bitte einen Suchbegriff eingeben.");
                    }
                }

                else if (auswahl == "4")
                {
                    Console.Clear();
                    Console.WriteLine("EIGENES OUTFIT ZUSAMMENSTELLEN");

                    if (oberteile.Count > 0 &&
                        hosen.Count > 0 &&
                        schuhe.Count > 0)
                    {
                        KleidungAnzeigen("OBERTEILE", oberteile);
                        Console.Write("Wähle ein Oberteil: ");
                        int o;

                        if (NummerLesen(oberteile.Count, out o))
                        {
                            KleidungAnzeigen("HOSEN", hosen);
                            Console.Write("Wähle eine Hose: ");
                            int h;

                            if (NummerLesen(hosen.Count, out h))
                            {
                                KleidungAnzeigen("SCHUHE", schuhe);
                                Console.Write("Wähle Schuhe: ");
                                int s;

                                if (NummerLesen(schuhe.Count, out s))
                                {
                                    letztesOutfit = oberteile[o] + ", " +
                                                    hosen[h] + ", " + schuhe[s];

                                    Console.WriteLine();
                                    Console.WriteLine("DEIN OUTFIT:");
                                    Console.WriteLine("Oberteil: " + oberteile[o]);
                                    Console.WriteLine("Hose: " + hosen[h]);
                                    Console.WriteLine("Schuhe: " + schuhe[s]);

                                    outfitVerlauf.Add(letztesOutfit);
                                }
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Du brauchst mindestens ein Kleidungsstück pro Kategorie!");
                    }
                }

                else if (auswahl == "5")
                {
                    Console.Clear();
                    Console.WriteLine("ZUFÄLLIGES OUTFIT ERSTELLEN");

                    if (oberteile.Count > 0 &&
                        hosen.Count > 0 &&
                        schuhe.Count > 0)
                    {
                        int o = zufall.Next(oberteile.Count);
                        int h = zufall.Next(hosen.Count);
                        int s = zufall.Next(schuhe.Count);

                        letztesOutfit = oberteile[o] + ", " +
                                        hosen[h] + ", " + schuhe[s];

                        Console.WriteLine();
                        Console.WriteLine("DEIN ZUFÄLLIGES OUTFIT:");
                        Console.WriteLine("Oberteil: " + oberteile[o]);
                        Console.WriteLine("Hose: " + hosen[h]);
                        Console.WriteLine("Schuhe: " + schuhe[s]);

                        outfitVerlauf.Add(letztesOutfit);
                    }
                    else
                    {
                        Console.WriteLine("Du brauchst mindestens ein Kleidungsstück pro Kategorie!");
                    }
                }

                else if (auswahl == "6")
                {
                    Console.Clear();
                    Console.WriteLine("OUTFIT NACH WETTER");
                    Console.WriteLine();

                    Console.WriteLine("1. Sonnig");
                    Console.WriteLine("2. Regnerisch");
                    Console.WriteLine("3. Kalt");

                    Console.Write("Wie ist das Wetter? ");
                    string wetter = Console.ReadLine();

                    string outfit = "";

                    if (wetter == "1")
                    {
                        outfit = "T-Shirt, Shorts, Sneakers";
                    }
                    else if (wetter == "2")
                    {
                        outfit = "Regenjacke, Lange Hose, Wasserdichte Schuhe";
                    }
                    else if (wetter == "3")
                    {
                        outfit = "Pullover, Jeans, Winterstiefel";
                    }
                    else
                    {
                        Console.WriteLine("Ungültige Wetterauswahl!");
                    }

                    if (outfit != "")
                    {
                        letztesOutfit = outfit;

                        Console.WriteLine();
                        Console.WriteLine("DEIN WETTER-OUTFIT:");
                        Console.WriteLine(letztesOutfit);

                        outfitVerlauf.Add(letztesOutfit);
                    }
                }

                else if (auswahl == "7")
                {
                    Console.Clear();
                    Console.WriteLine("OUTFIT NACH ANLASS");
                    Console.WriteLine();

                    Console.WriteLine("1. Schule");
                    Console.WriteLine("2. Sport");
                    Console.WriteLine("3. Fest");

                    Console.Write("Was ist der Anlass? ");
                    string anlass = Console.ReadLine();

                    string outfit = "";

                    if (anlass == "1")
                    {
                        outfit = "Hoodie, Jeans, Sneakers";
                    }
                    else if (anlass == "2")
                    {
                        outfit = "Sport T-Shirt, Sporthose, Sportschuhe";
                    }
                    else if (anlass == "3")
                    {
                        outfit = "Hemd, Stoffhose, Elegante Schuhe";
                    }
                    else
                    {
                        Console.WriteLine("Ungültiger Anlass!");
                    }

                    if (outfit != "")
                    {
                        letztesOutfit = outfit;

                        Console.WriteLine();
                        Console.WriteLine("DEIN ANLASS-OUTFIT:");
                        Console.WriteLine(letztesOutfit);

                        outfitVerlauf.Add(letztesOutfit);
                    }
                }

                else if (auswahl == "8")
                {
                    Console.Clear();
                    Console.WriteLine("OUTFIT NACH FARBE UND STYLE");
                    Console.WriteLine();

                    Console.Write("Welche Farbe möchtest du? ");
                    string farbe = Console.ReadLine();

                    Console.Write("Welchen Style möchtest du? ");
                    string style = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(farbe) &&
                        !string.IsNullOrWhiteSpace(style))
                    {
                        string oberteil = PassendesKleidungsstueck(
                            oberteile, "Oberteil", farbe, style, farben, styles);

                        string hose = PassendesKleidungsstueck(
                            hosen, "Hose", farbe, style, farben, styles);

                        string schuh = PassendesKleidungsstueck(
                            schuhe, "Schuhe", farbe, style, farben, styles);

                        if (oberteil != "" && hose != "" && schuh != "")
                        {
                            letztesOutfit = oberteil + ", " +
                                            hose + ", " + schuh;

                            Console.WriteLine();
                            Console.WriteLine("DEIN OUTFIT:");
                            Console.WriteLine(letztesOutfit);

                            outfitVerlauf.Add(letztesOutfit);
                        }
                        else
                        {
                            Console.WriteLine("Kein vollständiges Outfit gefunden.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Farbe und Style dürfen nicht leer sein.");
                    }
                }

                else if (auswahl == "9")
                {
                    Console.Clear();
                    Console.WriteLine("OUTFIT ALS FAVORIT SPEICHERN");
                    Console.WriteLine();

                    if (letztesOutfit != "")
                    {
                        Console.WriteLine("Dein letztes Outfit:");
                        Console.WriteLine(letztesOutfit);

                        Console.Write("Möchtest du es speichern? (ja/nein): ");
                        string antwort = Console.ReadLine();

                        if (antwort != null && antwort.ToLower() == "ja")
                        {
                            if (!favoriten.Contains(letztesOutfit))
                            {
                                favoriten.Add(letztesOutfit);
                                Console.WriteLine("Outfit wurde als Favorit gespeichert!");
                            }
                            else
                            {
                                Console.WriteLine("Dieses Outfit ist bereits gespeichert.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Outfit wurde nicht gespeichert.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Du hast noch kein Outfit erstellt!");
                    }
                }

                else if (auswahl == "10")
                {
                    Console.Clear();
                    Console.WriteLine("MEINE FAVORITEN");

                    KleidungAnzeigen("FAVORITEN", favoriten);
                }

                else if (auswahl == "11")
                {
                    Console.Clear();
                    Console.WriteLine("OUTFIT-VERLAUF");

                    KleidungAnzeigen("ERSTELLTE OUTFITS", outfitVerlauf);
                }

                else if (auswahl == "12")
                {
                    Console.Clear();
                    Console.WriteLine("LETZTES OUTFIT");

                    if (letztesOutfit != "")
                    {
                        Console.WriteLine("Dein letztes Outfit war:");
                        Console.WriteLine(letztesOutfit);
                    }
                    else
                    {
                        Console.WriteLine("Du hast noch kein Outfit erstellt.");
                    }
                }

                else if (auswahl == "13")
                {
                    Console.Clear();
                    Console.WriteLine("OUTFIT-STATISTIK");
                    Console.WriteLine();

                    int gesamt = oberteile.Count + hosen.Count + schuhe.Count;

                    Console.WriteLine("Anzahl Oberteile: " + oberteile.Count);
                    Console.WriteLine("Anzahl Hosen: " + hosen.Count);
                    Console.WriteLine("Anzahl Schuhe: " + schuhe.Count);
                    Console.WriteLine();
                    Console.WriteLine("Kleidungsstücke insgesamt: " + gesamt);
                    Console.WriteLine("Erstellte Outfits: " + outfitVerlauf.Count);
                    Console.WriteLine("Gespeicherte Favoriten: " + favoriten.Count);
                    Console.WriteLine("Kleidungsstücke mit Farbangaben: " + farben.Count);
                }

                else if (auswahl == "14")
                {
                    Console.Clear();
                    Console.WriteLine("HILFE UND INFORMATIONEN");
                    Console.WriteLine();

                    Console.WriteLine("Willkommen beim Ultimate Outfit Planner!");
                    Console.WriteLine("Hier kannst du deine Kleidung verwalten");
                    Console.WriteLine("und verschiedene Outfits erstellen.");
                    Console.WriteLine();

                    Console.WriteLine("1. Kleidungsstück hinzufügen");
                    Console.WriteLine("2. Alle Kleidungsstücke anzeigen");
                    Console.WriteLine("3. Kleidungsstück suchen");
                    Console.WriteLine("4. Eigenes Outfit zusammenstellen");
                    Console.WriteLine("5. Zufälliges Outfit erstellen");
                    Console.WriteLine("6. Outfit nach Wetter auswählen");
                    Console.WriteLine("7. Outfit nach Anlass auswählen");
                    Console.WriteLine("8. Outfit nach Farbe und Style auswählen");
                    Console.WriteLine("9. Outfit als Favorit speichern");
                    Console.WriteLine("10. Favoriten anzeigen");
                    Console.WriteLine("11. Outfit-Verlauf anzeigen");
                    Console.WriteLine("12. Letztes Outfit anzeigen");
                    Console.WriteLine("13. Outfit-Statistik anzeigen");
                    Console.WriteLine("14. Hilfe und Informationen");
                    Console.WriteLine("15. Alle Daten speichern");
                    Console.WriteLine("16. Programm beenden");
                    Console.WriteLine("17. Kleidungsstück bearbeiten oder löschen");
                    Console.WriteLine("18. Farbe und Style hinzufügen");
                    Console.WriteLine("19. Nach Farbe oder Style suchen");
                }

                else if (auswahl == "15")
                {
                    Console.Clear();
                    Console.WriteLine("ALLE DATEN SPEICHERN");

                    DatenSpeichern(
                        oberteile, hosen, schuhe,
                        outfitVerlauf, favoriten,
                        farben, styles);

                    Console.WriteLine("Alle Daten wurden gespeichert!");
                }

                else if (auswahl == "16")
                {
                    Console.Clear();

                    DatenSpeichern(
                        oberteile, hosen, schuhe,
                        outfitVerlauf, favoriten,
                        farben, styles);

                    Console.WriteLine("======================================");
                    Console.WriteLine("       ULTIMATE OUTFIT PLANNER");
                    Console.WriteLine("======================================");
                    Console.WriteLine();

                    Console.WriteLine("Alle Daten wurden gespeichert!");
                    Console.WriteLine("Danke, dass du den Outfit Planner benutzt hast!");
                    Console.WriteLine("Bis zum nächsten Mal!");
                    Console.WriteLine();

                    Console.WriteLine("Drücke eine Taste zum Beenden.");
                    Console.ReadKey();
                }

                else if (auswahl == "17")
                {
                    Console.Clear();
                    Console.WriteLine("KLEIDUNGSSTÜCK BEARBEITEN ODER LÖSCHEN");

                    List<string> liste;
                    string kategorie;

                    if (KategorieWaehlen(
                        oberteile, hosen, schuhe,
                        out liste, out kategorie))
                    {
                        if (liste.Count > 0)
                        {
                            KleidungAnzeigen("KLEIDUNGSSTÜCKE", liste);

                            Console.Write("Nummer des Kleidungsstücks: ");
                            int index;

                            if (NummerLesen(liste.Count, out index))
                            {
                                string alterName = liste[index];
                                string alterSchluessel =
                                    Schluessel(kategorie, alterName);

                                Console.WriteLine();
                                Console.WriteLine("1. Kleidungsstück bearbeiten");
                                Console.WriteLine("2. Kleidungsstück löschen");

                                Console.Write("Deine Auswahl: ");
                                string aktion = Console.ReadLine();

                                if (aktion == "1")
                                {
                                    Console.Write("Neuer Name: ");
                                    string neuerName = Console.ReadLine();

                                    if (!string.IsNullOrWhiteSpace(neuerName))
                                    {
                                        neuerName = neuerName.Trim();

                                        string neuerSchluessel =
                                            Schluessel(kategorie, neuerName);

                                        if (alterSchluessel != neuerSchluessel &&
                                            farben.ContainsKey(alterSchluessel))
                                        {
                                            farben[neuerSchluessel] =
                                                farben[alterSchluessel];

                                            if (!AndererEintragVorhanden(
                                                liste, index, alterName))
                                            {
                                                farben.Remove(alterSchluessel);
                                            }
                                        }

                                        if (alterSchluessel != neuerSchluessel &&
                                            styles.ContainsKey(alterSchluessel))
                                        {
                                            styles[neuerSchluessel] =
                                                styles[alterSchluessel];

                                            if (!AndererEintragVorhanden(
                                                liste, index, alterName))
                                            {
                                                styles.Remove(alterSchluessel);
                                            }
                                        }

                                        liste[index] = neuerName;

                                        Console.WriteLine("Kleidungsstück wurde geändert!");

                                        DatenSpeichern(
                                            oberteile, hosen, schuhe,
                                            outfitVerlauf, favoriten,
                                            farben, styles);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Der Name darf nicht leer sein.");
                                    }
                                }
                                else if (aktion == "2")
                                {
                                    Console.Write("Wirklich löschen? (ja/nein): ");
                                    string antwort = Console.ReadLine();

                                    if (antwort != null &&
                                        antwort.ToLower() == "ja")
                                    {
                                        liste.RemoveAt(index);

                                        if (!liste.Contains(alterName))
                                        {
                                            farben.Remove(alterSchluessel);
                                            styles.Remove(alterSchluessel);
                                        }

                                        Console.WriteLine("Kleidungsstück wurde gelöscht!");

                                        DatenSpeichern(
                                            oberteile, hosen, schuhe,
                                            outfitVerlauf, favoriten,
                                            farben, styles);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Löschen abgebrochen.");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Ungültige Auswahl!");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Diese Kategorie ist leer.");
                        }
                    }
                }

                else if (auswahl == "18")
                {
                    Console.Clear();
                    Console.WriteLine("FARBE UND STYLE HINZUFÜGEN");

                    List<string> liste;
                    string kategorie;

                    if (KategorieWaehlen(
                        oberteile, hosen, schuhe,
                        out liste, out kategorie))
                    {
                        if (liste.Count > 0)
                        {
                            KleidungAnzeigen("KLEIDUNGSSTÜCKE", liste);

                            Console.Write("Nummer des Kleidungsstücks: ");
                            int index;

                            if (NummerLesen(liste.Count, out index))
                            {
                                string name = liste[index];

                                Console.Write("Farbe: ");
                                string farbe = Console.ReadLine();

                                Console.Write("Style: ");
                                string style = Console.ReadLine();

                                if (!string.IsNullOrWhiteSpace(farbe) &&
                                    !string.IsNullOrWhiteSpace(style))
                                {
                                    string schluessel = Schluessel(kategorie, name);

                                    farben[schluessel] = farbe.Trim();
                                    styles[schluessel] = style.Trim();

                                    DatenSpeichern(
                                        oberteile, hosen, schuhe,
                                        outfitVerlauf, favoriten,
                                        farben, styles);

                                    Console.WriteLine();
                                    Console.WriteLine("Informationen wurden gespeichert!");
                                    Console.WriteLine("Kleidungsstück: " + name);
                                    Console.WriteLine("Farbe: " + farbe);
                                    Console.WriteLine("Style: " + style);
                                }
                                else
                                {
                                    Console.WriteLine("Farbe und Style dürfen nicht leer sein.");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Diese Kategorie ist leer.");
                        }
                    }
                }

                else if (auswahl == "19")
                {
                    Console.Clear();
                    Console.WriteLine("NACH FARBE ODER STYLE SUCHEN");
                    Console.WriteLine();

                    Console.WriteLine("1. Nach Farbe suchen");
                    Console.WriteLine("2. Nach Style suchen");

                    Console.Write("Deine Auswahl: ");
                    string art = Console.ReadLine();

                    if (art == "1" || art == "2")
                    {
                        Console.Write("Suchbegriff: ");
                        string suche = Console.ReadLine();

                        if (!string.IsNullOrWhiteSpace(suche))
                        {
                            Dictionary<string, string> dictionary;

                            if (art == "1")
                            {
                                dictionary = farben;
                            }
                            else
                            {
                                dictionary = styles;
                            }

                            bool gefunden = false;

                            foreach (string schluessel in dictionary.Keys)
                            {
                                string wert = dictionary[schluessel];

                                if (wert.IndexOf(
                                    suche, StringComparison.OrdinalIgnoreCase) >= 0)
                                {
                                    Console.WriteLine();
                                    Console.WriteLine("Kleidungsstück: " + schluessel);
                                    Console.WriteLine("Eigenschaft: " + wert);

                                    gefunden = true;
                                }
                            }

                            if (!gefunden)
                            {
                                Console.WriteLine("Keine passenden Kleidungsstücke gefunden.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Bitte einen Suchbegriff eingeben.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ungültige Auswahl!");
                    }
                }

                else
                {
                    Console.WriteLine("Ungültige Auswahl. Bitte wähle 1 bis 19.");
                }

                if (auswahl != "16")
                {
                    Console.WriteLine();
                    Console.WriteLine("Drücke eine Taste, um zum Menü zurückzukehren.");
                    Console.ReadKey();
                }
            }
        }

        static void KleidungAnzeigen(string titel, List<string> liste)
        {
            Console.WriteLine();
            Console.WriteLine(titel + ":");

            if (liste.Count == 0)
            {
                Console.WriteLine("Keine Einträge vorhanden.");
            }
            else
            {
                for (int i = 0; i < liste.Count; i++)
                {
                    Console.WriteLine((i + 1) + ". " + liste[i]);
                }
            }
        }

        static bool KategorieWaehlen(
            List<string> oberteile,
            List<string> hosen,
            List<string> schuhe,
            out List<string> liste,
            out string kategorie)
        {
            liste = null;
            kategorie = "";

            Console.WriteLine();
            Console.WriteLine("1. Oberteile");
            Console.WriteLine("2. Hosen");
            Console.WriteLine("3. Schuhe");

            Console.Write("Kategorie auswählen: ");
            string eingabe = Console.ReadLine();

            if (eingabe == "1")
            {
                liste = oberteile;
                kategorie = "Oberteil";
                return true;
            }
            else if (eingabe == "2")
            {
                liste = hosen;
                kategorie = "Hose";
                return true;
            }
            else if (eingabe == "3")
            {
                liste = schuhe;
                kategorie = "Schuhe";
                return true;
            }

            Console.WriteLine("Ungültige Kategorie!");
            return false;
        }

        static bool NummerLesen(int anzahl, out int index)
        {
            index = -1;
            int nummer;

            if (int.TryParse(Console.ReadLine(), out nummer) &&
                nummer >= 1 &&
                nummer <= anzahl)
            {
                index = nummer - 1;
                return true;
            }

            Console.WriteLine("Ungültige Nummer!");
            return false;
        }

        static List<string> ListeLaden(string dateiname)
        {
            if (File.Exists(dateiname))
            {
                return new List<string>(File.ReadAllLines(dateiname));
            }

            return new List<string>();
        }

        static string Schluessel(string kategorie, string name)
        {
            return kategorie + "|" + name;
        }

        static bool AndererEintragVorhanden(
            List<string> liste, int index, string name)
        {
            for (int i = 0; i < liste.Count; i++)
            {
                if (i != index && liste[i] == name)
                {
                    return true;
                }
            }

            return false;
        }

        static void InfosAnzeigen(
            string kategorie,
            List<string> liste,
            Dictionary<string, string> farben,
            Dictionary<string, string> styles)
        {
            foreach (string name in liste)
            {
                string schluessel = Schluessel(kategorie, name);

                if (farben.ContainsKey(schluessel) &&
                    styles.ContainsKey(schluessel))
                {
                    Console.WriteLine(
                        kategorie + ": " + name +
                        " | Farbe: " + farben[schluessel] +
                        " | Style: " + styles[schluessel]);
                }
            }
        }

        static string PassendesKleidungsstueck(
            List<string> liste,
            string kategorie,
            string farbe,
            string style,
            Dictionary<string, string> farben,
            Dictionary<string, string> styles)
        {
            foreach (string name in liste)
            {
                string schluessel = Schluessel(kategorie, name);

                if (farben.ContainsKey(schluessel) &&
                    styles.ContainsKey(schluessel))
                {
                    bool farbePasst =
                        farben[schluessel].IndexOf(
                            farbe, StringComparison.OrdinalIgnoreCase) >= 0;

                    bool stylePasst =
                        styles[schluessel].IndexOf(
                            style, StringComparison.OrdinalIgnoreCase) >= 0;

                    if (farbePasst && stylePasst)
                    {
                        return name;
                    }
                }
            }

            return "";
        }

        static Dictionary<string, string> DictionaryLaden(string dateiname)
        {
            Dictionary<string, string> daten =
                new Dictionary<string, string>();

            if (File.Exists(dateiname))
            {
                string[] zeilen = File.ReadAllLines(dateiname);

                foreach (string zeile in zeilen)
                {
                    int position = zeile.IndexOf(';');

                    if (position > 0)
                    {
                        string schluessel = zeile.Substring(0, position);
                        string wert = zeile.Substring(position + 1);

                        daten[schluessel] = wert;
                    }
                }
            }

            return daten;
        }

        static void DictionarySpeichern(
            string dateiname,
            Dictionary<string, string> daten)
        {
            List<string> zeilen = new List<string>();

            foreach (string schluessel in daten.Keys)
            {
                zeilen.Add(schluessel + ";" + daten[schluessel]);
            }

            File.WriteAllLines(dateiname, zeilen);
        }

        static void DatenSpeichern(
            List<string> oberteile,
            List<string> hosen,
            List<string> schuhe,
            List<string> outfitVerlauf,
            List<string> favoriten,
            Dictionary<string, string> farben,
            Dictionary<string, string> styles)
        {
            File.WriteAllLines("oberteile.txt", oberteile);
            File.WriteAllLines("hosen.txt", hosen);
            File.WriteAllLines("schuhe.txt", schuhe);

            File.WriteAllLines("outfits.txt", outfitVerlauf);
            File.WriteAllLines("favoriten.txt", favoriten);

            DictionarySpeichern("farben.txt", farben);
            DictionarySpeichern("styles.txt", styles);
        }
    }
}
