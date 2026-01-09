using AssignmentModule6.Classes;
using Bogus;

namespace AssignmentModule6
{
    public static class Bogus
    {
        // Generates a list of customers using globally unique IDs from AppDB
        public static List<Customer> GenerateCustomers(int count)
        {
            Faker<Customer> faker = new Faker<Customer>()
                .CustomInstantiator(f => new Customer
                {
                    Id = AppDB.GenerateCustomerId(), // Use thread-safe global ID generator
                    Name = f.Company.CompanyName(),
                    Email = f.Internet.Email()
                });

            List<Customer> list = [];
            for (int i = 0; i < count; i++)
            {
                list.Add(faker.Generate());
            }

            return list;
        }

        // Generates a list of Invoices for a given customer ID using globally unique IDs
        public static List<Invoice> GenerateInvoices(long custId, in int count)
        {
            Faker<Invoice> faker = new Faker<Invoice>("en_GB")
                .CustomInstantiator(f =>
                {
                    string invoiceNumber = "INV-" + f.Random.AlphaNumeric(8).ToUpper();
                    DateTime invoiceDate = f.Date.Past(2);
                    decimal amount = f.Finance.Amount(10, 5000);

                    Invoice? invoice = new()
                    {
                        Id = AppDB.GenerateInvoiceId(), // Use thread-safe global ID generator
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

        // Generates a list of phone numbers for a given customer ID using globally unique IDs
        public static List<PhoneNumber> GeneratePhoneNumbers(long custId, int count)
        {
            Faker<PhoneNumber> fakerphone = new Faker<PhoneNumber>("en_GB")
                .CustomInstantiator(f => new PhoneNumber
                {
                    Id = AppDB.GeneratePhoneNumberId(), // Use thread-safe global ID generator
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
