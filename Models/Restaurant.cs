public class Restaurant
{
    public int Id { get; set; }

    public string RestaurantName { get; set; }
    public string Slug { get; set; }
    public string ContactEmail { get; set; }
    public string MobileNumber { get; set; }
    public string Country { get; set; }
    public string Currency { get; set; }

    public decimal TaxPercentage { get; set; }
    public double DeliveryRadius { get; set; }

    public string? RestaurantLogo { get; set; }
    public string? BannerImage { get; set; }

    public bool IsActive { get; set; } = true;
    public bool IsDeleted { get; set; } = false;
}