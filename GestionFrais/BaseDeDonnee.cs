using System;
using System.Data.SQLite;
using System.IO;

namespace PaiementFrais.MesFichiers
{
    internal class Basededonnee
    {
        private static readonly string dbFilePath = "Perception_Frais.db";

        // Vérifie si la base existe, sinon la crée (SQLite la crée automatiquement en ouvrant une connexion)
        public static void CreerBaseSiNonExiste()
        {
            if (!File.Exists(dbFilePath))
            {
                SQLiteConnection.CreateFile(dbFilePath);
                Console.WriteLine("Fichier de base de données 'Perception_Frais.db' créé.");
            }
            else
            {
                Console.WriteLine("La base de données existe déjà.");
            }
        }

        // Méthode pour initialiser la base de données avec toutes les tables et relations
        public static void InitializeDatabase()
        {
            CreerBaseSiNonExiste();

            string connectionString = $"Data Source={dbFilePath}";

            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                string createTablesSql = @"
                    -- Table Option (j'ai corrigé IdRecu en IdOption)
                    CREATE TABLE IF NOT EXISTS Option (
                        IdOption INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nom TEXT NOT NULL UNIQUE,                   
                        Abreviation TEXT NOT NULL,                   
                        DateEnregistrement TEXT
                    );

                    -- Table Classe (j'ai corrigé IdRecu en IdClasse)
                    CREATE TABLE IF NOT EXISTS Classe (
                        IdClasse INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nom TEXT NOT NULL UNIQUE,                   
                        Abreviation TEXT NOT NULL,                   
                        DateEnregistrement TEXT
                    );

                    -- Table Eleve avec relations vers Classe et Option
                    CREATE TABLE IF NOT EXISTS Eleve (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nom TEXT NOT NULL UNIQUE,
                        CodeEleve TEXT NOT NULL UNIQUE,
                        ClasseId INTEGER NOT NULL,
                        OptionId INTEGER NOT NULL,
                        FOREIGN KEY (ClasseId) REFERENCES Classe(IdClasse),
                        FOREIGN KEY (OptionId) REFERENCES Option(IdOption)
                    );

                    -- Table Recu
                    CREATE TABLE IF NOT EXISTS Recu (
                        IdRecu INTEGER PRIMARY KEY AUTOINCREMENT,
                        NumRecu TEXT NOT NULL UNIQUE,
                        DateRecu TEXT NOT NULL,
                        Montif TEXT NOT NULL,
                        Montant REAL NOT NULL,
                        Observation TEXT
                    );

                    -- Table utilisateur
                    CREATE TABLE IF NOT EXISTS utilisateur (
                        Iduser INTEGER PRIMARY KEY AUTOINCREMENT,
                        Nom TEXT NOT NULL,
                        PostNom TEXT NOT NULL,
                        Prenom TEXT NOT NULL,
                        Email TEXT NOT NULL,
                        Contact TEXT NOT NULL,
                        Password TEXT NOT NULL,
                        Adresse TEXT NOT NULL,
                        Role TEXT NOT NULL
                    );

                    -- Table Parametre
                    CREATE TABLE IF NOT EXISTS Parametre (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        NomEntreprise TEXT NOT NULL,
                        Adresse TEXT NOT NULL,
                        TypeSociete TEXT NULL,
                        AdresseEmail TEXT NULL,
                        NumTel TEXT NULL,
                        SiteWeb TEXT NULL,
                        NumFax TEXT NULL,
                        Logo BLOB NULL,
                        Slogan TEXT NULL,
                        RegistreCommerce TEXT NULL,
                        NumFiscal TEXT NULL,
                        Ville TEXT NULL,
                        Pays TEXT NULL
                    );
                      CREATE TABLE IF NOT EXISTS Somme (
                        IdPerception INTEGER PRIMARY KEY AUTOINCREMENT,
                   
                        Montant REAL NOT NULL,
                        Tranche TEXT NOT NULL
                        
                    );

                    -- Table Perception avec relations vers Eleve et Recu
                    CREATE TABLE IF NOT EXISTS Perception (
                            Id INTEGER PRIMARY KEY AUTOINCREMENT,
                            EleveId INTEGER NOT NULL,
                            RecuId INTEGER,  -- NULLable
                            Montant REAL NOT NULL,
                            DateEnregistrement TEXT DEFAULT CURRENT_TIMESTAMP,
                            CodeRecu TEXT NOT NULL UNIQUE,
                            Observation TEXT,
                            FOREIGN KEY (EleveId) REFERENCES Eleve(Id),
                            FOREIGN KEY (RecuId) REFERENCES Recu(IdRecu)
                    );

                ";

                using (var command = new SQLiteCommand(createTablesSql, connection))
                {
                    command.ExecuteNonQuery();
                }

                Console.WriteLine("Tables créées avec succès avec leurs relations.");
            }
        }

        public static void InsererParametreDefaut()
        {
            string connectionString = $"Data Source={dbFilePath}";
            using (var connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                // Vérifier si un paramètre existe déjà
                string checkSql = "SELECT COUNT(*) FROM Parametre";
                using (var checkCmd = new SQLiteCommand(checkSql, connection))
                {
                    long count = (long)checkCmd.ExecuteScalar();
                    if (count > 0)
                    {
                        Console.WriteLine("Un paramètre existe déjà. Aucune insertion effectuée.");
                        return;
                    }
                }

                string insertSql = @"INSERT INTO Parametre 
            (NomEntreprise, Adresse, TypeSociete, AdresseEmail, NumTel, SiteWeb, NumFax, Logo, Slogan, RegistreCommerce, NumFiscal, Ville, Pays)
            VALUES 
            (@NomEntreprise, @Adresse, @TypeSociete, @AdresseEmail, @NumTel, @SiteWeb, @NumFax, @Logo, @Slogan, @RegistreCommerce, @NumFiscal, @Ville, @Pays)";

                using (var command = new SQLiteCommand(insertSql, connection))
                {
                    command.Parameters.AddWithValue("@NomEntreprise", "C.S SAVOIR FAIRE");
                    command.Parameters.AddWithValue("@Adresse", "123 Avenue de la République");
                    command.Parameters.AddWithValue("@TypeSociete", "SARL");
                    command.Parameters.AddWithValue("@AdresseEmail", "contact@agence-emile.com");
                    command.Parameters.AddWithValue("@NumTel", "+243000000000");
                    command.Parameters.AddWithValue("@SiteWeb", "www.agence-emile.com");
                    command.Parameters.AddWithValue("@NumFax", "243-000000");
                    command.Parameters.AddWithValue("@Logo", DBNull.Value);
                    command.Parameters.AddWithValue("@Slogan", "L'excellence à votre service");
                    command.Parameters.AddWithValue("@RegistreCommerce", "RCCM/12345");
                    command.Parameters.AddWithValue("@NumFiscal", "000/AGM/2025");
                    command.Parameters.AddWithValue("@Ville", "Lubumbashi");
                    command.Parameters.AddWithValue("@Pays", "RDC");

                    command.ExecuteNonQuery();
                    Console.WriteLine("Paramètre inséré avec succès.");
                }

                // Insérer les tranches dans la table Somme
                string insertSommeSql = @"INSERT INTO Somme (Montant, Tranche) 
                                VALUES (@Montant, @Tranche)";

                // 1ère Tranche
                using (var command = new SQLiteCommand(insertSommeSql, connection))
                {
                    command.Parameters.AddWithValue("@Montant", 0.0); // Montant pour la 1ère tranche
                    command.Parameters.AddWithValue("@Tranche", "1ère Tranche");
                    command.ExecuteNonQuery();
                    Console.WriteLine("1ère Tranche insérée avec succès.");
                }

                // 2ème Tranche
                using (var command = new SQLiteCommand(insertSommeSql, connection))
                {
                    command.Parameters.AddWithValue("@Montant", 100.0); // Montant pour la 2ème tranche
                    command.Parameters.AddWithValue("@Tranche", "2ème Tranche");
                    command.ExecuteNonQuery();
                    Console.WriteLine("2ème Tranche insérée avec succès.");
                }
            }
        }
    }
}