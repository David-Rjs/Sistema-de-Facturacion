using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Sistema_de_Facturacion
{
    public partial class Clientes : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["FacturacionConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarClientes();
            }
        }

        private void CargarClientes()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "SELECT id, nombre, direccion, telefono FROM Cliente";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridView1.DataSource = dt;
                GridView1.DataBind();
            }
        }

        protected void btnAgregar_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "INSERT INTO Cliente (nombre, telefono, direccion) " +
                             "VALUES (@nombre, @telefono, @direccion)";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);
                cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LimpiarCampos();
            CargarClientes();
        }

        protected void btnModificar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
                return;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "UPDATE Cliente SET nombre=@nombre, telefono=@telefono, direccion=@direccion WHERE id=@id";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", txtCodigo.Text);
                cmd.Parameters.AddWithValue("@nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@telefono", txtTelefono.Text);
                cmd.Parameters.AddWithValue("@direccion", txtDireccion.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LimpiarCampos();
            CargarClientes();
        }

        protected void BtnBorrar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
                return;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "DELETE FROM DetalleFactura WHERE id IN (SELECT id FROM Factura WHERE idcliente=@id);" +
                             "DELETE FROM Factura WHERE idcliente=@id;" +
                             "DELETE FROM Cliente WHERE id=@id;";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", txtCodigo.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            LimpiarCampos();
            CargarClientes();
        }

        protected void btnSalir_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }

        private void LimpiarCampos()
        {
            txtCodigo.Text = "";
            txtNombre.Text = "";
            txtTelefono.Text = "";
            txtDireccion.Text = "";
        }
    }
}
