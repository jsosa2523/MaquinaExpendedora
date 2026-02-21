using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MaquinaExpendedora
{


    public partial class FormInventario : Form
    {
        string conexion = "Server=DESKTOP-481817Q\\SQLEXPRESS;Database=Maquina Expendedora;Trusted_Connection=True;";

        public FormInventario()
        {
            InitializeComponent();
        }

        void CargarInventario()
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                string query = "SELECT * FROM Productos";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();

                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }



        private void FormInventario_Load(object sender, EventArgs e)
        {
            CargarInventario();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarInventario();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                string query = "INSERT INTO Productos (NombreProducto, Codigo, Precio, Cantidad) VALUES (@n, @c, @p, @cant)";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@n", "Nuevo Producto");
                cmd.Parameters.AddWithValue("@c", Guid.NewGuid().ToString());
                cmd.Parameters.AddWithValue("@p", 10);
                cmd.Parameters.AddWithValue("@cant", 5);

                cmd.ExecuteNonQuery();
            }

            CargarInventario();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                string codigo = dataGridView1.CurrentRow.Cells["Codigo"].Value.ToString();

                using (SqlConnection conn = new SqlConnection(conexion))
                {
                    conn.Open();

                    string query = "DELETE FROM Productos WHERE Codigo = @codigo";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@codigo", codigo);

                    cmd.ExecuteNonQuery();
                }

                CargarInventario();
            }
        }

    }
}
