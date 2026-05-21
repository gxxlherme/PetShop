using Dapper;
using Gerenciamento_de_petshop.entidades;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;

public class RepositorioCliente
{
    string conexao =
    @"Server=.\SQLEXPRESS;
    Database=PetShop;
    Trusted_Connection=True;";

    public void Inserir(Cliente cliente)
    {
        using (SqlConnection conn =
        new SqlConnection(conexao))
        {
            string sql =
            @"INSERT INTO Cliente
            (Nome,Telefone,Email)
            VALUES
            (@Nome,@Telefone,@Email)";

            conn.Execute(sql, cliente);
        }
    }

    public List<Cliente> Listar()
    {
        using (SqlConnection conn =
        new SqlConnection(conexao))
        {
            string sql = "SELECT * FROM Cliente";

            return conn.Query<Cliente>(sql).ToList();
        }
    }
}