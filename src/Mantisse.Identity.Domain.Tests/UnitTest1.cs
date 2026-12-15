using Mantisse.Identity.Domain.Identities;

namespace Mantisse.Identity.Domain.Tests
{
    public class UserIdentityTests
    {
        [Fact]
        public void Create_ShouldReturnActiveIdentityWithNonEmptyId()
        {
            var identity = UserIdentity.Create();

            Assert.NotEqual(Guid.Empty, identity.Id);
            Assert.True(identity.IsActive);
        }
        [Fact]
        public void Deactivate_ShouldMarkIdentityAsInactive()
        {
            var identity = UserIdentity.Create();

            identity.Deactivate();

            Assert.NotEqual(Guid.Empty, identity.Id);
            Assert.False(identity.IsActive);
        }

        [Fact]
        public void Activate_ShouldMarkIdentityAsActive()
        {
            var identity = UserIdentity.Create();

            identity.Deactivate();

            identity.Activate();

            Assert.True(identity.IsActive);
        }
    }
}
