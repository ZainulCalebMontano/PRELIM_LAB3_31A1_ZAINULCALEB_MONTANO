namespace PRELIM_LAB3_31A1_ZAINULCALEB_MONTANO.Models
{
    public class PremiumCustomer : Customer
    {
        public bool IsVIP { get; set; } = true;

        public override string Description =>
            $"Name: {FullName} - Age: {Age} - VIP: {IsVIP} - ID: {CustomerID}";
    }
}
