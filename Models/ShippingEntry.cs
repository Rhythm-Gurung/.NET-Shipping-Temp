namespace ShippingMail.Models;

public class ShippingEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();

    // Sender Information
    public string SenderName { get; set; } = string.Empty;
    public string SenderCompany { get; set; } = string.Empty;
    public string SenderAddress { get; set; } = string.Empty;
    public string SenderCity { get; set; } = string.Empty;
    public string SenderState { get; set; } = string.Empty;
    public string SenderZipCode { get; set; } = string.Empty;
    public string SenderPhone { get; set; } = string.Empty;

    // Receiver Information
    public string ReceiverName { get; set; } = string.Empty;
    public string ReceiverCompany { get; set; } = string.Empty;
    public string ReceiverAddress { get; set; } = string.Empty;
    public string ReceiverCity { get; set; } = string.Empty;
    public string ReceiverState { get; set; } = string.Empty;
    public string ReceiverZipCode { get; set; } = string.Empty;
    public string ReceiverPhone { get; set; } = string.Empty;

    // Package Details
    public string PackageDescription { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public string WeightUnit { get; set; } = "kg";

    // Tracking & Dates
    public string TrackingNumber { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime? ShippingDate { get; set; }

    // Notes
    public string Notes { get; set; } = string.Empty;

    // Shipping Method
    public string ShippingMethod { get; set; } = "By Air";

    // Charge Details - Cash
    public decimal CashCourierCharge { get; set; }
    public decimal CashOtherCharges { get; set; }
    public decimal CashTotal => CashCourierCharge + CashOtherCharges;

    // Charge Details - Credit
    public decimal CreditCourierCharge { get; set; }
    public decimal CreditOtherCharges { get; set; }
    public decimal CreditTotal => CreditCourierCharge + CreditOtherCharges;

    // Tags (shipping labels like Fragile, Handle With Care, etc.)
    public List<string> Tags { get; set; } = new();

    // Custom user-defined tags
    public List<string> CustomTags { get; set; } = new();

    // Predefined available tags
    public static readonly string[] AvailableTags = new[]
    {
        "- FRAGILE",
        "- THIS SIDE UP",
        "- KEEP AWAY FROM HEAT",
        "- KEEP DRY",
        "- KEEP FROZEN",
        "- HANDLE WITH CARE",
        "- DO NOT STACK",
        "- DO NOT DROP",
        "- URGENT/EXPRESS",
        "- DOCUMENTS",
        "- HIGH VALUE",
        "- HAZARDOUS",
        "- CONTAINS BATTERIES",
        "- PERISHABLE",
        "- GIFT"
    };

    // Available shipping methods
    public static readonly string[] AvailableShippingMethods = new[]
    {
        "By Air",
        "By Sea",
        "By Road",
        "By Rail",
        "Express",
        "Standard"
    };
}
