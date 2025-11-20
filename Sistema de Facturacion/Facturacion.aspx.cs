using System;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Sistema_de_Facturacion
{
    public partial class Facturacion : System.Web.UI.Page
    {
        string cs = ConfigurationManager.ConnectionStrings["FacturacionConnection"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                CargarFacturas();
            }
        }

        private void CargarFacturas()
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "SELECT id, fecha, cajero, idcliente FROM Factura";
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                gvFacturas.DataSource = dt;
                gvFacturas.DataBind();
            }
        }

        // CREATE: agrega una nueva factura
        protected void btnAgregarFactura_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "INSERT INTO Factura (fecha, cajero, idcliente) " +
                             "VALUES (GETDATE(), @cajero, @idcliente)";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@cajero", txtCajero.Text);
                cmd.Parameters.AddWithValue("@idcliente", txtIdCliente.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            txtCajero.Text = "";
            txtIdCliente.Text = "";
            CargarFacturas();
        }

        // DELETE: elimina una factura y sus detalles
        protected void btnEliminarFactura_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdFactura.Text))
                return;

            using (SqlConnection con = new SqlConnection(cs))
            {
                string sql = "DELETE FROM DetalleFactura WHERE id=@id; " +
                             "DELETE FROM Factura WHERE id=@id;";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@id", txtIdFactura.Text);

                con.Open();
                cmd.ExecuteNonQuery();
            }

            txtIdFactura.Text = "";
            CargarFacturas();
        }

        protected void btnSalirFact_Click(object sender, EventArgs e)
        {
            Response.Redirect("Inicio.aspx");
        }
    }
}
