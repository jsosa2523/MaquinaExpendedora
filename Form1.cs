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
    public partial class Form1 : Form
    {
        string conexion = "Server=DESKTOP-481817Q\\SQLEXPRESS;Database=Maquina Expendedora;Trusted_Connection=True;";

        string codigoSeleccionado = "";
        decimal dineroIngresado = 0;
        decimal precioProducto = 0;

        public Form1()
        {
            InitializeComponent();
        }

        void SeleccionarProducto(string codigo)
        {
            codigoSeleccionado = codigo;
            CargarProducto(codigo);
        }

        void CargarProducto(string codigo)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                string query = "SELECT * FROM Productos WHERE Codigo = @codigo";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@codigo", codigo);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    lblNombre.Text = reader["NombreProducto"].ToString();

                    precioProducto = Convert.ToDecimal(reader["Precio"]);
                    lblPrecio.Text = "Precio: $" + precioProducto;

                    lblStock.Text = "Stock: " + reader["Cantidad"].ToString();

                    progressBar1.Maximum = (int)precioProducto;
                }
            }
        }

        void AgregarDinero(decimal monto)
        {
            dineroIngresado += monto;

            lblDinero.Text = "Dinero: $" + dineroIngresado;

            if (dineroIngresado <= progressBar1.Maximum)
                progressBar1.Value = (int)dineroIngresado;
        }

        void ComprarProducto()
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                string query = "UPDATE Productos SET Cantidad = Cantidad - 1 WHERE Codigo = @codigo AND Cantidad > 0";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@codigo", codigoSeleccionado);

                int filas = cmd.ExecuteNonQuery();

                if (filas > 0)
                {
                    decimal cambio = dineroIngresado - precioProducto;

                    MessageBox.Show("Compra exitosa\nCambio: $" + cambio);

                    Reiniciar();
                }
                else
                {
                    MessageBox.Show("Producto agotado");
                }
            }
        }

        void Reiniciar()
        {
            dineroIngresado = 0;
            codigoSeleccionado = "";

            lblNombre.Text = "";
            lblPrecio.Text = "";
            lblStock.Text = "";
            lblDinero.Text = "Dinero: $0";

            progressBar1.Value = 0;
        }


        private void label13_Click(object sender, EventArgs e)
        {

        }

        private void label23_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox11_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox10_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox9_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox8_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox12_Click(object sender, EventArgs e)
        {

        }

        private void btn3_Click(object sender, EventArgs e)
        {
            SeleccionarProducto("3");
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            dineroIngresado = 0;
            progressBar1.Value = 0;

            lblDinero.Text = "Dinero: $0";
        }


        private void btn1_Click(object sender, EventArgs e)
        {
            SeleccionarProducto("1");
        }

        private void btn2_Click_1(object sender, EventArgs e)
        {
            SeleccionarProducto("2");
        }

        private void btn4_Click(object sender, EventArgs e)
        {
            SeleccionarProducto("4");
        }

        private void btn5_Click_1(object sender, EventArgs e)
        {
            SeleccionarProducto("5");
        }

        private void btn6_Click_1(object sender, EventArgs e)
        {
            SeleccionarProducto("6");
        }

        private void btn9_Click_1(object sender, EventArgs e)
        {
            SeleccionarProducto("9");
        }

        private void btn8_Click_1(object sender, EventArgs e)
        {
            SeleccionarProducto("8");
        }

        private void btn7_Click(object sender, EventArgs e)
        {
            SeleccionarProducto("7");
        }

        private void btn0_Click(object sender, EventArgs e)
        {
            SeleccionarProducto("0");
        }

        private void btnComprar_Click(object sender, EventArgs e)
        {
            if (codigoSeleccionado == "")
            {
                MessageBox.Show("Selecciona un producto");
                return;
            }

            if (dineroIngresado < precioProducto)
            {
                MessageBox.Show("Dinero insuficiente");
                return;
            }

            ComprarProducto();
        }


        private void button1_Click(object sender, EventArgs e)
        {
            FormInventario f = new FormInventario();
            f.Show();
        }

        private void lblStock_Click(object sender, EventArgs e)
        {

        }

        private void lblDinero_Click(object sender, EventArgs e)
        {

        }

        private void label28_Click(object sender, EventArgs e)
        {

        }

        private void lblNombre_Click(object sender, EventArgs e)
        {

        }
    }
}
