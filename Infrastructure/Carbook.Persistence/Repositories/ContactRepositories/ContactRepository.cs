using Carbook.Persistence.Context;
using CarBook.Application.Interfaces.ContactInterfaces;
using CarBook.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Carbook.Persistence.Repositories.ContactRepositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly CarbookContext _context;
        public ContactRepository(CarbookContext context)
        {
            _context = context;
        }
        public List<Contact> GetContactListWithCategory()
        {
            var values = _context.Contacts.AsNoTracking().Include(x => x.ContactCategory).ToList();
            return values;
        }
    }
}
