using System;

namespace ContaBancaria.Entities.Exceptions {
    class DomainExceptions : ApplicationException {
        public DomainExceptions(string message) : base(message) {
        }
    }
}
