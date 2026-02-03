using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using PracticaFinal1.Models;
using System.Data;

#region STORED PROCEDURE
//create procedure SP_PLANTILLA_UPSERT
//(@hospitalcod int, @salacod int, @empleadono int, @apellido nvarchar(50), @funcion nvarchar(50), @turno nvarchar(50), @salario int)
//as
//	if EXISTS (select 1 from PLANTILLA where EMPLEADO_NO = @empleadono)
//    begin
//        update PLANTILLA set
//            HOSPITAL_COD = @hospitalcod,
//            SALA_COD = @salacod,
//            APELLIDO = @apellido,
//            FUNCION = @funcion,
//            T = @turno,
//            SALARIO = @salario
//        where EMPLEADO_NO = @empleadono
//    end
//    else
//    begin
//        insert into PLANTILLA values (@hospitalcod, @salacod, @empleadono, @apellido, @funcion, @turno, @salario)
//    end
//go
#endregion

namespace PracticaFinal1.Repositories
{
    public class RepositoryPlantilla
    {
        private SqlConnection conn;
        private SqlCommand command;

        private DataTable tablaPlantilla;

        public RepositoryPlantilla()
        {
            string stringConn = @"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Password=Admin123;Trust Server Certificate=True";

            conn = new SqlConnection(stringConn);
            command = new SqlCommand();

            string sql = "select * from PLANTILLA";
            SqlDataAdapter ad = new SqlDataAdapter(sql, stringConn);
            tablaPlantilla = new DataTable();
            ad.Fill(tablaPlantilla);
        }

        private void InicializarCommand(string sql)
        {
            command.Connection = conn;
            command.CommandType = CommandType.StoredProcedure;
            command.CommandText = sql;
        }

        public List<Plantilla> GetPlantillas()
        {
            var consulta = from datos in tablaPlantilla.AsEnumerable()
                           select datos;
            List<Plantilla> lista = new List<Plantilla>();
            foreach (var fila in consulta)
            {
                Plantilla p = new Plantilla
                {
                    HospitalCod = fila.Field<int>("HOSPITAL_COD"),
                    SalaCod = fila.Field<int>("SALA_COD"),
                    EmpleadoNo = fila.Field<int>("EMPLEADO_NO"),
                    Apellido = fila.Field<string>("APELLIDO"),
                    Funcion = fila.Field<string>("FUNCION"),
                    Turno = fila.Field<string>("T"),
                    Salario = fila.Field<int>("SALARIO")
                };
                lista.Add(p);
            }

            return lista;
        }

        public int UpsertPlantilla(int hospitalcod, int salacod, int empleadono, string apellido, string funcion, string turno, int salario)
        {
            InicializarCommand("SP_PLANTILLA_UPSERT");
            command.Parameters.Clear();
            command.Parameters.AddWithValue("@hospitalcod", hospitalcod);
            command.Parameters.AddWithValue("@salacod", salacod);
            command.Parameters.AddWithValue("@empleadono", empleadono);
            command.Parameters.AddWithValue("@apellido", apellido);
            command.Parameters.AddWithValue("@funcion", funcion);
            command.Parameters.AddWithValue("@turno", turno);
            command.Parameters.AddWithValue("@salario", salario);
            conn.Open();
            int filas = command.ExecuteNonQuery();
            conn.Close();
            return filas;
        }

        public List<string> GetFunciones()
        {
            var consulta = (from datos in tablaPlantilla.AsEnumerable()
                            select datos.Field<string>("FUNCION")).Distinct();
            return consulta.ToList();
        }

        public Resume GetResume(string funcion)
        {
            var consulta = from datos in tablaPlantilla.AsEnumerable()
                           where datos.Field<string>("FUNCION") == funcion
                           select datos;
            consulta.OrderBy(z => z.Field<int>("SALARIO"));
            int max = consulta.Max(z => z.Field<int>("SALARIO"));
            int sum = consulta.Sum(z => z.Field<int>("SALARIO"));
            int media = (int)consulta.Average(z => z.Field<int>("SALARIO"));

            Resume resume = new Resume
            {
                Max = max,
                Sum = sum,
                Media = media
            };

            return resume;
        }

    }
}
