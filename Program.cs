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

namespace Outfit_Planner
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string auswahl = "";

            // Listen für Kleidungsstücke
            List<string> oberteile = new List<string>();
            List<string> hosen = new List<string>();
            List<string> schuhe = new List<string>();

            // Gespeicherte Kleidungsstücke laden
            if (File.Exists("oberteile.txt"))
            {
                oberteile = new List<string>(File.ReadAllLines("oberteile.txt"));
            }

            if (File.Exists("hosen.txt"))
            {
                hosen = new List<string>(File.ReadAllLines("hosen.txt"));
            }

            if (File.Exists("schuhe.txt"))
            {
                schuhe = new List<string>(File.ReadAllLines("schuhe.txt"));
            }

            // Outfit-Verlauf und Favoriten
            List<string> outfitVerlauf = new List<string>();
            List<string> favoriten = new List<string>();

            // Gespeicherte Outfits laden
            if (File.Exists("outfits.txt"))
            {
                outfitVerlauf = new List<string>(File.ReadAllLines("outfits.txt"));
            }

            // Gespeicherte Favoriten laden
            if (File.Exists("favoriten.txt"))
            {
                favoriten = new List<string>(File.ReadAllLines("favoriten.txt"));
            }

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
                Console.WriteLine();

                Console.Write("Deine Auswahl: ");
                auswahl = Console.ReadLine();

                // AUSWAHL 1: KLEIDUNGSSTÜCK HINZUFÜGEN

                if (auswahl == "1")
                {
                    Console.Clear();
                    Console.WriteLine("KLEIDUNGSSTÜCK HINZUFÜGEN");
                    Console.WriteLine();

                    Console.WriteLine("1. Oberteil");
                    Console.WriteLine("2. Hose");
                    Console.WriteLine("3. Schuhe");

                    Console.Write("Kategorie auswählen: ");
                    string kategorie = Console.ReadLine();

                    if (kategorie == "1" || kategorie == "2" || kategorie == "3")
                    {
                        Console.Write("Wie viele Kleidungsstücke möchtest du hinzufügen? ");

                        int anzahl;

                        if (int.TryParse(Console.ReadLine(), out anzahl) && anzahl > 0)
                        {
                            for (int i = 0; i < anzahl; i++)
                            {
                                Console.Write("Name des Kleidungsstücks " + (i + 1) + ": ");
                                string name = Console.ReadLine();

                                if (!string.IsNullOrWhiteSpace(name))
                                {
                                    if (kategorie == "1")
                                    {
                                        oberteile.Add(name);
                                    }
                                    else if (kategorie == "2")
                                    {
                                        hosen.Add(name);
                                    }
                                    else if (kategorie == "3")
                                    {
                                        schuhe.Add(name);
                                    }

                                    Console.WriteLine("Kleidungsstück wurde hinzugefügt!");
                                }
                                else
                                {
                                    Console.WriteLine("Der Name darf nicht leer sein.");
                                    i--;
                                }
                            }

                            Console.WriteLine();
                            Console.WriteLine("Alle Kleidungsstücke wurden eingegeben.");
                        }
                        else
                        {
                            Console.WriteLine("Ungültige Anzahl!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Ungültige Kategorie!");
                    }
                }

                // AUSWAHL 2: ALLE KLEIDUNGSSTÜCKE ANZEIGEN

                else if (auswahl == "2")
                {
                    Console.Clear();
                    Console.WriteLine("ALLE KLEIDUNGSSTÜCKE ANZEIGEN");
                    Console.WriteLine();

                    Console.WriteLine("OBERTEILE:");

                    for (int i = 0; i < oberteile.Count; i++)
                    {
                        Console.WriteLine((i + 1) + ". " + oberteile[i]);
                    }

                    Console.WriteLine();
                    Console.WriteLine("HOSEN:");

                    for (int i = 0; i < hosen.Count; i++)
                    {
                        Console.WriteLine((i + 1) + ". " + hosen[i]);
                    }

                    Console.WriteLine();
                    Console.WriteLine("SCHUHE:");

                    for (int i = 0; i < schuhe.Count; i++)
                    {
                        Console.WriteLine((i + 1) + ". " + schuhe[i]);
                    }

                    if (oberteile.Count == 0 && hosen.Count == 0 && schuhe.Count == 0)
                    {
                        Console.WriteLine();
                        Console.WriteLine("Dein Kleiderschrank ist noch leer.");
                    }
                }

                // AUSWAHL 3: KLEIDUNGSSTÜCK SUCHEN

                else if (auswahl == "3")
                {
                    Console.Clear();
                    Console.WriteLine("KLEIDUNGSSTÜCK SUCHEN");
                    Console.WriteLine();

                    Console.Write("Was suchst du? ");
                    string suche = Console.ReadLine().ToLower();

                    bool gefunden = false;

                    for (int i = 0; i < oberteile.Count; i++)
                    {
                        if (oberteile[i].ToLower().Contains(suche))
                        {
                            Console.WriteLine("Oberteil: " + oberteile[i]);
                            gefunden = true;
                        }
                    }

                    for (int i = 0; i < hosen.Count; i++)
                    {
                        if (hosen[i].ToLower().Contains(suche))
                        {
                            Console.WriteLine("Hose: " + hosen[i]);
                            gefunden = true;
                        }
                    }

                    for (int i = 0; i < schuhe.Count; i++)
                    {
                        if (schuhe[i].ToLower().Contains(suche))
                        {
                            Console.WriteLine("Schuhe: " + schuhe[i]);
                            gefunden = true;
                        }
                    }

                    if (gefunden == false)
                    {
                        Console.WriteLine("Keine Kleidungsstücke gefunden.");
                    }
                }

                // AUSWAHL 4: EIGENES OUTFIT ZUSAMMENSTELLEN

                else if (auswahl == "4")
                {
                    Console.Clear();
                    Console.WriteLine("EIGENES OUTFIT ZUSAMMENSTELLEN");
                    Console.WriteLine();

                    if (oberteile.Count > 0 && hosen.Count > 0 && schuhe.Count > 0)
                    {
                        Console.WriteLine("OBERTEILE:");

                        for (int i = 0; i < oberteile.Count; i++)
                        {
                            Console.WriteLine((i + 1) + ". " + oberteile[i]);
                        }

                        Console.Write("Wähle ein Oberteil: ");
                        int oberteil;

                        if (int.TryParse(Console.ReadLine(), out oberteil))
                        {
                            oberteil = oberteil - 1;

                            Console.WriteLine();
                            Console.WriteLine("HOSEN:");

                            for (int i = 0; i < hosen.Count; i++)
                            {
                                Console.WriteLine((i + 1) + ". " + hosen[i]);
                            }

                            Console.Write("Wähle eine Hose: ");
                            int hose;

                            if (int.TryParse(Console.ReadLine(), out hose))
                            {
                                hose = hose - 1;

                                Console.WriteLine();
                                Console.WriteLine("SCHUHE:");

                                for (int i = 0; i < schuhe.Count; i++)
                                {
                                    Console.WriteLine((i + 1) + ". " + schuhe[i]);
                                }

                                Console.Write("Wähle Schuhe: ");
                                int schuh;

                                if (int.TryParse(Console.ReadLine(), out schuh))
                                {
                                    schuh = schuh - 1;

                                    if (oberteil >= 0 && oberteil < oberteile.Count &&
                                        hose >= 0 && hose < hosen.Count &&
                                        schuh >= 0 && schuh < schuhe.Count)
                                    {
                                        Console.WriteLine();
                                        Console.WriteLine("DEIN OUTFIT:");
                                        Console.WriteLine("Oberteil: " + oberteile[oberteil]);
                                        Console.WriteLine("Hose: " + hosen[hose]);
                                        Console.WriteLine("Schuhe: " + schuhe[schuh]);

                                        letztesOutfit = oberteile[oberteil] + ", " +
                                                        hosen[hose] + ", " + schuhe[schuh];

                                        outfitVerlauf.Add(letztesOutfit);
                                    }
                                    else
                                    {
                                        Console.WriteLine("Ungültige Auswahl!");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Ungültige Schuhnummer!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Ungültige Hosennummer!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Ungültige Oberteilnummer!");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Du brauchst mindestens ein Oberteil, eine Hose und Schuhe!");
                    }
                }

                // AUSWAHL 5: ZUFÄLLIGES OUTFIT

                else if (auswahl == "5")
                {
                    Console.Clear();
                    Console.WriteLine("ZUFÄLLIGES OUTFIT ERSTELLEN");
                    Console.WriteLine();

                    if (oberteile.Count > 0 && hosen.Count > 0 && schuhe.Count > 0)
                    {
                        int oberteil = zufall.Next(oberteile.Count);
                        int hose = zufall.Next(hosen.Count);
                        int schuh = zufall.Next(schuhe.Count);

                        Console.WriteLine("DEIN ZUFÄLLIGES OUTFIT:");
                        Console.WriteLine("Oberteil: " + oberteile[oberteil]);
                        Console.WriteLine("Hose: " + hosen[hose]);
                        Console.WriteLine("Schuhe: " + schuhe[schuh]);

                        letztesOutfit = oberteile[oberteil] + ", " +
                                        hosen[hose] + ", " + schuhe[schuh];

                        outfitVerlauf.Add(letztesOutfit);
                    }
                    else
                    {
                        Console.WriteLine("Du brauchst mindestens ein Kleidungsstück pro Kategorie!");
                    }
                }

                // AUSWAHL 6: OUTFIT NACH WETTER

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

                    string oberteil = "";
                    string hose = "";
                    string schuh = "";

                    if (wetter == "1")
                    {
                        oberteil = "T-Shirt";
                        hose = "Shorts";
                        schuh = "Sneakers";
                    }
                    else if (wetter == "2")
                    {
                        oberteil = "Regenjacke";
                        hose = "Lange Hose";
                        schuh = "Wasserdichte Schuhe";
                    }
                    else if (wetter == "3")
                    {
                        oberteil = "Pullover";
                        hose = "Jeans";
                        schuh = "Winterstiefel";
                    }
                    else
                    {
                        Console.WriteLine("Ungültige Wetterauswahl.");
                    }

                    if (oberteil != "")
                    {
                        Console.WriteLine();
                        Console.WriteLine("DEIN WETTER-OUTFIT:");
                        Console.WriteLine("Oberteil: " + oberteil);
                        Console.WriteLine("Hose: " + hose);
                        Console.WriteLine("Schuhe: " + schuh);

                        letztesOutfit = oberteil + ", " + hose + ", " + schuh;
                        outfitVerlauf.Add(letztesOutfit);
                    }
                }

                // AUSWAHL 7: OUTFIT NACH ANLASS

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

                    string oberteil = "";
                    string hose = "";
                    string schuh = "";

                    if (anlass == "1")
                    {
                        oberteil = "Hoodie";
                        hose = "Jeans";
                        schuh = "Sneakers";
                    }
                    else if (anlass == "2")
                    {
                        oberteil = "Sport T-Shirt";
                        hose = "Sporthose";
                        schuh = "Sportschuhe";
                    }
                    else if (anlass == "3")
                    {
                        oberteil = "Hemd";
                        hose = "Stoffhose";
                        schuh = "Elegante Schuhe";
                    }
                    else
                    {
                        Console.WriteLine("Ungültiger Anlass!");
                    }

                    if (oberteil != "")
                    {
                        Console.WriteLine();
                        Console.WriteLine("DEIN ANLASS-OUTFIT:");
                        Console.WriteLine("Oberteil: " + oberteil);
                        Console.WriteLine("Hose: " + hose);
                        Console.WriteLine("Schuhe: " + schuh);

                        letztesOutfit = oberteil + ", " + hose + ", " + schuh;
                        outfitVerlauf.Add(letztesOutfit);
                    }
                }

                // AUSWAHL 8: OUTFIT NACH FARBE UND STYLE

                else if (auswahl == "8")
                {
                    Console.Clear();
                    Console.WriteLine("OUTFIT NACH FARBE UND STYLE");
                    Console.WriteLine();

                    Console.Write("Welche Farbe möchtest du? ");
                    string farbe = Console.ReadLine().ToLower();

                    Console.WriteLine();
                    Console.WriteLine("Wähle deinen Style:");
                    Console.WriteLine("1. Sportlich");
                    Console.WriteLine("2. Elegant");
                    Console.WriteLine("3. Casual");

                    Console.Write("Deine Auswahl: ");
                    string auswahlStyle = Console.ReadLine();

                    string style = "";

                    if (auswahlStyle == "1")
                    {
                        style = "sportlich";
                    }
                    else if (auswahlStyle == "2")
                    {
                        style = "elegant";
                    }
                    else if (auswahlStyle == "3")
                    {
                        style = "casual";
                    }
                    else
                    {
                        Console.WriteLine("Ungültiger Style!");
                    }

                    if (style != "" && farbe.Trim() != "")
                    {
                        string oberteil = "";
                        string hose = "";
                        string schuh = "";

                        for (int i = 0; i < oberteile.Count; i++)
                        {
                            if (oberteile[i].ToLower().Contains(farbe) &&
                                oberteile[i].ToLower().Contains(style))
                            {
                                oberteil = oberteile[i];
                                break;
                            }
                        }

                        for (int i = 0; i < hosen.Count; i++)
                        {
                            if (hosen[i].ToLower().Contains(farbe) &&
                                hosen[i].ToLower().Contains(style))
                            {
                                hose = hosen[i];
                                break;
                            }
                        }

                        for (int i = 0; i < schuhe.Count; i++)
                        {
                            if (schuhe[i].ToLower().Contains(farbe) &&
                                schuhe[i].ToLower().Contains(style))
                            {
                                schuh = schuhe[i];
                                break;
                            }
                        }

                        if (oberteil != "" && hose != "" && schuh != "")
                        {
                            Console.WriteLine();
                            Console.WriteLine("DEIN OUTFIT:");
                            Console.WriteLine("Oberteil: " + oberteil);
                            Console.WriteLine("Hose: " + hose);
                            Console.WriteLine("Schuhe: " + schuh);

                            letztesOutfit = oberteil + ", " + hose + ", " + schuh;

                            outfitVerlauf.Add(letztesOutfit);
                        }
                        else
                        {
                            Console.WriteLine("Kein vollständiges Outfit gefunden.");
                        }
                    }
                }

                // AUSWAHL 9: OUTFIT ALS FAVORIT SPEICHERN

                else if (auswahl == "9")
                {
                    Console.Clear();
                    Console.WriteLine("OUTFIT ALS FAVORIT SPEICHERN");
                    Console.WriteLine();

                    if (letztesOutfit != "")
                    {
                        Console.WriteLine("Dein letztes Outfit:");
                        Console.WriteLine(letztesOutfit);
                        Console.WriteLine();

                        Console.Write("Möchtest du es speichern? (ja/nein): ");
                        string antwort = Console.ReadLine().ToLower();

                        if (antwort == "ja")
                        {
                            if (favoriten.Contains(letztesOutfit) == false)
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

                // AUSWAHL 10: FAVORITEN ANZEIGEN

                else if (auswahl == "10")
                {
                    Console.Clear();
                    Console.WriteLine("MEINE FAVORITEN");
                    Console.WriteLine();

                    if (favoriten.Count > 0)
                    {
                        for (int i = 0; i < favoriten.Count; i++)
                        {
                            Console.WriteLine((i + 1) + ". " + favoriten[i]);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Du hast noch keine Favoriten gespeichert.");
                    }
                }

                // AUSWAHL 11: OUTFIT-VERLAUF

                else if (auswahl == "11")
                {
                    Console.Clear();
                    Console.WriteLine("OUTFIT-VERLAUF");
                    Console.WriteLine();

                    if (outfitVerlauf.Count > 0)
                    {
                        for (int i = 0; i < outfitVerlauf.Count; i++)
                        {
                            Console.WriteLine((i + 1) + ". " + outfitVerlauf[i]);
                        }
                    }
                    else
                    {
                        Console.WriteLine("Du hast noch keine Outfits erstellt.");
                    }
                }

                // AUSWAHL 12: LETZTES OUTFIT

                else if (auswahl == "12")
                {
                    Console.Clear();
                    Console.WriteLine("LETZTES OUTFIT");
                    Console.WriteLine();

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

                // AUSWAHL 13: OUTFIT-STATISTIK

                else if (auswahl == "13")
                {
                    Console.Clear();
                    Console.WriteLine("OUTFIT-STATISTIK");
                    Console.WriteLine();

                    Console.WriteLine("Anzahl Oberteile: " + oberteile.Count);
                    Console.WriteLine("Anzahl Hosen: " + hosen.Count);
                    Console.WriteLine("Anzahl Schuhe: " + schuhe.Count);

                    int gesamt = oberteile.Count + hosen.Count + schuhe.Count;

                    Console.WriteLine();
                    Console.WriteLine("Kleidungsstücke insgesamt: " + gesamt);
                    Console.WriteLine("Erstellte Outfits: " + outfitVerlauf.Count);
                    Console.WriteLine("Gespeicherte Favoriten: " + favoriten.Count);
                }

                // AUSWAHL 14: HILFE UND INFORMATIONEN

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

                    Console.WriteLine();
                    Console.WriteLine("TIPP:");
                    Console.WriteLine("Füge zuerst Oberteile, Hosen und Schuhe hinzu.");
                    Console.WriteLine("Speichere deine Daten mit Auswahl 15.");
                    Console.WriteLine("Danach bleiben deine Daten auch nach einem Neustart erhalten.");
                }

                // AUSWAHL 15: ALLE DATEN DAUERHAFT SPEICHERN

                else if (auswahl == "15")
                {
                    Console.Clear();
                    Console.WriteLine("DATEN SPEICHERN");
                    Console.WriteLine();

                    File.WriteAllLines("oberteile.txt", oberteile);
                    File.WriteAllLines("hosen.txt", hosen);
                    File.WriteAllLines("schuhe.txt", schuhe);

                    File.WriteAllLines("outfits.txt", outfitVerlauf);
                    File.WriteAllLines("favoriten.txt", favoriten);

                    Console.WriteLine("Alle Daten wurden gespeichert!");
                }

                // AUSWAHL 16: PROGRAMM BEENDEN

                else if (auswahl == "16")
                {
                    Console.Clear();

                    Console.WriteLine("======================================");
                    Console.WriteLine("       ULTIMATE OUTFIT PLANNER");
                    Console.WriteLine("======================================");
                    Console.WriteLine();

                    Console.WriteLine("Danke, dass du den Outfit Planner benutzt hast!");
                    Console.WriteLine("Bis zum nächsten Mal!");
                    Console.WriteLine();

                    Console.WriteLine("Drücke eine Taste, um das Programm zu beenden.");
                    Console.ReadKey();
                }

                // AUSWAHL 17: KLEIDUNGSSTÜCK BEARBEITEN ODER LÖSCHEN

                else if (auswahl == "17")
                {
                    Console.Clear();
                    Console.WriteLine("KLEIDUNGSSTÜCK BEARBEITEN ODER LÖSCHEN");
                    Console.WriteLine();

                    Console.WriteLine("1. Oberteile");
                    Console.WriteLine("2. Hosen");
                    Console.WriteLine("3. Schuhe");

                    Console.Write("Welche Kategorie möchtest du wählen? ");
                    string kategorie = Console.ReadLine();

                    List<string> ausgewaehlteListe = null;
                    string dateiname = "";

                    if (kategorie == "1")
                    {
                        ausgewaehlteListe = oberteile;
                        dateiname = "oberteile.txt";
                    }
                    else if (kategorie == "2")
                    {
                        ausgewaehlteListe = hosen;
                        dateiname = "hosen.txt";
                    }
                    else if (kategorie == "3")
                    {
                        ausgewaehlteListe = schuhe;
                        dateiname = "schuhe.txt";
                    }
                    else
                    {
                        Console.WriteLine("Ungültige Kategorie!");
                    }

                    if (ausgewaehlteListe != null)
                    {
                        if (ausgewaehlteListe.Count > 0)
                        {
                            Console.WriteLine();
                            Console.WriteLine("GESPEICHERTE KLEIDUNGSSTÜCKE:");

                            for (int i = 0; i < ausgewaehlteListe.Count; i++)
                            {
                                Console.WriteLine((i + 1) + ". " + ausgewaehlteListe[i]);
                            }

                            Console.WriteLine();
                            Console.Write("Nummer des Kleidungsstücks: ");

                            int nummer;

                            if (int.TryParse(Console.ReadLine(), out nummer) &&
                                nummer >= 1 &&
                                nummer <= ausgewaehlteListe.Count)
                            {
                                int index = nummer - 1;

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
                                        ausgewaehlteListe[index] = neuerName;

                                        File.WriteAllLines(dateiname, ausgewaehlteListe);

                                        Console.WriteLine("Kleidungsstück wurde geändert!");
                                        Console.WriteLine("Die Änderung wurde gespeichert.");
                                    }
                                    else
                                    {
                                        Console.WriteLine("Der Name darf nicht leer sein.");
                                    }
                                }

                                else if (aktion == "2")
                                {
                                    Console.Write("Wirklich löschen? (ja/nein): ");
                                    string antwort = Console.ReadLine().ToLower();

                                    if (antwort == "ja")
                                    {
                                        ausgewaehlteListe.RemoveAt(index);

                                        File.WriteAllLines(dateiname, ausgewaehlteListe);

                                        Console.WriteLine("Kleidungsstück wurde gelöscht!");
                                        Console.WriteLine("Die Änderung wurde gespeichert.");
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
                            else
                            {
                                Console.WriteLine("Ungültige Nummer!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Diese Kategorie ist noch leer.");
                        }
                    }
                }

                // UNGÜLTIGE MENÜAUSWAHL

                else
                {
                    Console.WriteLine("Ungültige Auswahl. Bitte wähle 1 bis 17.");
                }

                if (auswahl != "16")
                {
                    Console.WriteLine();
                    Console.WriteLine("Drücke eine Taste, um zum Menü zurückzukehren.");
                    Console.ReadKey();
                }
            }
        }
    }
}

