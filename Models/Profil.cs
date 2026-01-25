using Microsoft.Data.SqlClient;
namespace Avaratra.FrontOffice.Models{

    public class Profil{
        public int idProfil{get; set;}
        public string intitule{get; set;}
        public Profil(){}
        public Profil(int idProfil, string intitule){
            this.idProfil=idProfil;
            this.intitule=intitule;
        }

        public static Profil getById(int idProfil)
        {
            Profil profil = null;
            string query = "SELECT id_profil, intitule FROM Profil WHERE id_profil = @id";

            using (SqlConnection con = new Connect().connectDB())
            using (Microsoft.Data.SqlClient.SqlCommand cmd = new Microsoft.Data.SqlClient.SqlCommand(query, con))
            {
                // Console.WriteLine("Assembly loaded: " + typeof(SqlCommand).Assembly.FullName);
                // Console.WriteLine("cmd object: " + (cmd == null ? "null" : "ok")); 
                // Console.WriteLine("cmd.Parameters: " + (cmd.Parameters == null ? "null" : "ok"));
                cmd.Parameters.AddWithValue("@id", idProfil);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        profil = new Profil(
                            Convert.ToInt32(reader["id_profil"]),
                            reader["intitule"].ToString()
                        );
                    }
                }
            }
            return profil;
        }

    }

   
}
