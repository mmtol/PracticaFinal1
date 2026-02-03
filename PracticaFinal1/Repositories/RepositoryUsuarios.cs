using Microsoft.Data.SqlClient;
using PracticaFinal1.Models;
using System.Data;

namespace PracticaFinal1.Repositories
{
    public class RepositoryUsuarios
    {
        private DataTable tablaAlumnos;
        private DataTable tablaInscriciones;

        public RepositoryUsuarios()
        {
            string stringConn = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=PRACTICAFINAL;Persist Security Info=True;User ID=SA;Password=Admin123;Encrypt=True;Trust Server Certificate=True";

            string sqlAlumnos = "select * from USUARIOSTAJAMAR";
            SqlDataAdapter adAlumnos = new SqlDataAdapter(sqlAlumnos, stringConn);
            tablaAlumnos = new DataTable();
            adAlumnos.Fill(tablaAlumnos);

            string sqlInscripciones = "select * from ACTIVIDADES, evento_actividades, inscripciones";
            SqlDataAdapter adInscripciones = new SqlDataAdapter(sqlInscripciones, stringConn);
            tablaInscriciones = new DataTable();
            adInscripciones.Fill(tablaInscriciones);
        }

        public List<Alumno> GetAlumnos()
        {
            List<Alumno> alumnos = new List<Alumno>();
            var consulta = from datos in tablaAlumnos.AsEnumerable()
                           select datos;
            foreach (var fila in consulta)
            {
                Alumno alumno = new Alumno
                {
                    IdUsuario = fila.Field<int>("IDUSUARIO"),
                    Nombre = fila.Field<string>("NOMBRE"),
                    Apellidos = fila.Field<string>("APELLIDOS"),
                    Email = fila.Field<string>("EMAIL"),
                    Imagen = fila.Field<string>("IMAGEN"),
                    IdCurso = fila.Field<int>("IDCURSO")
                };
                alumnos.Add(alumno);
            }

            return alumnos;
        }

        public Alumno FindAlumno(int idUsuario)
        {
            var consulta = from datos in tablaAlumnos.AsEnumerable()
                           where datos.Field<int>("IDUSUARIO") == idUsuario
                           select datos;
            DataRow fila = consulta.First();
            Alumno alumno = new Alumno
            {
                IdUsuario = fila.Field<int>("IDUSUARIO"),
                Nombre = fila.Field<string>("NOMBRE"),
                Apellidos = fila.Field<string>("APELLIDOS"),
                Email = fila.Field<string>("EMAIL"),
                Imagen = fila.Field<string>("IMAGEN"),
                IdCurso = fila.Field<int>("IDCURSO")
            };
            return alumno;
        }

        public List<Datos> GetDatos(int idUsuario)
        {
            List<Datos> info = new List<Datos>();
            var consulta = from datos in tablaInscriciones.AsEnumerable()
                           where datos.Field<int>("id_usuario") == idUsuario
                           select datos;

            foreach (var fila in consulta)
            {
                Datos datosUsuario = new Datos
                {
                    NombreActividad = fila.Field<string>("nombre"),
                    FechaActividad = fila.Field<DateTime>("fecha_inscripcion"),
                    QuiereSerCapitan = fila.Field<bool>("quiere_ser_capitan"),
                };
                info.Add(datosUsuario);
            }

            return info;
        }
    }
}
