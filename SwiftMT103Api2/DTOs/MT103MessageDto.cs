namespace SwiftMT103Api2.DTOs
{
    public class MT103MessageDto
    {
        public int Id { get; set; }
        public string? TransactionReference { get; set; }  // Field20
        public string? BankOperationCode { get; set; }     // Field23B
        public DateTime? ValueDate { get; set; }           // Field32A date
        public string? Currency { get; set; }              // Field32A currency
        public decimal? Amount { get; set; }               // Field32A amount

        public string? OrderingCustomerAccount { get; set; } // Field50 IBAN
        public string? OrderingCustomerName { get; set; }    // Field50 name
        public string? OrderingCustomerAddress { get; set; } // Field50 address

        public string? BeneficiaryAccount { get; set; }   // Field59 IBAN
        public string? BeneficiaryName { get; set; }      // Field59 name
        public string? BeneficiaryAddress { get; set; }   // Field59 address

        public string? RemittanceInfo { get; set; }  // Field70
        public string? ChargeDetails { get; set; }   // Field71A

        public DateTime CreatedAt { get; set; }
    }
}
