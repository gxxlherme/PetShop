using Dapper;
using Gerenciamento_de_petshop.entidades;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

public class RepositorioPet
{
    string conexao =
    @"Server=.\SQLEXPRESS;
    Database=PetShop;
    Trusted_Connection=True;";

    public void Inserir(Pet pet)
    {
        using (SqlConnection conn =
        new SqlConnection(conexao))
        {
            string sql =
            @"INSERT INTO Pet
            (Nome,Tipo,Raca)
            VALUES
            (@Nome,@Tipo,@Raca)";

            conn.Execute(sql, pet);
        }
    }

    public List<Pet> Listar()
    {
        using (SqlConnection conn =
        new SqlConnection(conexao))
        {
            string sql = "SELECT * FROM Pet";

            return conn.Query<Pet>(sql).ToList();
        }
    }
}