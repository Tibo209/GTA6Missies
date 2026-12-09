using MySql.Data;
using MySql.Data.MySqlClient;
using Mysqlx.Datatypes;
using System.Data;

namespace GTA6Missies
{
    public partial class Form1 : Form
    {
        MySqlConnection connection = new MySqlConnection();

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            connection.ConnectionString = "server=localhost;user id=root;database=gta6;";
            MySqlCommand com = new MySqlCommand();
            com.CommandText = "SELECT Gamertag,idSpeler FROM gta6.speler ORDER BY Gamertag ASC;";
            MySqlDataAdapter da = new MySqlDataAdapter(com);
            DataTable dt = new DataTable();
            
            connection.Open();
            
            da.Fill(dt);
            
            cboSpelers.ValueMember = "idSpeler";
            cboSpelers.DisplayMember = "Gamertag";
            cboSpelers.DataSource = dt.DefaultView;
        }

        private void Opvullengridview()
        {
            MySqlCommand com = new MySqlCommand();
            com.CommandText = $"SELECT idMissie,Missienaam,Speeltijd,Beloning,speler_idSpeler FROM gta6.missie WHERE speler_idSpeler = {cboSpelers.SelectedValue};";
            MySqlDataReader dr = com.ExecuteReader();
            while (dr.Read())
            {
                if (dr.HasRows)
                {
                    dgMissies.DataSource = dr;
                }
            }
            

        }
    }
}
