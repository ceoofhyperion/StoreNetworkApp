using StoreNetworkApp.Models.Base;
using StoreNetworkApp.Models.Enums;

namespace StoreNetworkApp.Models;

public sealed class Seller : EntityBase
{
    public Guid StoreId { get; set; }
    public Guid DepartmentId { get; set; }

    public string LastName { get; set; } = "";
    public string FirstName { get; set; } = "";
    public string Patronymic { get; set; } = "";

    public Gender Gender { get; set; } = Gender.Female;
    public int Age { get; set; }
    public Address Address { get; set; } = new();

    public int WorkExperienceYears { get; set; }
    public Qualification Qualification { get; set; } = Qualification.Seller;

    public string FullName
        => string.Join(" ", new[] { LastName, FirstName, Patronymic }.Where(s => !string.IsNullOrWhiteSpace(s)));

    public override string ToString() => FullName;
}
