namespace PRELIM_LAB3_31A1_ZAINULCALEB_MONTANO.Models
{
    public class Customer : BaseEntity, IDescribable
    {
        public virtual string Description =>
            $"Name: {FullName} - Age: {Age} - VIP: False - ID: {CustomerID}";
    }
}
