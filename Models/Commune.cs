using Microsoft.Data.SqlClient;
namespace Avaratra.FrontOffice.Models{

    public class Commune{
        public int idCommune{get; set;}
        public string intitule{get; set;}
        public Commune(){}
        public Commune(int idCommune, string intitule){
            this.idCommune=idCommune;
            this.intitule=intitule;
        }
        public static Commune getById(int idCommune)
        {
            Commune commune = null;
            string query = "SELECT id_commune, intitule FROM Commune WHERE id_commune = @id";

            using (SqlConnection con = new Connect().connectDB())
            using (Microsoft.Data.SqlClient.SqlCommand cmd = new Microsoft.Data.SqlClient.SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@id", idCommune);

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        commune = new Commune(Convert.ToInt32(reader["id_commune"]),reader["intitule"].ToString());
                    }
                }
            }
            return commune;
        }

        public List<Commune> getAll(SqlConnection con){
            bool estValid = false;
            Commune commune=null;
            List<Commune> communes = new List<Commune>();
            try{
                if(con==null){
                    estValid=true;
                    Connect c=new Connect();
                    con=c.connectDB();
                }
                string query="SELECT * FROM commune where etat=5";
                SqlCommand cmd=new SqlCommand(query,con);
                SqlDataReader reader=cmd.ExecuteReader();
                Console.WriteLine(query);
                while(reader.Read()){
                    int idCommune=Convert.ToInt32(reader["id_commune"]);
                    string  intitule=reader["intitule"].ToString();
                    commune =new Commune(idCommune, intitule);
                    communes.Add(commune);
                }
            }catch (Exception e){
                throw e; 
            }finally{
                if(estValid) con.Close();
            }
            return communes;
        }   
    }
}
