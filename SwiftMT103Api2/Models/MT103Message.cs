namespace SwiftMT103Api2.Models
{
    public class MT103Message
    {
        public int Id { get; set; }

        // Block 1 - Basic Header
        public string? Block1 { get; set; }

        // Block 2 - Application Header
        public string? Block2 { get; set; }

        // Block 3 - User Header
        public string? Block3 { get; set; }

        // Block 5 - Trailer
        public string? Block5 { get; set; }

        // Block 4
        public string? Field20 { get; set; }        // Transaction Reference
        public string? Field23B { get; set; }       // Bank Operation Code
        public DateTime? Field32ADate { get; set; } // Value Date
        public string? Field32ACurrency { get; set; } // Currency
        public decimal? Field32AAmount { get; set; }  // Amount

        public string? Field50AccountNumber { get; set; } // Ordering Customer IBAN
        public string? Field50Name { get; set; }          // Ordering Customer Name
        public string? Field50Address { get; set; }       // Ordering Customer Address

        public string? Field59AccountNumber { get; set; } // Beneficiary IBAN
        public string? Field59Name { get; set; }          // Beneficiary Name
        public string? Field59Address { get; set; }       // Beneficiary Address

        public string? Field70 { get; set; }   // Remittance Information
        public string? Field71A { get; set; }  // Details of Charges

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public string? RawMessage { get; set; } // Original message
    }
}