namespace OutletRentalCars.Infrastructure.Seeding;

public static class SeedIds
{
    public static class Markets
    {
        public static readonly Guid US = Guid.Parse("11111111-1111-1111-1111-111111111111");
        public static readonly Guid Canada = Guid.Parse("22222222-2222-2222-2222-222222222222");
        public static readonly Guid Mexico = Guid.Parse("33333333-3333-3333-3333-333333333333");
    }

    public static class Locations
    {
        public static readonly Guid JfkAirport = Guid.Parse("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
        public static readonly Guid LaGuardiaAirport = Guid.Parse("bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb");
        public static readonly Guid ManhattanDowntown = Guid.Parse("cccccccc-cccc-cccc-cccc-cccccccccccc");
        public static readonly Guid LaxAirport = Guid.Parse("dddddddd-dddd-dddd-dddd-dddddddddddd");
        public static readonly Guid Hollywood = Guid.Parse("eeeeeeee-eeee-eeee-eeee-eeeeeeeeeeee");
        public static readonly Guid MiamiAirport = Guid.Parse("ffffffff-ffff-ffff-ffff-ffffffffffff");
        public static readonly Guid SouthBeach = Guid.Parse("00000000-0000-0000-0001-000000000001");
    }

    public static class VehicleTypes
    {
        public static readonly Guid Economy = Guid.Parse("10000000-0000-0000-0000-000000000001");
        public static readonly Guid Compact = Guid.Parse("10000000-0000-0000-0000-000000000002");
        public static readonly Guid Intermediate = Guid.Parse("10000000-0000-0000-0000-000000000003");
        public static readonly Guid Standard = Guid.Parse("10000000-0000-0000-0000-000000000004");
        public static readonly Guid FullSize = Guid.Parse("10000000-0000-0000-0000-000000000005");
        public static readonly Guid Premium = Guid.Parse("10000000-0000-0000-0000-000000000006");
        public static readonly Guid Luxury = Guid.Parse("10000000-0000-0000-0000-000000000007");
        public static readonly Guid Suv = Guid.Parse("10000000-0000-0000-0000-000000000008");
        public static readonly Guid Minivan = Guid.Parse("10000000-0000-0000-0000-000000000009");
        public static readonly Guid Convertible = Guid.Parse("10000000-0000-0000-0000-000000000010");
    }

    public static class Vehicles
    {
        public static readonly Guid Vehicle1 = Guid.Parse("20000000-0000-0000-0000-000000000001");
        public static readonly Guid Vehicle2 = Guid.Parse("20000000-0000-0000-0000-000000000002");
        public static readonly Guid Vehicle3 = Guid.Parse("20000000-0000-0000-0000-000000000003");
        public static readonly Guid Vehicle4 = Guid.Parse("20000000-0000-0000-0000-000000000004");
        public static readonly Guid Vehicle5 = Guid.Parse("20000000-0000-0000-0000-000000000005");
        public static readonly Guid Vehicle6 = Guid.Parse("20000000-0000-0000-0000-000000000006");
        public static readonly Guid Vehicle7 = Guid.Parse("20000000-0000-0000-0000-000000000007");
        public static readonly Guid Vehicle8 = Guid.Parse("20000000-0000-0000-0000-000000000008");
        public static readonly Guid Vehicle9 = Guid.Parse("20000000-0000-0000-0000-000000000009");
        public static readonly Guid Vehicle10 = Guid.Parse("20000000-0000-0000-0000-000000000010");
    }
}
