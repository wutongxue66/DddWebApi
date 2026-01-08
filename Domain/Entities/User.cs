using SqlSugar;

namespace DddWebApi.Domain.Entities;

[SugarTable("users")]
public class User
{
    [SugarColumn(IsPrimaryKey = true, IsIdentity = true)]
    public long Id { get; set; }

    [SugarColumn(Length = 100, IsNullable = false)]
    public string UserName { get; set; } = string.Empty;

    [SugarColumn(Length = 200, IsNullable = true)]
    public string? Email { get; set; }

    public DateTime CreatedAt { get; set; }
}
