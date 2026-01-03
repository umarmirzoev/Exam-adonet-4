using Npgsql;
using Domain;
namespace Infrastructure;

public class AplicationDB
{
public readonly string connString = "Host=localhost;Port=5432;Database=exam3;Username=postgres;Password=1234";
  public NpgsqlConnection Connection () => new NpgsqlConnection(connString);
}