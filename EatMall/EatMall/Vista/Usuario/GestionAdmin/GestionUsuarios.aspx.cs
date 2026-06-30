using EatMall.Datos;
using EatMall.Logica;
using EatMall.Modelo;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace EatMall.Vista.Usuario.GestionAdmin
{
    public partial class GestionUsuarios : System.Web.UI.Page
    {
        ClienteL datos = new ClienteL();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                if (Request.QueryString["estado"] != null)
                {
                    int idUsuario =
                        Convert.ToInt32(Request.QueryString["estado"]);

                    bool nuevoEstado =
                        Convert.ToBoolean(Request.QueryString["valor"]);

                    ClienteL clienteL = new ClienteL();

                    clienteL.MtCambiarEstadoUsuario(idUsuario, nuevoEstado);

                    Response.Redirect("GestionUsuarios.aspx");
                }
                CargarUsuarios();
            }
        }

        private void CargarUsuarios()
        {
            ClienteL clienteL = new ClienteL();
            gvUsuarios.DataSource = clienteL.MtListarTodosUsuario();
            gvUsuarios.DataBind();
        }

        protected void gvUsuarios_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                int idUsuario = Convert.ToInt32(gvUsuarios.DataKeys[e.Row.RowIndex].Value);
                CheckBoxList chkRoles = (CheckBoxList)e.Row.FindControl("chkRoles");

                List<Rol> todosLosRoles = datos.MtObtenerTodosLosRoles();
                List<Rol> rolesUsuario = datos.MtObtenerRolesPorUsuario(idUsuario);

                chkRoles.DataSource = todosLosRoles;
                chkRoles.DataTextField = "Nombre";
                chkRoles.DataValueField = "Id";
                chkRoles.DataBind();

                foreach (ListItem item in chkRoles.Items)
                {
                    item.Selected = rolesUsuario.Any(r => r.Id.ToString() == item.Value);
                }
            }
        }

        protected void btnGuardarRol_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            int idUsuario = Convert.ToInt32(btn.CommandArgument);

            GridViewRow fila = (GridViewRow)btn.NamingContainer;
            CheckBoxList chkRoles = (CheckBoxList)fila.FindControl("chkRoles");

            List<Rol> rolesActuales = datos.MtObtenerRolesPorUsuario(idUsuario);

            foreach (ListItem item in chkRoles.Items)
            {
                int idRol = Convert.ToInt32(item.Value);
                bool yaLoTiene = rolesActuales.Any(r => r.Id == idRol);

                if (item.Selected && !yaLoTiene)
                    datos.MtCambiarRol(idUsuario, idRol, true);

                if (!item.Selected && yaLoTiene)
                    datos.MtCambiarRol(idUsuario, idRol, false);
            }

            CargarUsuarios();
        }
        public DataTable MtListarTodosLocales()
        {
            DataTable dt = new DataTable();

            using (SqlConnection cn = ConexionDB.MtAbrirConexion())
            {
                cn.Open();

                string query = @"SELECT 
                            l.Id,
                            l.Nombre,
                            l.Descripcion,
                            l.Telefono,
                            l.Email,
                            l.Imagen,
                            l.Estado,
                            l.NumeroLocal,
                            l.IdPlazoleta,
                            l.IdDueñoLocal
                        FROM dbo.Local l";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    da.Fill(dt);
                }
            }

            return dt;
        }

        public void MtCambiarEstadoLocal(int idLocal, string nuevoEstado)
        {
            using (SqlConnection cn = ConexionDB.MtAbrirConexion())
            {
                cn.Open();

                string query = "UPDATE dbo.Local SET Estado = @Estado WHERE Id = @Id";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@Id", idLocal);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}