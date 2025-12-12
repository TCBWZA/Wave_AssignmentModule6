using AssignmentModule6.Classes;
using Bogus;
using System.Threading;
namespace AssignmentModule6
{
    public static class Bogus
    {
        // Generates a list of customers. The parameter is declared with the 'in' modifier
        // as requested and controls how many customers are created.
        public static List<Customer> GenerateCustomers(int count)
        {
            int id = 0;

            Faker<Customer> faker = new Faker<Customer>()
                .CustomInstantiator(f => new Customer
                {
                    Id = Interlocked.Increment(ref id),
                    Name = f.Company.CompanyName(),
                    Email = f.Internet.Email() //,
                    //PhoneNumbers = GeneratePhoneNumbers(id, f.Random.Int(1, 3)),
                    //Invoices = GenerateInvoices(id, f.Random.Int(1, 5))
                });

            List<Customer> list = [];
            for (int i = 0; i < count; i++)
            {
                list.Add(faker.Generate());
            }

            return list;
        }

        // Generates a list of Invoices for a given customer ID.
        public static List<Invoice> GenerateInvoices(long custId, in int count)
        {
            int id = 0;
            Faker<Invoice> faker = new Faker<Invoice>("en_GB")
                .CustomInstantiator(f =>
                {
                    string invoiceNumber = "INV-" + f.Random.AlphaNumeric(8).ToUpper();
                    DateTime invoiceDate = f.Date.Past(2);
                    decimal amount = f.Finance.Amount(10, 5000);

                    Invoice? invoice = new()
                    {
                        Id = Interlocked.Increment(ref id),
                        InvoiceNumber = invoiceNumber,
                        InvoiceDate = invoiceDate,
                        Amount = amount,
                        CustomerId = custId
                    };

                    return invoice;
                });

            List<Invoice> list = [];
            for (int i = 0; i < count; i++)
            {
                list.Add(faker.Generate());
            }

            return list;
        }

        private static readonly string[] NumberTypes = new[] { "Mobile", "DirectDial", "Work" };

        // Generates a list of phone numbers for a given customer ID.
        public static List<PhoneNumber> GeneratePhoneNumbers(long custId, int count)
        {
            int id = 0;
            Faker<PhoneNumber> fakerphone = new Faker<PhoneNumber>("en_GB")
                .CustomInstantiator(f => new PhoneNumber
                {
                    Id = Interlocked.Increment(ref id),
                    CustomerId = custId,
                    Number = f.Phone.PhoneNumber(),
                    Type = f.PickRandom(NumberTypes)
                });
            List<PhoneNumber> listPhone = [];
            for (int i = 0; i < count; i++)
            {
                listPhone.Add(fakerphone.Generate());
            }
            return listPhone;
        }
    }
}
