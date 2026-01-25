namespace Avaratra.FrontOffice.Models;
using Microsoft.Data.SqlClient;

public class Utilisateur{
    private int _idUtilisateur;
    private string? _nom;
    private string? _prenoms;
    private string? _email;
    private string? _motDePasse;
    private string? _tokenConfirmation;
    private int _etat;
    private DateTime _dateNaissance;
    private Profil? _profil;
    private Commune? _commune;



    public int idUtilisateur{
        get{ return _idUtilisateur; } 
        set{ 
            if(value<0){
                throw new Exception("idUtilisateur invalide");
            }
            _idUtilisateur=value;
        } 
    }   
    public string? nom {
        get{ return _nom ;} 
        set{
            if(value.Trim().Length==0 || value==null){
                throw new Exception("Veuillez remplir le champ pour votre nom.");
            }
            _nom=value.Trim();
        } 
    }
    public string? prenoms{
        get{ return _prenoms ;} 
        set{
            if(value.Trim().Length==0 || value==null){
                throw new Exception("Veuillez remplir le champ pour vos prénoms.");
            }
            _prenoms=value.Trim();
        } 
    }
    public string? email{
        get{ return _email ;} 
        set{
            if(value.Trim().Length==0 || value==null){
                throw new Exception("Veuillez remplir le champ pour votre email.");
            }
            _email=value.Trim();
        } 
    }
    public string? motDePasse
    {
        get { return _motDePasse; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new Exception("Le mot de passe ne doit pas être vide.");

            var regex = new System.Text.RegularExpressions.Regex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$");
            if (!regex.IsMatch(value))
                throw new Exception("Le mot de passe doit contenir au moins 8 caractères, une majuscule, une minuscule, un chiffre et un caractère spécial.");

           _motDePasse = value.Trim();
        }
    }
    public string? tokenConfirmation
    {
         get{ return _tokenConfirmation ;} 
        set{
            if(value.Trim().Length==0 || value==null){
                throw new Exception("Token invalide");
            }
            _tokenConfirmation=value.Trim();
        }
    }


    public int etat{
        get{ return _etat; } 
        set{ 
            _etat=value;
        } 
    }  
    public DateTime dateNaissance
    {
        get { return _dateNaissance; }
        set
        {
            if (value.Date > DateTime.Today.Date)
            {
                throw new Exception("Veuillez remplir le champ pour votre date de naissance.");
            }

            // Calcul de l'âge
            int age = DateTime.Today.Year - value.Year;
            if (value.Date > DateTime.Today.AddYears(-age)) 
            {
                age--; // corrige si l'anniversaire n'est pas encore passé cette année
            }

            if (age < 18)
            {
                throw new Exception("Vous devez avoir au moins 18 ans pour vous inscrire.");
            }

            _dateNaissance = value;
        }
    }

    public Profil? profil{
        get{ return _profil; } 
        set{
            if(value==null){
                throw new Exception("Vous devez donnez votre profil.");
            }
            _profil=value;
        }
    }
    public Commune? commune{
        get{ return _commune; } 
        set{
            if(value==null){
                throw new Exception("Vous devez donnez votre commune.");
            }
            _commune=value;
        }
    }

    public Utilisateur(int idUtilisateur, string nom, string prenoms, string email, string motDePasse, int etat,  DateTime date, Profil profil, Commune commune){
        this.idUtilisateur=idUtilisateur;
        this.nom=nom;
        this.prenoms=prenoms;
        this.email=email;
        this.dateNaissance=date;
        this.motDePasse=motDePasse;
        this.email=email;
        this.etat=etat;
        this.commune=commune;
        this.profil=profil;
    }

    public Utilisateur(string nom, string prenoms, string email, string motDePasse, int etat, DateTime date, Profil profil, Commune commune){
        this.nom=nom;
        this.prenoms=prenoms;
        this.email=email;
        this.dateNaissance=date;
        this.motDePasse=motDePasse;
        this.email=email;
        this.etat=etat;
        this.commune=commune;
        this.profil=profil;
    }

    public void insert(SqlConnection con)
    {
        bool estOuvert = true;
        if (con == null)
        {
            Connect connect = new Connect();
            con = connect.connectDB();
            estOuvert = false;
        }

        try
        {
            string query = @"INSERT INTO Utilisateur 
                            (nom, prenoms, date_naissance, email, mot_de_passe, id_commune, id_profil, etat, date_creation, token_confirmation)  VALUES (@nom, @prenoms, @dateNaissance, @email, @motDePasse, @commune, @profil, @etat, @dateCreation, @tokenConfirmation)";

            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@nom", this.nom);
                cmd.Parameters.AddWithValue("@prenoms", this.prenoms);
                cmd.Parameters.AddWithValue("@dateNaissance", this.dateNaissance);
                cmd.Parameters.AddWithValue("@email", this.email);
                cmd.Parameters.AddWithValue("@motDePasse", this.motDePasse);
                cmd.Parameters.AddWithValue("@commune", this.commune.idCommune);
                cmd.Parameters.AddWithValue("@profil", this.profil.idProfil);
                cmd.Parameters.AddWithValue("@etat", this.etat);
                cmd.Parameters.AddWithValue("@dateCreation", DateTime.Now);
                cmd.Parameters.AddWithValue("@tokenConfirmation", this.tokenConfirmation);
                cmd.ExecuteNonQuery();
            }
        }
        catch (Exception e)
        {
            throw new Exception("Erreur lors de l'insertion : " + e.Message);
        }
        finally
        {
            if (!estOuvert) con.Close();
        }
    }

    public static Utilisateur getByToken(string token)
    {
        Utilisateur utilisateur = null;
        string query = "SELECT * FROM Utilisateur WHERE token_confirmation = @token";

        using (SqlConnection con = new Connect().connectDB())
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@token", token);
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    utilisateur = new Utilisateur(
                        Convert.ToInt32(reader["id_utilisateur"]),
                        reader["nom"].ToString(),
                        reader["prenoms"].ToString(),
                        reader["email"].ToString(),
                        reader["mot_de_passe"].ToString(),
                        Convert.ToInt32(reader["etat"]),
                        Convert.ToDateTime(reader["date_naissance"]),
                        Profil.getById(Convert.ToInt32(reader["id_profil"])),
                        Commune.getById(Convert.ToInt32(reader["id_commune"]))
                    );

                    utilisateur.tokenConfirmation = Convert.IsDBNull(reader["token_confirmation"])
                        ? null
                        : reader["token_confirmation"].ToString();
                }
            }
        }

        return utilisateur;
    }


    public void updateToken(SqlConnection con, int etat)
    {
        bool estOuvert = true;
        if (con == null)
        {
            Connect connect = new Connect();
            con = connect.connectDB();
            estOuvert = false;
        }

        try
        {
            string query = @"UPDATE Utilisateur 
                            SET etat = @etat, token_confirmation=null
                            WHERE id_utilisateur = @idUtilisateur";
            Console.WriteLine("Assembly loaded: " + typeof(SqlCommand).Assembly.FullName);
            using (Microsoft.Data.SqlClient.SqlCommand cmd = new Microsoft.Data.SqlClient.SqlCommand(query, con))
            {
             Console.WriteLine(query);
                cmd.Parameters.AddWithValue("@etat", etat);
                Console.WriteLine("ID"+this.idUtilisateur);
                cmd.Parameters.AddWithValue("@idUtilisateur", this.idUtilisateur);
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected == 0)
                {
                    throw new Exception("Aucun utilisateur trouvé avec cet ID.");
                }
            }
        }
        catch (Exception e)
        {
            throw new Exception("Erreur lors de la mise à jour de l'état : " + e.Message);
        }
        finally
        {
            if (!estOuvert) con.Close();
        }
    }

    public static Utilisateur login(string email)
    {
        Utilisateur utilisateur = null;
        string query = "SELECT * FROM Utilisateur WHERE email = @email and id_profil=@profil";

        using (SqlConnection con = new Connect().connectDB())
        using (SqlCommand cmd = new SqlCommand(query, con))
        {
            cmd.Parameters.AddWithValue("@email", email );
            cmd.Parameters.AddWithValue("@profil", 6);
            using (SqlDataReader reader = cmd.ExecuteReader())
            {
                Console.WriteLine(query);
                if (reader.Read())
                {
                    utilisateur = new Utilisateur(
                        Convert.ToInt32(reader["id_utilisateur"]),
                        reader["nom"].ToString(),
                        reader["prenoms"].ToString(),
                        reader["email"].ToString(),
                        reader["mot_de_passe"].ToString(),
                        Convert.ToInt32(reader["etat"]),
                        Convert.ToDateTime(reader["date_naissance"]),
                        Profil.getById(Convert.ToInt32(reader["id_profil"])),
                        Commune.getById(Convert.ToInt32(reader["id_commune"]))
                    );
                }
            }
        }

        return utilisateur;
    }


}