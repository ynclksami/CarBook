using CarBook.Application.Features.CQRS.Result.ContactResults;
using CarBook.Application.Interfaces.ContactInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarBook.Application.Features.CQRS.Handlers.ContactHandlers
{
    public class GetContactQueryHandler
    {
        private readonly IContactRepository _repository;
        public GetContactQueryHandler(IContactRepository repository)
        {
            _repository = repository;
        }
        public Task<List<GetContactQueryResult>> Handle()
        {
            var values = _repository.GetContactListWithCategory();
            var task = values.Select(x => new GetContactQueryResult()
            {
                ContactCategoryId = x.ContactCategoryId,
                ContactId = x.ContactId,
                Email = x.Email,
                IsApproved = x.IsApproved,
                Name = x.Name,
                Phone = x.Phone,
                SendingDate = x.SendingDate,
                Subject = x.Subject,
                Surname = x.Surname,
                Text = x.Text,
                CategoryName = x.ContactCategory.Name,
            }).ToList();
            return Task.FromResult(task);// değişiklik yaptım
        }
    }
}
