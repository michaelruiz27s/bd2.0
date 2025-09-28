using Proyecto_de_bd.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Proyecto_de_bd.Models;

namespace Proyecto_de_bd.Controllers
{
   

namespace TuProyecto.Controllers
    {
        public class MedicamentosController : Controller
        {
            private string connectionString = ConfigurationManager.ConnectionStrings["FarmaciaContext"].ConnectionString;

            // GET: Medicamentos
            public ActionResult Index()
            {
                var lista = new List<Medicamento>();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT m.IdMedicamento, m.Nombre, m.Descripcion, i.Stock
                                 FROM Medicamento m
                                 LEFT JOIN Inventario i ON m.IdMedicamento = i.IdMedicamento";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        lista.Add(new Medicamento
                        {
                            IdMedicamento = Convert.ToInt32(reader["IdMedicamento"]),
                            Nombre = reader["Nombre"].ToString(),
                            Descripcion = reader["Descripcion"].ToString(),
                            Inventario = new Inventario
                            {
                                Stock = reader["Stock"] != DBNull.Value ? Convert.ToInt32(reader["Stock"]) : 0
                            }
                        });
                    }
                }

                return View(lista);
            }

            // GET: Medicamentos/Create
            public ActionResult Create()
            {
                return View();
            }

            // POST: Medicamentos/Create
            [HttpPost]
            [ValidateAntiForgeryToken]
            public ActionResult Create(Medicamento medicamento, int stock)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Insertar medicamento
                    string queryMed = "INSERT INTO Medicamento (Nombre, Descripcion) OUTPUT INSERTED.IdMedicamento VALUES (@Nombre, @Descripcion)";
                    SqlCommand cmdMed = new SqlCommand(queryMed, conn);
                    cmdMed.Parameters.AddWithValue("@Nombre", medicamento.Nombre);
                    cmdMed.Parameters.AddWithValue("@Descripcion", (object)medicamento.Descripcion ?? DBNull.Value);

                    int idMedicamento = (int)cmdMed.ExecuteScalar();

                    // Insertar inventario
                    string queryInv = "INSERT INTO Inventario (IdMedicamento, Stock, FechaIngreso) VALUES (@IdMedicamento, @Stock, GETDATE())";
                    SqlCommand cmdInv = new SqlCommand(queryInv, conn);
                    cmdInv.Parameters.AddWithValue("@IdMedicamento", idMedicamento);
                    cmdInv.Parameters.AddWithValue("@Stock", stock);
                    cmdInv.ExecuteNonQuery();
                }

                return RedirectToAction("Index");
            }

            // GET: Medicamentos/Edit/5
            public ActionResult Edit(int id)
            {
                Medicamento medicamento = null;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"SELECT m.IdMedicamento, m.Nombre, m.Descripcion, i.Stock
                                 FROM Medicamento m
                                 LEFT JOIN Inventario i ON m.IdMedicamento = i.IdMedicamento
                                 WHERE m.IdMedicamento = @Id";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        medicamento = new Medicamento
                        {
                            IdMedicamento = Convert.ToInt32(reader["IdMedicamento"]),
                            Nombre = reader["Nombre"].ToString(),
                            Descripcion = reader["Descripcion"].ToString(),
                            Inventario = new Inventario
                            {
                                Stock = reader["Stock"] != DBNull.Value ? Convert.ToInt32(reader["Stock"]) : 0
                            }
                        };
                    }
                }

                if (medicamento == null) return HttpNotFound();

                return View(medicamento);
            }

            // POST: Medicamentos/Edit/5
            [HttpPost]
            [ValidateAntiForgeryToken]
            public ActionResult Edit(Medicamento medicamento, int stock)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Actualizar medicamento
                    string queryMed = "UPDATE Medicamento SET Nombre=@Nombre, Descripcion=@Descripcion WHERE IdMedicamento=@Id";
                    SqlCommand cmdMed = new SqlCommand(queryMed, conn);
                    cmdMed.Parameters.AddWithValue("@Nombre", medicamento.Nombre);
                    cmdMed.Parameters.AddWithValue("@Descripcion", (object)medicamento.Descripcion ?? DBNull.Value);
                    cmdMed.Parameters.AddWithValue("@Id", medicamento.IdMedicamento);
                    cmdMed.ExecuteNonQuery();

                    // Actualizar inventario
                    string queryInv = @"IF EXISTS (SELECT 1 FROM Inventario WHERE IdMedicamento=@Id)
                                    UPDATE Inventario SET Stock=@Stock WHERE IdMedicamento=@Id
                                    ELSE
                                    INSERT INTO Inventario (IdMedicamento, Stock, FechaIngreso) VALUES (@Id, @Stock, GETDATE())";
                    SqlCommand cmdInv = new SqlCommand(queryInv, conn);
                    cmdInv.Parameters.AddWithValue("@Id", medicamento.IdMedicamento);
                    cmdInv.Parameters.AddWithValue("@Stock", stock);
                    cmdInv.ExecuteNonQuery();
                }

                return RedirectToAction("Index");
            }

            // GET: Medicamentos/Delete/5
            public ActionResult Delete(int id)
            {
                Medicamento medicamento = null;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT IdMedicamento, Nombre, Descripcion FROM Medicamento WHERE IdMedicamento=@Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", id);
                    conn.Open();

                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        medicamento = new Medicamento
                        {
                            IdMedicamento = Convert.ToInt32(reader["IdMedicamento"]),
                            Nombre = reader["Nombre"].ToString(),
                            Descripcion = reader["Descripcion"].ToString()
                        };
                    }
                }

                if (medicamento == null) return HttpNotFound();

                return View(medicamento);
            }

            // POST: Medicamentos/Delete/5
            [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public ActionResult DeleteConfirmed(int id)
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Borrar inventario
                    string queryInv = "DELETE FROM Inventario WHERE IdMedicamento=@Id";
                    SqlCommand cmdInv = new SqlCommand(queryInv, conn);
                    cmdInv.Parameters.AddWithValue("@Id", id);
                    cmdInv.ExecuteNonQuery();

                    // Borrar medicamento
                    string queryMed = "DELETE FROM Medicamento WHERE IdMedicamento=@Id";
                    SqlCommand cmdMed = new SqlCommand(queryMed, conn);
                    cmdMed.Parameters.AddWithValue("@Id", id);
                    cmdMed.ExecuteNonQuery();
                }

                return RedirectToAction("Index");
            }
        }
    }
}
