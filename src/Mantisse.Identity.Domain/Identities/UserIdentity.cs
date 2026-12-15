using System;

namespace Mantisse.Identity.Domain.Identities
{
    public sealed class UserIdentity
    {
        public Guid Id { get; private set; }
        public bool IsActive { get; private set; }

        private UserIdentity(Guid id, bool isActive)
        {
            Id = id;            
            IsActive = isActive;

        }

        public static UserIdentity Create()
        {
            return new UserIdentity(Guid.NewGuid(), isActive: true);
        }

        public void Deactivate()
        {
            IsActive = false;   
        }

        public void Activate()
        {
            IsActive = true;
        }
    }
}
