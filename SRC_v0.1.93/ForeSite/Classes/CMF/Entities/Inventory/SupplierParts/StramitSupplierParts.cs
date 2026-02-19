using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ForeSite.CMF.Entities.Inventory.SupplierParts
{
    public static class StramitSupplierParts
    {
        public static readonly Guid NoDriveId = new Guid("B66BA81A-1DF5-4155-922A-2FE52098A481");
        public static string NoDrivePartNumber = "RDNODRIVE";

        public static readonly Guid DirectDriveId = new Guid("03B555FB-9CDD-4507-8075-BA5281AC9C22");
        public static string DirectDrivePartNumber = "RDCHAINWHEEL+RDINSTB+RDCHAIN";

        public static readonly Guid PlanetaryGearedDriveId = new Guid("A5734D02-366D-4B86-8C37-EBD9F2591C8D");
        public static string PlanetaryGearedDrivePartNumber = "RDPLANETGEAR";

        public static readonly Guid CommercialRemoteDriveId = new Guid("F9F26274-3C95-40D8-A9AF-C61FD3D010DB");
        public static string CommercialRemoteDrivePartNumber = "RDMOTGDO10BAS";
        public static string CommercialRemoteDrivePartNumberV5 = "RDMOTOR1300LRD";
        
        public static readonly Guid ResidentialRemoteDriveId = new Guid("1058CCB3-96F4-495C-B38B-EC0C7C99D7D6");
        public static string ResidentialRemoteDrivePartNumber = "RDMOTTDS6";
        public static string ResidentialRemoteDrivePartNumberV5 = "RDMOTORSE855MQ";
    }
}
