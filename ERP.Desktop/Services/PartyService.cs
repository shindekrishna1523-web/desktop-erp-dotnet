//using ERP.Desktop.Data;
//using ERP.Desktop.Data.Entities;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace ERP.Desktop.Services
//{
//    public class PartyService
//    {
//        private readonly ERPDbContext _context;

//        public PartyService(ERPDbContext context)
//        {
//            _context = context;
//        }

//        public void CreateParty(Party party)
//        {
//            using var tx = _context.Database.BeginTransaction();

//            var ledger = new Ledger
//            {
//                Name = party.Name,
//                LedgerType = party.PartyType == "Customer"
//                             ? "Asset"
//                             : "Liability"
//            };

//            _context.Ledgers.Add(ledger);
//            _context.SaveChanges();

//            party.LedgerId = ledger.Id;
//            _context.Parties.Add(party);
//            _context.SaveChanges();

//            tx.Commit();
//        }
//    }

//}
using ERP.Desktop.Data;
using ERP.Desktop.Data.Entities;

namespace ERP.Desktop.Services
{
    public class PartyService
    {
        private readonly ERPDbContext _context;

        public PartyService(ERPDbContext context)
        {
            _context = context;
        }

        public void CreateParty(Party party)
        {
            // 1️⃣ Create Ledger first
            var ledger = new Ledger
            {
                Name = party.Name,
                LedgerType = "Party"
            };

            _context.Ledgers.Add(ledger);
            _context.SaveChanges();

            // 2️⃣ Assign LedgerId
            party.LedgerId = ledger.Id;

            // 3️⃣ SAFETY: default state
            if (party.StateCode == 0)
                party.StateCode = 27;

            _context.Parties.Add(party);
            _context.SaveChanges();
        }

    }
}
