using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prySilvaConexionBDv2
{
    public partial class frmConexionBD : Form
    {
        public frmConexionBD()
        {
            InitializeComponent();
        }

        private OleDbConnection conn;

        private void frmConexionBD_Load(object sender, EventArgs e)
        {
            ClaseConexionBD objConectarDB = new ClaseConexionBD();


            try
            {
                objConectarDB.ConectarBD();
                // retrieve the opened connection
                conn = objConectarDB.Conn;
                //lblMensaje.Text = "Base de Datos Conectada";
                //lblMensaje.BackColor = Color.Green;
                lblEstadoConexion.BackColor = Color.Green;

                // 2. Obtener el nombre de la primera tabla disponible
                string tableName = objConectarDB.GetFirstTableName();
                if (string.IsNullOrWhiteSpace(tableName))
                    throw new Exception("No se encontró ninguna tabla de usuario en la base de datos.");

                // 3. Usar SELECT para traer los datos de la tabla
                string safeTableName = tableName;
                // Si el nombre contiene espacios o caracteres especiales, envolver entre corchetes
                if (!safeTableName.StartsWith("["))
                    safeTableName = "[" + safeTableName + "]";

                OleDbCommand cmd = new OleDbCommand($"SELECT * FROM {safeTableName}", conn);

                // 4. Usar el DataAdapter para llenar el DataSet
                OleDbDataAdapter da = new OleDbDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);

                // 5. Vincular el resultado a la grilla (DataGridView)
                if (ds.Tables.Count > 0)
                {
                    dgvDatos.DataSource = ds.Tables[0];
                }
                else
                {
                    throw new Exception("La consulta no devolvió tablas.");
                }

            }
            catch (Exception)
            {
                lblEstadoConexion.Text = "No se conecto pedazo de culiadazo";
                lblEstadoConexion.BackColor = Color.Red;

                MessageBox.Show("Error al cargar datos: ");
            }
        }

        
    }
}
