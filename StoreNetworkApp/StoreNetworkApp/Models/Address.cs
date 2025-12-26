namespace StoreNetworkApp.Models;

public sealed class Address
{
    public string Region { get; set; } = "";
    public string City { get; set; } = "";
    public string Street { get; set; } = "";
    public string House { get; set; } = "";
    public string Apartment { get; set; } = "";

    public override string ToString()
        => $"{Region}, {City}, {Street}, {House}{(string.IsNullOrWhiteSpace(Apartment) ? "" : ", кв. " + Apartment)}";
}
